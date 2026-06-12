using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using AppWebBiblioteca.Models;

//librerias para el manejo de sesiones en la app web
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Diagnostics.Contracts;


namespace AppWebBiblioteca.Controllers
{
    public class UsersController : Controller
    {

        //variable para manejar la referecia de la api
        private BibliotecaAPI api;
        //controlador cliente
        private HttpClient client;
        //metodo encargado de mostrar el formulario de autenticacion
        public UsersController()
        {
            //se instancia la api
            api = new BibliotecaAPI();
            //se obtiene la referecia iniciar httpClient para su consumo
            client = api.Iniciar();
        }
        [HttpGet]
        public IActionResult Login() { 
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([Bind]User temp) {
            //variable para almacenar el token
            AutorizacionResponse autorizacion = null;

            temp.Fullname = temp.Email;
            temp.CreateDate = DateTime.Now;
            temp.Status = 'A';

            if (temp == null)
            {
                TempData["MensajeLogin"] = "Usuario o contraseña incorrectos...";
                return View();
            }

            HttpResponseMessage response = await client.PostAsJsonAsync<User>("/Users/Autenticar",temp);

            if (response.IsSuccessStatusCode) { 
                //se realiza la lectura de los datos en formato JSON
                var resultado= response.Content.ReadAsStringAsync().Result;
                //se convierte al objetc que alacena el token
                autorizacion = JsonConvert.DeserializeObject<AutorizacionResponse>(resultado);
            }
            if (autorizacion != null)
            {
                //se realiza el proceso de inicio de sesion
                var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
                identity.AddClaim(new Claim(ClaimTypes.Name, temp.Email));

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                //se almacena el token dentro de las variables de inicio de sesion 
                HttpContext.Session.SetString("token", autorizacion.Token);

                //se ubica al usuario dentro del formulario home
                return RedirectToAction("Index", "Home");
            }
            else {
                //no esta autorizado 
                TempData["MensajeLogin"] = "Usuario o contraseña incorrecta...";
                //se envia los datos del usuario
                return View(temp);

            }
        }//cierre del metodo

        //metodo encargargado de realizar el proceso de logout
        public async Task<IActionResult> Logout() {
            await HttpContext.SignOutAsync();//se cierra la sesion
            HttpContext.Session.SetString("token", "");//se librea el token
            return RedirectToAction("Index", "Home");//se ubica el usuario dentro de la pagina

        }

        [HttpGet]
        public IActionResult Register() { 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User temp) {

            // Verifica si el modelo cumple las validaciones de DataAnnotations
            if (!ModelState.IsValid)
            {
                // Si hay errores (como contraseñas que no coinciden), vuelve a mostrar el formulario
                return View(temp);
            }

            var agregar = client.PutAsJsonAsync<User>("/Users/Save",temp);
            await agregar;
            var result = agregar.Result;
            if (result.IsSuccessStatusCode)
            {
                return RedirectToAction("Login");
            }
            else {
                return View(temp);
            }
        }

       


    }//cierre de controller
}//cierre namespace
