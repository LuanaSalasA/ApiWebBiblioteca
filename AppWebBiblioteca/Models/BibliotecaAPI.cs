namespace AppWebBiblioteca.Models
{
    public class BibliotecaAPI
    {

        public HttpClient Iniciar() { 
            //Variable para manejar la referencia de conexion con la API
            var client = new HttpClient();
            //direcion base URL de la API
            client.BaseAddress = new Uri("http://www.WebAPIBibliotecaMelUCR.somee.com");
            return client;
        }


    }
}
