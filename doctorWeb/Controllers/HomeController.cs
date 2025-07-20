using System.Diagnostics;
using doctorWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace doctorWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private myContext _Context;
        public HomeController(ILogger<HomeController> logger, myContext myContexts)
        {
            _Context = myContexts;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var login = HttpContext.Session.GetString("user_session");
            if (login != null)
            {
                var doctor = _Context.tbl_Doctor.Where(e => e.status == 1).ToList();
                var user_data = _Context.tbl_users.FirstOrDefault(e => e.id == int.Parse(login));
                MainModel mainModel = new MainModel()
                {
                    User_data = user_data,
                
                };
                TempData["users"] = "aaa";
                return View(mainModel);
              
            }
            else
            {
                TempData["user"] = "aaa";
            }

            return View();
        }
        public IActionResult about()
        {
            var login = HttpContext.Session.GetString("user_session");
            if (login != null)
            {
                var doctor = _Context.tbl_Doctor.Where(e => e.status == 1).ToList();
                var user_data = _Context.tbl_users.FirstOrDefault(e => e.id == int.Parse(login));
                MainModel mainModel = new MainModel()
                {
                    User_data = user_data,

                };
                TempData["users"] = "aaa";
                return View(mainModel);

            }
            else
            {
                TempData["user"] = "aaa";
            }

            return View();
        }
        public IActionResult contact()
        {
            var login = HttpContext.Session.GetString("user_session");
            if (login != null)
            {
                var doctor = _Context.tbl_Doctor.Where(e => e.status == 1).ToList();
                var user_data = _Context.tbl_users.FirstOrDefault(e => e.id == int.Parse(login));
                MainModel mainModel = new MainModel()
                {
                    User_data = user_data,

                };
                TempData["users"] = "aaa";
                return View(mainModel);

            }
            else
            {
                TempData["user"] = "aaa";
            }

            return View();
        }
        public IActionResult service()
        {
            var login = HttpContext.Session.GetString("user_session");
            if (login != null)
            {
                var doctor = _Context.tbl_Doctor.Where(e => e.status == 1).ToList();
                var user_data = _Context.tbl_users.FirstOrDefault(e => e.id == int.Parse(login));
                MainModel mainModel = new MainModel()
                {
                    User_data = user_data,

                };
                TempData["users"] = "aaa";
                return View(mainModel);

            }
            else
            {
                TempData["user"] = "aaa";
            }

            return View();
        }
        public IActionResult login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult resgister(users _user)
        {
            var regEmail = _Context.tbl_users.FirstOrDefault(e => e.email == _user.email);
            if (regEmail == null) {
                if (_user.confirm_password == _user.password) {

                    _user.status = 1;
                    _user.is_admin = 0;
                    _Context.tbl_users.Add(_user);
                    _Context.SaveChanges();
                    TempData["msg1"] = "The user is registered now ";
                    return RedirectToAction("login");

                }
                else {
                    TempData["msg1"] = "confirm password is wrong ! ";
                    return RedirectToAction("login");
                }
            }
            else
            {
                TempData["msg1"] = "The email is already registered";
                return RedirectToAction("login");
            }

        }
        public IActionResult logined(string useremail, string userpassword)
        {
            var data = _Context.tbl_users.FirstOrDefault(e => e.email == useremail);
            var doctor_login = _Context.tbl_Doctor.FirstOrDefault(e => e.email == useremail);
            var admin_login = _Context.tbl_admin.FirstOrDefault(e => e.email == useremail);
            if (data != null && data.password == userpassword)
            {
                if (data.status == 1) // Active User
                {
                    if (data.is_admin == 1) // Admin User
                    {
                        HttpContext.Session.SetString("admin_session", data.id.ToString());
                        return RedirectToAction("Index", "Admin");
                    }
                    else // Regular User
                    {
                        HttpContext.Session.SetString("user_session", data.id.ToString());
                        return RedirectToAction("Index"); // Redirect to user dashboard or relevant page
                    }
                }

                else // Handle unexpected status values
                {
                    TempData["msg"] = "your account is deactivate by admin.";
                    return View("login");
                    // Optionally, redirect to an error page
                }
            } 
            if(doctor_login != null &&  doctor_login.password == userpassword)
            {
                if (doctor_login.status == 1)
                {
                    HttpContext.Session.SetString("doctorSession", doctor_login.Id.ToString());
                    return RedirectToAction("Index", "doctor");
                }
                else
                {
                    TempData["msg"] = "your account is deactivate by admin.";
                    return View("login");
                }
            }
            if (admin_login != null && admin_login.pasword == userpassword)
            {
            
                
                    HttpContext.Session.SetString("adminSession", admin_login.id.ToString());
                    return RedirectToAction("Index", "admin");
                
           
            }

            else
            {
                // Invalid login attempt (email not found or incorrect password)
                TempData["msg"] = "Invalid email or password.";
                return View("login");
            }
        }
        public IActionResult createAppointment()
        {
            var login = HttpContext.Session.GetString("user_session");
            if (login != null)
            {
                var doctor = _Context.tbl_Doctor.Where(e => e.status == 1).ToList();
                var user_data = _Context.tbl_users.FirstOrDefault(e => e.id == int.Parse(login));
                MainModel mainModel = new MainModel()
                {  
                    User_data=user_data,
                    doctors_details = doctor
                };
                TempData["users"] = "aaa";
                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login");
            }
           
        }
        [HttpPost]
        public IActionResult createAppointment(Appointment _appointment)
        {
            var login = HttpContext.Session.GetString("user_session");
            var userLogined=_Context.tbl_users.FirstOrDefault(e=>e.id==int.Parse(login));
            _appointment.status = "pending";
            _appointment.time = "not approve";
            _appointment.email = userLogined.email;
            _appointment.name = userLogined.name;
            _appointment.user_id = int.Parse(login);
            Random random = new Random();
            var ran = random.Next(000000, 11111).ToString();
            _appointment.trackingNumber = "Nav - "+ran;
            _Context.tbl_Appointment.Add(_appointment);
            _Context.SaveChanges();
            TempData["msg"] = "Thankyou for appoitment  and appoitment tracking number is"+ _appointment.trackingNumber;
            return RedirectToAction("createAppointment");



        }
        public IActionResult user_profile(int id)
        {
            var login = HttpContext.Session.GetString("user_session");
            if (login != null)
            {
                var doctor = _Context.tbl_Doctor.Where(e => e.status == 1).ToList();
                var user_data = _Context.tbl_users.FirstOrDefault(e => e.id == int.Parse(login));
                MainModel mainModel = new MainModel()
                {
                    User_data = user_data,
                    doctors_details = doctor
                };
                TempData["users"] = "aaa";
                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login");
            }
        }
        [HttpPost]
        public IActionResult user_profile(users _user)
        {
            _Context.tbl_users.Update(_user);
            _Context.SaveChanges();
            TempData["msg"] = "your profile is update now !" ;
            return RedirectToAction("user_profile");
        }
        public IActionResult user_appoitments()
        {
            var login = HttpContext.Session.GetString("user_session");
            if (login != null)
            {
                var doctor = _Context.tbl_Doctor.Where(e => e.status == 1).ToList();
                var user_data = _Context.tbl_users.FirstOrDefault(e => e.id == int.Parse(login));
                var appointmenet_data = _Context.tbl_Appointment.Include(p=>p.doctors).Where(a => a.user_id == int.Parse(login)).ToList();
                MainModel mainModel = new MainModel()
                {
                    appointment_Details=appointmenet_data,
                    User_data = user_data,
                 
                };
                TempData["users"] = "aaa";
                return View(mainModel);
            }
            else
            {
                return RedirectToAction("login");
            }
        }
        public IActionResult delete_appiont(int id)
        {
            var login = HttpContext.Session.GetString("user_session");
            var del = _Context.tbl_Appointment.Find(id);
            _Context.tbl_Appointment.Remove(del);
            _Context.SaveChanges();
            return RedirectToAction("user_appoitments","home", new { id = int.Parse(login) });
        }
     

    }
}
