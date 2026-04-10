using Microsoft.AspNetCore.Mvc;
using Giulipesca.Web.Models;
using Giulipesca.Web.ViewModels;
using System.Diagnostics;

namespace Giulipesca.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            if (model.Usuario == "giuli" && model.Contrasena == "123")
            {
                HttpContext.Session.SetString("UsuarioLogueado", model.Usuario);
                return RedirectToAction("Index", "Odontologoes");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View("Index", model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}