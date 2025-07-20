using System.ComponentModel.DataAnnotations;

namespace doctorWeb.Models
{
    public class users
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string confirm_password { get; set; }
        public int status { get; set; }
        public int is_admin { get; set; }

    }
}
