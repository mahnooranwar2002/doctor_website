namespace doctorWeb.Models
{
    public class MainModel
    {
        public List<Doctor> doctors_details { get; set; }
        public Doctor doctors_data { get; set; }
        public List<Department> department_details { get; set; }
        public Department depart_data { get; set; }
        public users User_data { get; set; }
        public List<users> User_details { get; set; }
        public List<Appointment> appointment_Details { get; set; }
        public Appointment appointment_Data { get; set; }
        public List<pharmacy> pharmacy_Details { get; set; }
        public pharmacy pharmacy_Data { get; set; }
        public List<medicineDosage> medicineDosage_Details { get; set; }
    }
}
