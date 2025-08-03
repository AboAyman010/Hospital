using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Hospital.Models;
using Microsoft.EntityFrameworkCore;
using Hospital.DataAccess;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital.Controllers;

public class HomeController : Controller
{
  

    private readonly ILogger<HomeController> _logger;
    private ApplicationDbContext _Context = new();
    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
       
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Appointments()
    {

        var appointments = _Context.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient);
            

        return View(appointments.ToList());
    }

    // Controllers/HomeController.cs
    public IActionResult BookAnAppointment()
    {
        var viewModel = new BookAppointmentVM
        {
            Doctors = _Context.Doctors.ToList(),
            Patients = _Context.Patients.ToList()
        };

        return View(viewModel);
    }
    [HttpPost]
    public IActionResult BookAnAppointment(BookAppointmentVM model)
    {
        if (ModelState.IsValid)
        {
            _Context.Appointments.Add(model.Appointment);
            _Context.SaveChanges();
            return RedirectToAction("Appointments"); // »⁄œ «·ÕÃ“ —ÊÕ ·’›Õ… ⁄—÷ «·„Ê«⁄Ìœ
        }

        // ·Ê ›ÌÂ Œÿ√ ›Ì «·»Ì«‰« ° —Ã⁄ «·ﬁÊ«∆„ ⁄‘«‰ «·⁄—÷
        model.Doctors = _Context.Doctors.ToList();
        model.Patients = _Context.Patients.ToList();
        return View(model);
    }




    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
