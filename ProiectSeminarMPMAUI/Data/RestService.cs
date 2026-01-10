using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProiectSeminarMPMAUI.Models;

namespace ProiectSeminarMPMAUI.Data
{
    public class RestService : IRestService
    {
        HttpClient client;

        string RestUrl = "https://localhost:7138/api/appointments/{0}";

        public List<Appointment> Items { get; private set; }

        public RestService()
        {
            var httpClientHandler = new HttpClientHandler();

            httpClientHandler.ServerCertificateCustomValidationCallback =
            (message, cert, chain, errors) => { return true; };

            client = new HttpClient(httpClientHandler);
        }

        public async Task<List<Appointment>> RefreshDataAsync()
        {
            Items = new List<Appointment>();

            Uri uri = new Uri(string.Format(RestUrl, string.Empty));
            try
            {
                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Items = JsonConvert.DeserializeObject<List<Appointment>>(content);
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }

            return Items;
        }

        public async Task SaveAppointmentAsync(Appointment item, bool isNewItem = true)
        {
            // URL fara ID pentru POST
            Uri uri = new Uri(string.Format(RestUrl, string.Empty));

            try
            {
                string json = JsonConvert.SerializeObject(item);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = null;
                if (isNewItem)
                {
                    // POST: api/appointments
                    response = await client.PostAsync(uri, content);
                }
                else
                {
                    // PUT: api/appointments/{id}
                    Uri uriPut = new Uri(string.Format(RestUrl, item.ID));
                    response = await client.PutAsync(uriPut, content);
                }

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(@"\tAppointment successfully saved.");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            Uri uri = new Uri(string.Format(RestUrl, id));

            try
            {
                HttpResponseMessage response = await client.DeleteAsync(uri);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(@"\tAppointment successfully deleted.");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }
    }
}