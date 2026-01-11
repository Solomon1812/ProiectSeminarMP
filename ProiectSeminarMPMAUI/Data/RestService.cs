using Newtonsoft.Json;
using ProiectSeminarMPMAUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProiectSeminarMPMAUI.Data
{
    public class RestService : IRestService
    {
        HttpClient client;
        JsonSerializerOptions _serializerOptions;

        string RestUrl = "https://localhost:7138/api/";

        public List<Appointment> Items { get; private set; }

        public RestService()
        {
            var httpClientHandler = new HttpClientHandler();

            httpClientHandler.ServerCertificateCustomValidationCallback =
            (message, cert, chain, errors) => { return true; };

            client = new HttpClient(httpClientHandler);

            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        // CITIRE PROGRAMARI  ;GET
        public async Task<List<Appointment>> RefreshDataAsync()
        {
            List<Appointment> items = new List<Appointment>();

            string currentUrl = RestUrl + "mobile";
            string adminEmail = "Admin1@gmail.com";

            if (!string.IsNullOrEmpty(App.CurrUserEmail) && App.CurrUserEmail != adminEmail)
            {
                currentUrl += "?email=" + App.CurrUserEmail;
            }

            try
            {
                HttpResponseMessage response = await client.GetAsync(currentUrl);

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    //debug: arata ce JSON a venit de la server
                    string preview = content.Length > 200 ? content.Substring(0, 200) : content;

                    try
                    {
                        items = System.Text.Json.JsonSerializer.Deserialize<List<Appointment>>(content, _serializerOptions);

                        // Daca deserializarea merge, dar lista e goala, inseamna ca DB e goala
                        if (items.Count == 0)
                        {
                            App.Current.MainPage.DisplayAlert("Server Raspunde", "JSON primit: " + preview, "OK");
                        }
                    }
                    catch (Exception jsonEx)
                    {
                        // AICI E PROBLEMA TA! 
                        await App.Current.MainPage.DisplayAlert("Eroare JSON",
                            $"Nu pot traduce datele!\nServerul a trimis: {preview}\nEroarea: {jsonEx.Message}", "OK");
                    }
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Eroare Server",
                        $"Status: {response.StatusCode}\nUrl incercat: {currentUrl}", "OK");
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Eroare Fatala", ex.Message, "OK");
            }

            return items;
        }


        //POST PUT  SAVE
        public async Task SaveAppointmentAsync(Appointment item, bool isNewItem = true)
        {
            try
            {
                // Transform ob in JSON
                string json = System.Text.Json.JsonSerializer.Serialize<Appointment>(item, _serializerOptions);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = null;

                if (isNewItem)
                {
                    // POST: Adaugare noua
                    response = await client.PostAsync(RestUrl + "mobile", content);
                }
                else
                {
                    // PUT: Modificare existenta
                    response = await client.PutAsync(RestUrl + "mobile/" + item.ID, content);
                }

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(@"\tAppointment successfully saved.");
                }
                else
                {
                    Console.WriteLine(@"\tERROR saving data: " + response.StatusCode);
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





        // GET CLIENT BY EMAIL AFTER LOGIN
        public async Task<Client> GetClientByEmailAsync(string email)
        {
            try
            {
                // URL  https://localhost:7138/api/Clients/lookup?email=Client1@gmail.com

                // https://localhost:7138/api/
                string lookupUrl = RestUrl + "Clients/lookup?email=" + email;

                HttpResponseMessage response = await client.GetAsync(lookupUrl);

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return System.Text.Json.JsonSerializer.Deserialize<Client>(content, _serializerOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare la preluarea clientului: " + ex.Message);
            }

            return null; 
        }
    }
}