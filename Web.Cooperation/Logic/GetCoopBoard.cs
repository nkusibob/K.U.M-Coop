using Microsoft.EntityFrameworkCore;
using Model.Cooperative;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Web.Cooperation.Models.ViewModel;

namespace Web.Cooperation.Logic
{
    public class GetCoopBoard
    {
        internal readonly CooperativeContext _context;
        public GetCoopBoard(CooperativeContext context)
        {
            _context = context;
        }

        internal PeopleCoop FindUserCommunity(ApplicationUser applicationUser)
        {
            Membre connectedPerson = GetConnectedMember(applicationUser);
            Coop coop = connectedPerson.MyCoop;
            Coop coopProject = GetCurrentCop(connectedPerson);
            var projectBoardList = GetProjectBoardList(coopProject);
            PeopleCoop peopleCoop = GetPeopleCoop(coop, projectBoardList.ProjectBoardList);
            peopleCoop.InitialInvestiment = projectBoardList.TotalBudget;
            peopleCoop.TotalExpenses = projectBoardList.ProjectBoardList.Sum(x => x.TotalStepsBudget);
            peopleCoop.Livestocks = GetLivestockForCoop(coop.IdCoop);
            return peopleCoop;
        }

        private List<Livestock> GetLivestockForCoop(int idCoop)
        {
           return _context.Livestock.Where(i => i.CoopId == idCoop && !i.IsSold).ToList();
        }

        internal (decimal TotalBudget, List<ProjectBoard> ProjectBoardList) GetProjectBoardList(Coop coopProject)
        {
            List<Project> projects = coopProject.Projects.ToList();
            decimal totalBudget = 0;
            List<ProjectBoard> projectBoardList = new List<ProjectBoard>(); // Initialize an empty list

            foreach (Project project in projects)
            {
                
                ProjectBoard projectBoard = GetProjectBoard(project);
                if (projectBoard == null)
                    continue;
                if (!projectBoardList.Any(pb => pb.Project == projectBoard.Project))
                {
                    projectBoardList.Add(projectBoard);
                    totalBudget += project.ProjectBudget;
                }
            }

            return (totalBudget, projectBoardList);
        }



        internal Membre GetConnectedMember(ApplicationUser applicationUser)
        {
            Membre connectedPerson = GetCurrentUser(applicationUser);
            if (connectedPerson == null)
            {
                throw new System.Exception();
            }

            return connectedPerson;
        }

        internal Membre GetCurrentUser(ApplicationUser applicationUser)
        {
            string phone = applicationUser?.PhoneNumber; // will give the user's Email
            Person person = _context.Person.Where(c => c.PhoneNumber == phone).FirstOrDefault();
            Membre connectedPerson = _context.Membre
            .Include(m => m.MyCoop).Include( c => c.Person) // Include the related Person property
            .FirstOrDefault(p => p.Person.PersonId == person.PersonId);
            
            return connectedPerson;
        }


        internal Coop GetCurrentCop(Membre connectedPerson)
        {
            Coop coop = connectedPerson.MyCoop;
            Coop coopProject = _context.Coop.Include(x => x.Projects).Where(x => x.IdCoop == coop.IdCoop).FirstOrDefault();
            if (coop == null)
            {
                throw new System.Exception(); ;
            }

            return coopProject;
        }


        internal ProjectBoard GetProjectBoard(Project project)
        {
            var employeeManager = _context.Manager
                .Include(x => x.ManagedEmployees)
                    .ThenInclude(me => me.Person)
                .Include(x => x.Person)
                .Include(x => x.Project)
                .FirstOrDefault(x => x.Project != null && x.Project.ProjectId == project.ProjectId);

            if (employeeManager == null)
            {
                return null;
            }

            employeeManager.SetProjectBudget(project.ProjectBudget);

            GetStepsDetailsPerProject(project, employeeManager);

            List<Employee> employees = employeeManager.ManagedEmployees?
                .Where(e => e != null)
                .ToList() ?? new List<Employee>();

            var projectSteps = _context.StepProject
                .Where(s => s.Project != null && s.Project.ProjectId == project.ProjectId)
                .Include(s => s.StepCategorie)
                .Include(s => s.Employee)
                    .ThenInclude(e => e.Manager)
                .Include(s => s.Employee)
                    .ThenInclude(e => e.Person)
                .ToList();

            employeeManager.UpdateBudget();

            ProjectBoard projectBoard = CreatorManager.CreateProjectBoard();
            projectBoard.TotalStepsBudget = employeeManager.ManagerSalary + employeeManager.AfterStepBudget;
            projectBoard.EmployeesSalary = employees.Sum(x => x.CurrentEmployeeAllStepsSalary);
            projectBoard.Project = project;
            projectBoard.Employees = employees;
            projectBoard.coopManager = employeeManager;
            projectBoard.Steps = projectSteps;

            return projectBoard;
        }

        private void GetStepsDetailsPerProject(Project project, CoopManager manager)
        {
            if (manager == null)
                return;

            var stepProjectListCurrentProject = _context.StepProject
                .Where(p => p.Project != null && p.Project.ProjectId == project.ProjectId)
                .Include(e => e.Employee)
                    .ThenInclude(e => e.Manager)
                .Include(e => e.Employee)
                    .ThenInclude(p => p.Person)
                .Include(sc => sc.StepCategorie)
                .ToList();

            if (manager.ManagedEmployees == null)
                return;

            foreach (var item in stepProjectListCurrentProject)
            {
                if (item.Employee != null &&
                    !manager.ManagedEmployees.Any(e => e != null && e.EmployeeId == item.Employee.EmployeeId))
                {
                    manager.AddEmployee(item.Employee);
                }
            }

            // If Employee.Steps has no public setter, do not assign it directly here.
            // Either populate it through a method on Employee, or skip this part.

        }




        internal PeopleCoop GetPeopleCoop(Coop coop, List<ProjectBoard> projectBoardList)
        {
            List<Membre> OnlineMembers = GetOnlineMembers(coop);
            List<OfflineMember> offlineMembers = _context.OfflineMember.Include(p => p.Person)
                       .Where(x => x.MyCoop == coop).ToList();
            //UnlistNewConnectedMember(OnlineMembers, offlineMembers);
            decimal SumFees = OnlineMembers.ToList().Sum(x => x.FeesPerYear) +
                              offlineMembers.ToList().Sum(x => x.FeesPerYear);
            PeopleCoop peopleCoop = new PeopleCoop()
            {
                SumFees = SumFees,
                PersonList = OnlineMembers,
                ProjectBoardList = projectBoardList,
                OfflineMembers = offlineMembers
            };

            return peopleCoop;
        }



        private List<Membre> GetOnlineMembers(Coop coop)
        {
            var OnlineMembersTest = (from m in _context.Membre
                                 join p in _context.Person on m.Person.PersonId equals p.PersonId into personJoin
                                 from person in personJoin.DefaultIfEmpty()
                                 where m.MyCoop.IdCoop == coop.IdCoop
                                 select new
                                 {
                                     Membre = m,
                                     Person = person
                                 }).ToList();


            foreach (var item in OnlineMembersTest)
            {
                // If the Person property is null, set it to the associated Person entity
                if (item.Membre.Person != null)
                {
                    item.Membre.SyncContactFromPerson();
                }
            }
            List<Membre> OnlineMembers = _context.Membre
            .Include(m => m.Person)
        
            .Where(x => x.MyCoop.IdCoop == coop.IdCoop)
            .ToList();

            return OnlineMembers;
        }
    }
}
