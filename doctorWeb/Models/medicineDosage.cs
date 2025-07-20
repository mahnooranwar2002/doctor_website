using System.ComponentModel.DataAnnotations;

namespace doctorWeb.Models
{
    public class medicineDosage
    {
        [Key]
        public int id { get; set; }
        public string user_name { get; set; }
        public int user_id { get; set; }
        public string medicine_name { get; set; }
        public string dosage { get; set; }
    }
}
