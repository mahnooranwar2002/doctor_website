using System.ComponentModel.DataAnnotations;

namespace doctorWeb.Models
{
    public class Appointment
    {
        [Key]
        public int id { get; set; }

        public int user_id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string date { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string trackingNumber { get; set; }
        public string massage { get; set; }
        public int doctor_id { get; set; }
        public Doctor doctors { get; set; }


    }
}
