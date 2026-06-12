using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using AppWebBiblioteca.Models;
using System.Threading.Tasks;
using System.Net.Http.Headers;

namespace AppWebBiblioteca.Controllers
{
    public class EditorialesController : Controller
    {
        //variable para manejar la referencia de la API
        private BibliotecaAPI api;
        //manejar el controlador cliente
        private HttpClient client;
        //constructor por omision
        public EditorialesController()
        {
            //se crea la instancia con la referencia de la API
            api = new BibliotecaAPI();

            //se inicia la conexion con la API
            client = api.Iniciar();

        }
        public async Task<IActionResult> Index()
        {
            //verifica que si este autenticado
            if (!User.Identity.IsAuthenticated) {
                return RedirectToAction("Login", "Users");
            }


            //Lista  para almacenar la informacion de editorial
            List<Editorial> lista = new List<Editorial>();

            //se utiliza el metodo de la API
            HttpResponseMessage response = await client.GetAsync("/Ediatoriales/List");

            //validar si la transaccion fue correcta
            if (response.IsSuccessStatusCode) {
                // se lee la informacion en formato JSON
                var resultado = response.Content.ReadAsStringAsync().Result;

                //se toma los datos JSON y se convierte en Objets
                lista = JsonConvert.DeserializeObject<List<Editorial>>(resultado);
            }
            //ojo muy importante enviar a la view la lista de objets
            return View(lista);
        }

        //proceso de guarda, metodo para mostrar el formulario
        [HttpGet]
        public IActionResult Save() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Editorial temp) {

            //se asigna el token de autorizacion
            client.DefaultRequestHeaders.Authorization = AutorizacionToken();

            //Ya el object client tiene asignado su token de autorizacion
            //se usa el metodo publico por la API se envia al objeto
            var agregar = client.PutAsJsonAsync<Editorial>("/Ediatoriales/Save", temp);
            //se espera la respoesta con la transaccion de la API
            await agregar;
            //se lee la respuesta
            var result = agregar.Result;
            //valida la respuesta
            if (result.IsSuccessStatusCode)
            {
                //si todo fue correcto ubicamos el usuario dentro del listado 
                return RedirectToAction("Index");
            }
            else {
                //se envia el formulario de los datos para que lo revise
                return View(temp);
            }
        }

        private AuthenticationHeaderValue AutorizacionToken()
        {

            //se extre el valor del token
            var token = HttpContext.Session.GetString("token");
            //objeto que almacena los datos de autenticacion del token
            AuthenticationHeaderValue autorizacion = null;

            //se valida el token
            if (token != null){
                if (token.Length >= 0) { 
                    autorizacion = new AuthenticationHeaderValue("Bearer",token);
                }
            }
            return autorizacion;

        }

        //Metodos encargados de realizar el proceso de eliminar

        [HttpGet]
        public async Task<IActionResult> Delete(string ID) {
            //variable temporal para almacenar los datos
            Editorial editorial = null;

            //se consume el metodo del API
            HttpResponseMessage search = await client.GetAsync($"/Ediatoriales/SearchID?pCodigo={ID}");

            //valida que la respuesta es correcta
            if (search.IsSuccessStatusCode) { 

                //se raliza lectura de datos
                var resultado = search.Content.ReadAsStringAsync().Result;

                //convierte los datos en fomrato JSON
                editorial=JsonConvert.DeserializeObject<Editorial>(resultado);
            }

            //se envia al front-end los datos para visualizarlos
            return View(editorial);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteEditorial(string ID) {

            //se asigna el token
            client.DefaultRequestHeaders.Authorization = AutorizacionToken();

            //se consume la API
            HttpResponseMessage response = await client.DeleteAsync($"/Ediatoriales/Delete?codigo={ID}");

            //valida si la transaccion se ejecuto de forma correcta
            if (response.IsSuccessStatusCode)
            {
                //se muestta el listado de libros
                return RedirectToAction("Index");
            }
            else
            {
                //error, no se logro atender la peticion
                return NotFound();
            }
        }
        //metodos encargados de realizar el proceso de modificar 
        [HttpGet]
        public async Task<IActionResult> Edit(string ID) { 
            //variable par almacenar los datos
            Editorial temp= null;
            //se busca los datos de la editorial
            HttpResponseMessage response = await client.GetAsync($"/Ediatoriales/SearchID?pCodigo={ID}");
            //se validan el resultado para la API
            if (response.IsSuccessStatusCode) { 
                //se leen los datos en formato JSON
                var resultado = response.Content.ReadAsStringAsync().Result;
                //se convierte los datos en un object
                temp = JsonConvert.DeserializeObject<Editorial>(resultado);

            }
            //se envian los datos al front-end
            return View(temp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Editorial temp) { 
            //se obtiene el token
            client.DefaultRequestHeaders.Authorization=AutorizacionToken();

            var update = client.PostAsJsonAsync<Editorial>($"/Ediatoriales/Update", temp);
            await update;

            var result = update.Result;

            if (result.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else {
                return View(temp) ;
            }

        }

        //metodo encargado de mostrar los datos
        [HttpGet]
        public async Task<IActionResult> Details(string ID) { 
            Editorial temp =null;
            HttpResponseMessage search = await client.GetAsync($"/Ediatoriales/SearchID?pCodigo={ID}");

            if (search.IsSuccessStatusCode) {
                var result = search.Content.ReadAsStringAsync().Result;
                temp = JsonConvert.DeserializeObject<Editorial>(result);
            }
            return View(temp);
        }


    }
}
