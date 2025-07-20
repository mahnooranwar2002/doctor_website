using System.ComponentModel.DataAnnotations;

namespace doctorWeb.Models
{
    public class admin
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string pasword { get; set; }
    }
}
