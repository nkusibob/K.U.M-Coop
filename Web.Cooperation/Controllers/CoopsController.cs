using Business.Cooperative;
using Business.Cooperative.Api;
using Business.Cooperative.Api.RequestModel;
using Business.Cooperative.BusinessModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Model.Cooperative;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Cooperation.Helper;
using Web.Cooperation.Logic;
using Web.Cooperation.Models.ViewModel;
using Project = Model.Cooperative.Project;

namespace Web.Cooperation.Controllers
{
    public class CoopsController : Controller
    {
        private readonly CooperativeContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly GetCoopBoard getCoopBoard;
        private readonly IBusinessApiCallLogic _apiClient;

        private  string apiprojectionResponse;
        private StringBuilder responseProjection = new StringBuilder();

        public CoopsController(CooperativeContext context, UserManager<ApplicationUser> userManager, IBusinessApiCallLogic apiClient)
        {
            _context = context;
            _userManager = userManager;
            getCoopBoard = CreatorManager.CreateCoopBoard(context);
            _apiClient = apiClient;
        }

        // GET: Coops
        [Authorize]
        public async Task<IActionResult> Index()
        {
            ApplicationUser applicationUser = await _userManager.GetUserAsync(User);
            PeopleCoop peopleCoop = getCoopBoard.FindUserCommunity(applicationUser);
            return View(peopleCoop);
        }
        private List<(ProjectionPerPeriod, ProjectBoard)> GetProjectionListProjects(List<Project> projects)
        {
            var projections = new List<(ProjectionPerPeriod, ProjectBoard)>();

            foreach (var project in projects)
            {
                ProjectBoard projectBoard;
                ProjectionPerPeriod projection;
                ComputingProjectionHelper.GetProjectionForCurrentProject(project, out projectBoard, out projection, getCoopBoard);
                projections.Add((projection, projectBoard));
            }

            return projections;
        }
        // GET: Coops/Details/5
        [Authorize]
        public async Task<IActionResult> Details(string searchString, decimal? globalBenefit, decimal? month)
        {
            var applicationUser = await _userManager.GetUserAsync(User);
            var connectedPerson = getCoopBoard.GetCurrentUser(applicationUser);
            if (connectedPerson == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var coop = getCoopBoard.GetCurrentCop(connectedPerson);
            if (coop == null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.id = coop.IdCoop;
            ViewData["Title"] = $"{coop.CoopName} Coop";

            var peopleCoop = getCoopBoard.FindUserCommunity(applicationUser);
            CleanProjectSteps(peopleCoop);
            FilterProjects(peopleCoop, searchString);

            var projects = peopleCoop.ProjectBoardList.Select(x => x.Project).ToList();
            if (peopleCoop.ProjectBoardList.Any())
            {
                var projectionSummary = await BuildProjectionSummary(coop, peopleCoop, projects, globalBenefit, month);
                ApplyProjectionSummaryToViewBag(projectionSummary);
            }

            var expenseBreakdown = BuildExpenseBreakdown(peopleCoop);
            ViewBag.netProfitByMonth = expenseBreakdown.NetProfitByMonth;
            ViewBag.soldLivestock = expenseBreakdown.SoldLivestock;
            ViewBag.expenseByCategoryAndDate = expenseBreakdown.ExpenseByCategoryAndDate;
            ViewBag.expenseByCategory = expenseBreakdown.ExpenseByCategory;

            var goatInsights = BuildGoatInsights(peopleCoop);
            ViewBag.GoatInformation = goatInsights.GoatInformation;
            ViewBag.ProjectedGoatCountInfo = goatInsights.ProjectedGoatCountInfo;

            int employeeCount = peopleCoop.ProjectBoardList
                .SelectMany(x => x.Employees)
                .Select(x => x.EmployeeId)
                .Distinct()
                .Count();
            int memberCount = peopleCoop.OfflineMembers.Count + peopleCoop.PersonList.Count;

            ViewBag.CoopPitch = $"At our cooperative, we take pride in our community of members and employees, which includes {employeeCount:N0} dedicated employees and {memberCount:N0} active members.";
            ViewBag.Employees = peopleCoop.ProjectBoardList.Select(x => x.Employees);
            ViewBag.Images = _context.LivestockImages.Where(g => !g.Livestock.IsSold).ToList();
            ViewBag.PersonImage = _context.PersonImages.Include(x => x.Person).ToList();

            return View(peopleCoop);
        }

        private void FilterProjects(PeopleCoop peopleCoop, string searchString)
        {
            if (string.IsNullOrWhiteSpace(searchString))
            {
                return;
            }

            peopleCoop.ProjectBoardList = peopleCoop.ProjectBoardList
                .Where(p => p.Project != null && p.Project.Name.Contains(searchString))
                .ToList();
        }

        private void CleanProjectSteps(PeopleCoop peopleCoop)
        {
            var incorrectSteps = new List<Model.Cooperative.StepProject>();
            foreach (var projectBoard in peopleCoop.ProjectBoardList)
            {
                var incorrectStepsInProject = projectBoard.Steps
                    .Where(step => step.project != projectBoard.Project)
                    .ToList();

                incorrectSteps.AddRange(incorrectStepsInProject);
            }

            foreach (var projectBoard in peopleCoop.ProjectBoardList)
            {
                projectBoard.Steps.RemoveAll(step => incorrectSteps.Contains(step));
            }

            foreach (var step in incorrectSteps)
            {
                var correctProjectBoard = peopleCoop.ProjectBoardList
                    .FirstOrDefault(pb => pb.Project == step.project);

                correctProjectBoard?.Steps.Add(step);
            }
        }

        private async Task<ProjectionSummary> BuildProjectionSummary(Coop coop, PeopleCoop peopleCoop, List<Project> projects, decimal? globalBenefit, decimal? month)
        {
            decimal maxDuration = peopleCoop.ProjectBoardList
                .Where(projectBoard => projectBoard.Project != null)
                .Select(projectBoard => projectBoard.Project.DurationInMonth)
                .DefaultIfEmpty()
                .Max();

            var projectionResult = await GetProjection(projects, maxDuration);
            var managerSalary = peopleCoop.ProjectBoardList
                .SelectMany(x => x.Employees)
                .Sum(e => e.Manager.ManagerSalary);

            var totalEmployeeSalary = peopleCoop.ProjectBoardList
                .SelectMany(projectBoard => projectBoard.Steps)
                .Sum(step => step.NbreOfDays * step.Employee.DailySalary);

            var totalStepBudget = peopleCoop.ProjectBoardList
                .SelectMany(projectBoard => projectBoard.Steps)
                .Sum(step => step.StepBudget);

            decimal initialInvestment = peopleCoop.TotalExpected;
            decimal totalExpenses = peopleCoop.TotalExpenses;
            decimal totalFees = peopleCoop.SumFees;
            decimal currentBalance = coop.Budget;

            var accountSummaryBuilder = new StringBuilder();
            accountSummaryBuilder.AppendLine($"Account Summary for {coop.CoopName}:");
            accountSummaryBuilder.AppendLine();
            accountSummaryBuilder.AppendLine($"Initial Investment: {initialInvestment:0.##}€");
            accountSummaryBuilder.AppendLine($"Total Expenses: {totalExpenses:0.##}€");
            accountSummaryBuilder.AppendLine($"Total Fees: {totalFees:0.##}€");
            accountSummaryBuilder.AppendLine($"Current Balance: {currentBalance:0.##}€");
            accountSummaryBuilder.AppendLine();
            accountSummaryBuilder.AppendLine("Projects Information:");
            accountSummaryBuilder.AppendLine($"- Number of Projects: {peopleCoop.ProjectBoardList.Count}");
            accountSummaryBuilder.AppendLine($"- Number of Employees: {peopleCoop.ProjectBoardList.Sum(x => x.Employees.Count)}");
            accountSummaryBuilder.AppendLine();
            accountSummaryBuilder.AppendLine("Financial Overview for Projects:");
            accountSummaryBuilder.AppendLine($"- Total Employee Salaries: {projectionResult.totalEmployeeSalaryFormatted}€");
            accountSummaryBuilder.AppendLine($"- Total Expenses: {projectionResult.totalExpensesFormatted}€");
            accountSummaryBuilder.AppendLine($"- Net Benefit: {projectionResult.totalNetBenefitFormatted}€");
            accountSummaryBuilder.AppendLine();
            accountSummaryBuilder.AppendLine("Thank you for your continued support and involvement in our cooperative.");

            var months = month ?? 0;
            string simulationPeriod = $"the projected benefit for {peopleCoop.ProjectBoardList.Count:N0} projects over {months} months is {globalBenefit:0.000}.";

            return new ProjectionSummary
            {
                SimulationPeriod = simulationPeriod,
                ProjectionResult = projectionResult.projectBoardList,
                AccountSummary = accountSummaryBuilder.ToString(),
                TotalManagerSalary = managerSalary,
                TotalEmployeeSalary = totalEmployeeSalary,
                GrandTotal = managerSalary + totalEmployeeSalary + totalStepBudget,
                TotalInvestment = initialInvestment,
                TotalExpenses = totalExpenses,
                TotalFees = totalFees,
                CurrentBalance = currentBalance,
                NumberOfProjects = peopleCoop.ProjectBoardList.Count,
                NumberOfEmployees = projectionResult.projectBoardList.SelectMany(pb => pb.Employees).Distinct().Count(),
                TotalEmployeeSalariesFormatted = projectionResult.totalEmployeeSalaryFormatted,
                ManagerSalaryFormatted = managerSalary.ToString("0.##"),
                TotalProjectExpensesFormatted = projectionResult.totalExpensesFormatted,
                NetBenefitFormatted = projectionResult.totalNetBenefitFormatted
            };
        }

        private void ApplyProjectionSummaryToViewBag(ProjectionSummary projectionSummary)
        {
            ViewBag.simulationPeriod = projectionSummary.SimulationPeriod;
            ViewBag.projectionResult = projectionSummary.ProjectionResult;
            ViewBag.TotalManagerSalary = projectionSummary.TotalManagerSalary;
            ViewBag.TotalEmployeeSalary = projectionSummary.TotalEmployeeSalary;
            ViewBag.GrandTotal = projectionSummary.GrandTotal.ToString("0.##");
            ViewBag.AccountSummary = projectionSummary.AccountSummary;
            ViewBag.TotalInvestment = $"Initial investment: {projectionSummary.TotalInvestment:0.##}€\n";
            ViewBag.TotalExpenses = $"Total Expenses: {projectionSummary.TotalExpenses:0.##}€\n";
            ViewBag.TotalFees = $"Total Fees: {projectionSummary.TotalFees:0.##}€\n";
            ViewBag.CurrentBalance = $"Current Balance: {projectionSummary.CurrentBalance:0.##}€\n";
            ViewBag.NumberOfProjects = projectionSummary.NumberOfProjects;
            ViewBag.NumberOfEmployees = projectionSummary.NumberOfEmployees;
            ViewBag.TotalEmployeeSalaries = projectionSummary.TotalEmployeeSalariesFormatted;
            ViewBag.ManagerSalary = projectionSummary.ManagerSalaryFormatted;
            ViewBag.TotalProjectExpenses = projectionSummary.TotalProjectExpensesFormatted;
            ViewBag.NetBenefit = $"Total net benefit: {projectionSummary.NetBenefitFormatted}€\n";
        }

        private ExpenseBreakdown BuildExpenseBreakdown(PeopleCoop peopleCoop)
        {
            var expenseByCategory = peopleCoop.ProjectBoardList
              .SelectMany(projectBoard => projectBoard.Steps)
              .GroupBy(stepProject => stepProject.StepCategorie?.Name ?? "Uncategorized")
              .Select(categoryGroup => new
              {
                  Category = categoryGroup.Key,
                  Total = categoryGroup.Sum(stepProject => stepProject.StepCategorieId == 3 ? stepProject.StepBudget + stepProject.Employee.DailySalary : stepProject.StepBudget)
              })
              .ToDictionary(x => x.Category, x => x.Total);

            var expenseByCategoryAndDate = peopleCoop.ProjectBoardList
           .SelectMany(projectBoard => projectBoard.Steps)
           .GroupBy(stepProject => new { Category = stepProject.StepCategorie?.Name ?? "Uncategorized", Month = stepProject.ReviewDate.ToString("MMMM yyyy") })
           .Select(group => new ExpenseByCategoryAndDateModel
           {
               Category = group.Key.Category,
               Month = group.Key.Month,
               Total = group.Sum(stepProject => stepProject.StepCategorieId == 3 ? stepProject.StepBudget + stepProject.Employee.DailySalary : stepProject.StepBudget)
           })
           .ToList();

            var soldGoats = _context.Livestock
                .Where(goat => goat.IsSold && goat.SellDate != null)
                .AsEnumerable()
                .GroupBy(goat => goat.SellDate.Value.ToString("MMMM yyyy"))
                .Select(group => new
                {
                    SellDate = group.Key,
                    TotalPrice = group.Sum(goat => goat.Price)
                })
                .ToDictionary(x => x.SellDate, x => x.TotalPrice);

            var expenseByMonth = expenseByCategoryAndDate.GroupBy(item => item.Month);
            var netProfitByMonthList = new List<(DateTime MonthYear, decimal NetProfit)>();

            foreach (var group in expenseByMonth)
            {
                var monthWithYear = group.Key;
                var totalExpenses = group.Sum(item => item.Total);
                var totalRevenue = soldGoats.ContainsKey(monthWithYear) ? soldGoats[monthWithYear] : 0;
                var netProfit = totalRevenue - totalExpenses;
                var dateTime = DateTime.ParseExact(monthWithYear, "MMMM yyyy", CultureInfo.InvariantCulture);

                netProfitByMonthList.Add((dateTime, netProfit));
            }

            var netProfitByMonth = netProfitByMonthList.ToDictionary(x => x.MonthYear.ToString("MMMM yyyy"), x => x.NetProfit);

            return new ExpenseBreakdown
            {
                ExpenseByCategory = expenseByCategory,
                ExpenseByCategoryAndDate = expenseByCategoryAndDate,
                SoldLivestock = soldGoats,
                NetProfitByMonth = netProfitByMonth
            };
        }

        private GoatInsights BuildGoatInsights(PeopleCoop peopleCoop)
        {
            var goatService = new GoatService();
            var goats = peopleCoop.Livestocks.Where(livestock => livestock.LivestockType == "Goat" && !livestock.IsSold).ToList();

            decimal foodQuantity = goatService.CalculateFoodQuantity(goats);
            decimal shelterSize = goatService.CalculateShelterSize(goats);
            decimal totalWeight = goats.Sum(goat => goat.Weight);
            decimal meatProduction = goatService.CalculateMeatProduction(totalWeight);
            decimal manureProduction = goatService.CalculateManureProduction(goats.Count);

            int numberOfYears = 1;
            decimal mortalityPercentage = 5;
            decimal averageKidsPerBirth = 2;

            int maleAdultCount = goats.Count(goat => goat.Gender == LivestockGender.Male && goat.Age >= 12);
            int femaleAdultCount = goats.Count(goat => goat.Gender == LivestockGender.Female && goat.Age >= 12);
            int maleLambCount = goats.Count(goat => goat.Gender == LivestockGender.Male && goat.Age < 12);
            int femaleLambCount = goats.Count(goat => goat.Gender == LivestockGender.Female && goat.Age < 12);
            int projectedGoatCount = goatService.CalculateProjectedGoatCount(femaleAdultCount, maleAdultCount, numberOfYears, mortalityPercentage, averageKidsPerBirth);

            var goatInformation = new List<string>
            {
                $"For {maleAdultCount}  adult male goats",
                $"{femaleAdultCount}  adult female goats",
                $"{maleLambCount} male lambs",
                $"{femaleLambCount} female lambs",
                $"you will need to plan {foodQuantity} Kg/day of food",
                $"The shelter size should be {shelterSize} m²",
                $"The expected meat production is {meatProduction:0.##} Kg",
                $"and you can expect a manure production of {manureProduction} Kg per year"
            };

            var projectedGoatCountInfo = $"Based on the provided data of an initial count of {maleAdultCount + femaleAdultCount} goats, including a mortality rate of {mortalityPercentage}%, and an average of {averageKidsPerBirth} kids per birth, the projected goat count after {numberOfYears} year is estimated to be {projectedGoatCount} goats";

            return new GoatInsights
            {
                GoatInformation = goatInformation,
                ProjectedGoatCountInfo = projectedGoatCountInfo
            };
        }

        private record ProjectionSummary
        {
            public string SimulationPeriod { get; init; }
            public List<ProjectBoard> ProjectionResult { get; init; }
            public string AccountSummary { get; init; }
            public decimal TotalManagerSalary { get; init; }
            public decimal TotalEmployeeSalary { get; init; }
            public decimal GrandTotal { get; init; }
            public decimal TotalInvestment { get; init; }
            public decimal TotalExpenses { get; init; }
            public decimal TotalFees { get; init; }
            public decimal CurrentBalance { get; init; }
            public int NumberOfProjects { get; init; }
            public int NumberOfEmployees { get; init; }
            public string TotalEmployeeSalariesFormatted { get; init; }
            public string ManagerSalaryFormatted { get; init; }
            public string TotalProjectExpensesFormatted { get; init; }
            public string NetBenefitFormatted { get; init; }
        }

        private record ExpenseBreakdown
        {
            public Dictionary<string, decimal> ExpenseByCategory { get; init; }
            public List<ExpenseByCategoryAndDateModel> ExpenseByCategoryAndDate { get; init; }
            public Dictionary<string, decimal> SoldLivestock { get; init; }
            public Dictionary<string, decimal> NetProfitByMonth { get; init; }
        }

        private record GoatInsights
        {
            public List<string> GoatInformation { get; init; }
            public string ProjectedGoatCountInfo { get; init; }
        }
        private async Task<(List<ProjectBoard> projectBoardList, string totalEmployeeSalaryFormatted, string totalExpensesFormatted, string totalNetBenefitFormatted)> GetProjection(List<Project> projects, decimal maxDuration)
        {
            List<ProjectBoard> projectBoardList = new List<ProjectBoard>();
            List<(ProjectionPerPeriod, ProjectBoard)> projectionList = GetProjectionListProjects(projects);

            decimal totalNetBenefit = 0;
            decimal totalEmployeeSalary = 0;
            decimal totalExpenses = 0;

            foreach (var (projection, projectBoard) in projectionList)
            {
                try
                {
                    ProjectProduction response = await _apiClient.CallApiProductionPlanAsync(projection);
                    List<Projection> projections = response.projectionsPerYear;
                    decimal globalBenefit = response.globalProjectedBenefit;
                    decimal netBenefit = globalBenefit - projectBoard.EmployeesSalary - (projectBoard.TotalStepsBudget - projectBoard.Project.ProjectBudget);
                    totalNetBenefit += netBenefit;
                    totalEmployeeSalary += projectBoard.EmployeesSalary;
                    totalExpenses += projectBoard.TotalStepsBudget - projectBoard.Project.ProjectBudget;
                    projectBoard.GeneratedProduction = response.projectionsPerYear.FirstOrDefault().generatedProduction;
                    projectBoardList.Add(projectBoard);
                }
                catch (Exception ex)
                {
                    throw ;
                }
            }

            //responseProjection.AppendLine($"Overall Financial Summary:");
            //responseProjection.AppendLine($"For {projectBoardList.Count} projects ({GetProjectNames(projectBoardList)}), allocate {projectBoardList.Count} employees to tasks. The total expenses amount to {totalExpenses:0.000}€, resulting in a net benefit of {totalNetBenefit:0.000}€.");
            ViewBag.Projection = responseProjection.ToString();
            string totalEmployeeSalaryFormatted = totalEmployeeSalary.ToString("0.##");
            string totalExpensesFormatted = totalExpenses.ToString("0.##");
            string totalNetBenefitFormatted = totalNetBenefit.ToString("0.##");

            return (projectBoardList, totalEmployeeSalaryFormatted, totalExpensesFormatted, totalNetBenefitFormatted);
        }

        private string GetProjectNames(List<ProjectBoard> projectBoardList)
        {
            List<string> projectNames = projectBoardList.Select(pb => pb.Project.Name).ToList();
            return string.Join(", ", projectNames);
        }
        [HttpPost]
        public async Task<ActionResult<ProjectProduction>> GetSimulation(SimulationRequestModel model)
        {
            var projects = new List<Business.Cooperative.BusinessModel.BusinessProject>();

            string[] inputArray = model.ProjectList.Split(',');
            List<int> intList = new List<int>();
            foreach (string s in inputArray)
            {
                intList.Add(int.Parse(s));
            }

            try
            {
                foreach (var projectId in intList)
                {
                    var project = await _context.Project
                        .Where(p => p.ProjectId == projectId)
                        .Select(p => new { p.Name, p.Efficiency, p.DurationInMonth, p.ProjectBudget, p.PictureUrl })
                        .FirstOrDefaultAsync();

                    if (project == null)
                    {
                        return NotFound();
                    }

                    var projectObject = new Business.Cooperative.BusinessModel.BusinessProject
                    {
                        Name = project.Name,
                        Efficiency = project.Efficiency,
                        DurationInMonth = project.DurationInMonth,
                        ProjectBudget = project.ProjectBudget,
                        PictureUrl = project.PictureUrl
                    };
                    projects.Add(projectObject);
                }

                Goal goal = new Goal
                {
                    GoalToReach = model.GoalToReach,
                    Projects = projects
                };

                ProjectProduction result = await _apiClient.CallApiSimulationAsync(goal);
                int numProjects = result.projectionsPerYear.Count;
                decimal simulationperiodinMonth = result.projectionsPerYear.FirstOrDefault().numberOfMonth;
                int months = (int)(simulationperiodinMonth % 12);
                int years = (int)simulationperiodinMonth / 12;
                var sentenceDetails = result.projectionsPerYear.Select(x => new { x.projectName, x.generatedProduction }).ToList();

                string sentence;
                if (months == 0)
                {
                    sentence = $"Based on current running projects, we anticipate that it will take {years} years to reach this target benefit.\n";
                }
                else
                {
                    sentence = $"Based on current running projects, we anticipate that it will take {years} years and {months} months to reach this target benefit.\n";
                }

                // Add sentence details
                sentence += " \n";
                for (int i = 0; i < sentenceDetails.Count; i++)
                {
                    sentence += $"\n{sentenceDetails[i].projectName}: {sentenceDetails[i].generatedProduction.ToString("0.##")} €\n";
                    if (i < sentenceDetails.Count - 1)
                    {
                        sentence += ", ";
                    }
                }

                return Json(new { Sentence = sentence });


            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes.

                // Return a BadRequest response with an error message.
                return BadRequest($"Failed to get simulation: {ex.Message}");
            }
        }        // GET: Coops/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Coops/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CoopStartViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Create a new coop object using the form values
                var coop = new Model.Cooperative.Coop
                {
                    CoopName = model.Coop.CoopName,
                    Budget = model.Coop.Budget
                };
                ApplicationUser applicationUser = await _userManager.GetUserAsync(User);
                applicationUser.FirstName = model.Membre.Person.FirstName;
                applicationUser.LastName = model.Membre.Person.LastName;
                //person.CoopUser = applicationUser;
                // Create a new member object using the form values
                var membre = new Model.Cooperative.Membre
                {
                    Person = new ConnectedMember
                    {
                        FirstName = model.Membre.Person.FirstName,
                        LastName = model.Membre.Person.LastName,
                        IdNumber = model.Membre.Person.IdNumber,
                        CoopUser = applicationUser // Set this property to null as it is not used
                    },
                    FeesPerYear = model.Membre.FeesPerYear
                };

                // Add the new member to the membres list of the coop object
                coop.Membres.Add(membre);

                // Add the new coop to the context and save changes
                _context.Add(coop);
                await _context.SaveChangesAsync();

                // Redirect to the "Create" action of the "People" controller, passing the ID of the new coop
                return RedirectToAction("Create", "People", new { id = coop.IdCoop });
            }

            return View();
        }


        // GET: Coops/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coop = await _context.Coop.FindAsync(id);
            if (coop == null)
            {
                return NotFound();
            }
            return View(coop);
        }

        // POST: Coops/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCoop,CoopName,Budget")] Model.Cooperative.Coop coop)
        {
            if (id != coop.IdCoop)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(coop);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CoopExists(coop.IdCoop))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(coop);
        }

        // GET: Coops/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coop = await _context.Coop
                .FirstOrDefaultAsync(m => m.IdCoop == id);
            if (coop == null)
            {
                return NotFound();
            }

            return View(coop);
        }

        // POST: Coops/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var coop = await _context.Coop.FindAsync(id);
            _context.Coop.Remove(coop);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CoopExists(int id)
        {
            return _context.Coop.Any(e => e.IdCoop == id);
        }
    }
}