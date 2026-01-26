using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Cooperative.Model
{
    public class StepCategorie
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [InverseProperty(nameof(StepProject.StepCategorie))]
        public ICollection<StepProject> StepProjects { get; set; } = new List<StepProject>(); // Collection of StepProject objects

        protected StepCategorie()
        {
        }

        public StepCategorie(string name)
        {
            Name = name;
        }
    }
}
