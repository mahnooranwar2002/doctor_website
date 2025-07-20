using System.ComponentModel.DataAnnotations;

namespace doctorWeb.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }
        public string email { get; set; }
        public string pic { get; set; }
        
        public  int status {  get; set; }
        public string password { get; set; }

         public int departId { get; set; }
        public  Department department { get; set; }

        public List<Appointment> appointment_data { get; set; } 

    }
}
