using doctorWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace doctorWeb.Controllers
{
    public class DoctorController : Controller
    {
        public myContext mydContext;
        private IWebHostEnvironment _evn;
        public DoctorController(myContext _context, IWebHostEnvironment evn)
        {
            mydContext = _context;
            _evn = evn;
        }

        public IActionResult Index()
        {
            var login = HttpContext.Session.GetString("doctorSession");
            var userlogined = mydContext.tbl_Doctor.FirstOrDefault(e => e.Id == int.Parse(login));
            if (login != null)
            {
                MainModel mainModel = new MainModel() { doctors_data = userlogined };

                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login", "home");
            }
        }
        [HttpGet]
        public IActionResult AppointmentView(string _search)
        {
            var login = HttpContext.Session.GetString("doctorSession");
            if (login != null)
            {
                var userlogined = mydContext.tbl_Doctor.FirstOrDefault(e => e.Id == int.Parse(login));
                List<Appointment> list = new List<Appointment>();
                if (string.IsNullOrEmpty(_search))
                {
                    list = mydContext.tbl_Appointment.Where(e => e.doctor_id == int.Parse(login)).ToList();
                }
                else
                {
                    list = mydContext.tbl_Appointment.FromSqlInterpolated($"select * from tbl_Appointment where name like '%' + {_search} + '%' ").Where(e => e.doctor_id == int.Parse(login)).ToList();

                }
                MainModel mainModel = new MainModel()
                {
                    doctors_data = userlogined,
                    appointment_Details = list
                };

                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login", "home");
            }

        }
        public IActionResult delappointment(int id)
        {
            var find_id = mydContext.tbl_Appointment.Find(id);
            mydContext.tbl_Appointment.Remove(find_id);
            mydContext.SaveChanges();
            return RedirectToAction("AppointmentView");
        }
        public IActionResult viewappointment_details(int id)
        {
            var login = HttpContext.Session.GetString("doctorSession");
            if (login != null)
            {
                var userlogined = mydContext.tbl_Doctor.FirstOrDefault(e => e.Id == int.Parse(login));
                var appointments = mydContext.tbl_Appointment.Find(id);
                var medinice = mydContext.tbl_medicineDosage.Where(u => u.user_id == appointments.user_id).ToList();
                if (medinice.Count == 0)
                {
                    TempData["msg"] = "not medicine is added yet !";
                }
                MainModel mainModel = new MainModel()
                {
                    doctors_data = userlogined,
                    medicineDosage_Details = medinice,
                    appointment_Data = appointments
                };
                return View(mainModel);
            }
            else
            {

                return RedirectToAction("login", "home");
            }
        }
        public IActionResult add_Medi(int user_id)
        {
            //var finduser=mydContext.tbl_Appointment.Find(user_id);

            var login = HttpContext.Session.GetString("doctorSession");
            if (login != null)
            {
                var userlogined = mydContext.tbl_Doctor.FirstOrDefault(e => e.Id == int.Parse(login));

                var medicine = mydContext.tbl_pharmacy.Where(e => e.status == 1).ToList();
                var medicineDosage = mydContext.tbl_medicineDosage.Where(e => e.user_id == user_id).ToList();
                var userName = mydContext.tbl_users.Find(user_id);
                if (medicineDosage.Count == 0)
                {
                    TempData["msg"] = "not medicine is added yet !";
                }
                MainModel mainModel = new MainModel()
                {
                    doctors_data = userlogined,
                    medicineDosage_Details = medicineDosage,
                    pharmacy_Details = medicine,
                    User_data = userName
                };
                return View(mainModel);
            }
            else
            {

                return RedirectToAction("login", "home");
            }
        }
        [HttpPost]
        public IActionResult add_Medi(int user_id, medicineDosage _dosage)
        {
            var userName = mydContext.tbl_users.Find(user_id);
            _dosage.user_id = user_id;
            _dosage.user_name = userName.name;
            mydContext.tbl_medicineDosage.Add(_dosage);
            mydContext.SaveChanges();
            TempData["msgss"] = "The medicine is added successfully!";
            return RedirectToAction("add_Medi", "doctor", new { user_id });

        }
        public IActionResult deldosage(int id)
        {
            var find_id = mydContext.tbl_medicineDosage.Find(id);
            mydContext.tbl_medicineDosage.Remove(find_id);
            mydContext.SaveChanges();
            return RedirectToAction("add_Medi", "doctor", new { find_id.user_id });
        }
        public IActionResult logout()
        {

            HttpContext.Session.Remove("doctorSession");
            return RedirectToAction("login", "home");
        }
        public IActionResult profile()
        {
            var login = HttpContext.Session.GetString("doctorSession");
            if (login != null)
            {
                var userlogined = mydContext.tbl_Doctor.FirstOrDefault(e => e.Id == int.Parse(login));
                MainModel mainModel = new MainModel()
                {
                    doctors_data = userlogined,

                };
                return View(mainModel);

            }
            else
            {
                return RedirectToAction("login", "home");
            }


        }
        [HttpPost]
        public IActionResult profile(Doctor _doc, IFormFile pic)
        {
            var filename = Path.GetFileName(pic.FileName);
            var getExtension = Path.GetExtension(pic.FileName);
            Random ran = new Random();

            if (getExtension == ".jpg" || getExtension == ".png" || getExtension == ".jpeg")
            {
                string file_path = Path.GetFileName(pic.FileName);
                var R_num = ran.Next(0000, 9999).ToString();
                var name = file_path = R_num;
                string file_name = name + getExtension;
                string directory_path = Path.Combine(_evn.WebRootPath, "doctorsimg", file_name);
                FileStream fs = new FileStream(directory_path, FileMode.Create);
                pic.CopyTo(fs);
                _doc.pic = file_name;
                mydContext.tbl_Doctor.Update(_doc);
                mydContext.SaveChanges();
                TempData["msg"] = "The doctor is update successfully";
                return RedirectToAction("Doctor_details");
            }
            else
            {
                TempData["msg"] = "invalid Image of the Doctor  !";
                return RedirectToAction("Doctor_details");
            }

        }
    }
}
