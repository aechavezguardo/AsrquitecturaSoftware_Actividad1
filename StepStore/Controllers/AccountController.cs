using System;
using System.Web.Mvc;
using System.Web.Security;
using StepStore.Models;
using StepStore.Repositories;
using StepStore.ViewModels;

namespace StepStore.Controllers
{
    /// <summary>
    /// MÓDULO DE AUTENTICACIÓN
    /// Patrón MVC + Repository + Factory (UserFactory en el seed)
    /// Seguridad: Forms Authentication + SHA256 hash
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IUsuarioRepository _usuarioRepo;

        public AccountController()
        {
            _usuarioRepo = new UsuarioRepository();
        }

        // GET: Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Catalog");

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = _usuarioRepo.ObtenerPorEmail(model.Email);
            if (usuario == null || usuario.PasswordHash != StepStoreDbInitializer.HashPassword(model.Password))
            {
                ModelState.AddModelError("", "Email o contraseña incorrectos.");
                return View(model);
            }

            // Autenticación segura con FormsAuthentication
            // Almacenamos "id|rol" en el ticket
            string userData = $"{usuario.UsuarioId}|{usuario.Rol}|{usuario.Nombre}";
            var ticket = new FormsAuthenticationTicket(
                1, usuario.Email, DateTime.Now,
                DateTime.Now.AddDays(model.Recordarme ? 30 : 1),
                model.Recordarme, userData, FormsAuthentication.FormsCookiePath);

            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
            var cookie = new System.Web.HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
            Response.Cookies.Add(cookie);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Catalog");
        }

        // GET: Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Catalog");
            return View(new RegisterViewModel());
        }

        // POST: Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_usuarioRepo.ExisteEmail(model.Email))
            {
                ModelState.AddModelError("Email", "Este email ya está registrado.");
                return View(model);
            }

            // PATRÓN FACTORY: creación estandarizada de usuario
            var nuevoUsuario = new Usuario
            {
                Nombre = model.Nombre,
                Email = model.Email,
                PasswordHash = StepStoreDbInitializer.HashPassword(model.Password),
                Rol = "cliente",
                FechaRegistro = DateTime.Now
            };

            _usuarioRepo.Agregar(nuevoUsuario);

            TempData["Success"] = "¡Registro exitoso! Ya puedes iniciar sesión.";
            return RedirectToAction("Login");
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "Catalog");
        }

        // GET: Account/Logout (para enlace directo)
        public ActionResult LogoutGet()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "Catalog");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _usuarioRepo is IDisposable d)
                d.Dispose();
            base.Dispose(disposing);
        }
    }
}
