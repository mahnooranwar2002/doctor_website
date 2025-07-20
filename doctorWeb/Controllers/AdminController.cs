using doctorWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace doctorWeb.Controllers
{
    public class AdminController : Controller
    {
        private myContext _Context;
        private IWebHostEnvironment _evn;
        public AdminController(myContext myContexts, IWebHostEnvironment evn)
        {
            _Context = myContexts;
            _evn = evn;
        }
        public IActionResult Index()
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("login", "home");
            }
        }

       /*Depart CRUD*/
        public IActionResult depart_details()
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {
                var department_list = _Context.tbl_Departments.ToList();
                MainModel model = new MainModel()
                {
                    department_details = department_list
                };
                if (department_list.Count == 0)
                {

                    TempData["error"] = "There is not any department is added yet !";
                }
                return View(model);
            }
            else
            {
                return RedirectToAction("login", "home");

            }

        }
        [HttpPost]
        public IActionResult add_depart(Department _depart)
        {
            _Context.tbl_Departments.Add(_depart);
            _Context.SaveChanges();
            TempData["msg"] = "The Depart is added Successsfully !";
            return RedirectToAction("depart_details","admin");
            
        }
        public IActionResult deldepart(int Id)
        {
         var delid = _Context.tbl_Departments.Find(Id);
            _Context.tbl_Departments.Remove(delid);
            _Context.SaveChanges();
            return RedirectToAction("depart_details", "admin");
        }
         public IActionResult updateDepart(int Id)
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {

           

            var department_list = _Context.tbl_Departments.Find(Id);
            MainModel model = new MainModel()
            {
                depart_data=department_list
            };

            return View(model);
            }
            else
            {
                return RedirectToAction("depart_details", "admin");
            }
        }
        [HttpPost]
        public IActionResult updateDepart(Department _depart)
        {
            _Context.tbl_Departments.Update(_depart);
            _Context.SaveChanges();
            return RedirectToAction("depart_details");
        }

        /*Doctor CRUD */

        public IActionResult Doctor_details()
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {
                var DoctorsList = _Context.tbl_Doctor.ToList();

                var department_list = _Context.tbl_Departments.ToList();
                MainModel model = new MainModel()
                {
                    department_details = department_list,
                    doctors_details = DoctorsList
                };
                if (DoctorsList.Count == 0)
                {
                    TempData["error"] = "There is not any doctor is added yet !";
                }
                return View(model);
            }
            else
            {
                return RedirectToAction("depart_details", "admin");

            }
        }
        [HttpPost]
        public IActionResult add_doc(Doctor _doc,IFormFile pic)
        {
            var filename = Path.GetFileName(pic.FileName);
            var getExtension = Path.GetExtension(pic.FileName);
            Random ran = new Random();
            var email=_Context.tbl_Doctor.FirstOrDefault(r=>r.email==_doc.email);
            if (email == null)
            {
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
                    _Context.tbl_Doctor.Add(_doc);
                    _Context.SaveChanges();
                    TempData["msg"] = "The doctor is added successfully";
                    return RedirectToAction("Doctor_details");
                }
                else
                {
                    TempData["msg"] = "invalid Image of the Doctor  !";
                    return RedirectToAction("Doctor_details");
                }
            
            }
            else{
              
                TempData["msg"] = "The doctor email is already Registered !";
                return RedirectToAction("Doctor_details");
            }

        }
        public IActionResult updateStatusDoctor(int Id)
        {
            var findID = _Context.tbl_Doctor.Find(Id);
            if ( findID.status == 1)
            {
                findID.status = 0;
            }
            else
            {
                findID.status = 1;
            }
            _Context.SaveChanges();
            TempData["msg"] = "The doctor Status updated !";
            return RedirectToAction("Doctor_details");
        }
        public IActionResult deldoct(int Id)
        {
            var delid = _Context.tbl_Doctor.Find(Id);
            _Context.tbl_Doctor.Remove(delid);
            _Context.SaveChanges();
            return RedirectToAction("Doctor_details");

        }
        public IActionResult updateDoctor(int Id)
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {



                var find_id = _Context.tbl_Doctor.Find(Id);
                var department_list = _Context.tbl_Departments.ToList();
                var depart = _Context.tbl_Departments.FirstOrDefault(d => d.Id == find_id.departId);
                MainModel model = new MainModel()
                {
                    depart_data = depart,
                    department_details = department_list,
                    doctors_data = find_id
                };

                return View(model);
            }
            else
            {
                return RedirectToAction("login", "home");
            }
        }
        [HttpPost]
        public IActionResult updateDoctor(Doctor _doc, IFormFile pic)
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
                    _Context.tbl_Doctor.Update(_doc);
                    _Context.SaveChanges();
                    TempData["msg"] = "The doctor is update successfully";
                    return RedirectToAction("Doctor_details");
                }
                else
                {
                    TempData["msg"] = "invalid Image of the Doctor  !";
                    return RedirectToAction("Doctor_details");
                }

        }
        public IActionResult user_details()
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {
                var user_details = _Context.tbl_users.Where(u => u.is_admin == 0).ToList();
                MainModel mainModel = new MainModel()
                {
                    User_details = user_details,
                };
                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login", "home");
            }
        }

        public IActionResult updateStatusUser(int id)
        {
            var find_id = _Context.tbl_users.Find(id);
            if (find_id.status == 1)
            {
                find_id.status = 0;
            }
            else
            {
                find_id.status = 1;
            }
            _Context.SaveChanges();
            return RedirectToAction("user_details");
        }
        public IActionResult deluser(int id)
        {
            var find_id = _Context.tbl_users.Find(id);
            _Context.tbl_users.Remove(find_id);
            _Context.SaveChanges();
            return RedirectToAction("user_details");
        }
        public IActionResult appointments_details()
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {
                var appointments = _Context.tbl_Appointment.Include(e => e.doctors).ToList();
                MainModel mainModel = new MainModel()
                {
                    appointment_Details = appointments,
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
            var find_id = _Context.tbl_Appointment.Find(id);
            _Context.tbl_Appointment.Remove(find_id);
            _Context.SaveChanges();
            return RedirectToAction("appointments_details");
        }
        public IActionResult viewappointment_details(int id)
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {


                var appointments = _Context.tbl_Appointment.Find(id);
                var doctor = _Context.tbl_Doctor.FirstOrDefault(r => r.Id == appointments.doctor_id);

                MainModel mainModel = new MainModel()
                {
                    doctors_data = doctor,
                    appointment_Data = appointments
                };
                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login", "home");
            }
        }
        public IActionResult pharmacy_details()
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {


                var medicenes = _Context.tbl_pharmacy.ToList();
                MainModel mainModel = new MainModel()
                {
                    pharmacy_Details = medicenes
                };
                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login", "home");
            }
        }
        public IActionResult add_med(pharmacy _pharmacy)
        {
            string randomAlfha = "ABCDEFGHIJKLMNOPQURSTUVWXYZ";
            Random random= new Random();
            var numbers = random.Next(00000, 99999).ToString();
            char[] mydata = new char[5];
            for(int i = 0; i < 5; i++)
            {
                mydata[i] = randomAlfha[random.Next(randomAlfha.Length)];

            }
            string batch_number = new string(mydata);
            _pharmacy.batch_number = batch_number +"-"+ numbers;
            _pharmacy.Form = "ac";
            _Context.tbl_pharmacy.Add(_pharmacy);
            _Context.SaveChanges();
            TempData["msg"] = "The medicine is added successfully !";
            return RedirectToAction("pharmacy_details");
        }
        public IActionResult delmed(int id)
        {
            var find_id = _Context.tbl_pharmacy.Find(id);
            _Context.tbl_pharmacy.Remove(find_id);
            _Context.SaveChanges();
            return RedirectToAction("pharmacy_details");

        }
        public IActionResult updateStatusMed(int id)
        {
            var find_id = _Context.tbl_pharmacy.Find(id);
            if (find_id.status == 1)
            {
                find_id.status = 0;
            }
            else
            {
                find_id.status = 1;
            }
            _Context.SaveChanges();
            return RedirectToAction("pharmacy_details");

        }
        public IActionResult updateMed(int id)
        {
            var login = HttpContext.Session.GetString("adminSession");
            if (login != null)
            {

                var find_id = _Context.tbl_pharmacy.Find(id);


                MainModel mainModel = new MainModel()
                {
                    pharmacy_Data = find_id
                };
                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login", "home");
            }
        }
        [HttpPost]
        public IActionResult updateMed(pharmacy pharmacy)
        {
            _Context.tbl_pharmacy.Update(pharmacy);
            _Context.SaveChanges();
            return RedirectToAction("pharmacy_details");
        }
        
        public IActionResult logout()
        {
            HttpContext.Session.Remove("adminSession");

            return RedirectToAction("login", "home");
        } 

    }


    
}
