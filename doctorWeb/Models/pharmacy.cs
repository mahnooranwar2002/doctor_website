using System.ComponentModel.DataAnnotations;

namespace doctorWeb.Models
{
    public class pharmacy
    {
        [Key]
        public int id { get; set; }
        public string MedicineName { get; set; }
        public string GenericName { get; set; }
        public int Units { get; set; }
        public string Form { get; set; }
        public string Indication { get; set; }
        public string ExpirationDate { get; set; }
        public int Quantity { get; set; }
        public int price { get; set; }
        public int status { get; set; }
        public string batch_number { get; set; }
        public string Strength { get; set; }
    }
}
