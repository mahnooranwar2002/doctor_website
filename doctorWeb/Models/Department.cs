using System.ComponentModel.DataAnnotations;

namespace doctorWeb.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public List<Doctor> doct { get; set; }
    }
}
