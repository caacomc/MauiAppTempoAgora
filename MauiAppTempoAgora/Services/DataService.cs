using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;

            string chave = "e3a76a494484d95349b33236dde282b3";

            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();

                    var rascunho = JObject.Parse(json);

                    DateTime sunrise = DateTimeOffset
                   .FromUnixTimeSeconds((long)rascunho["sys"]["sunrise"])
                   .ToLocalTime()
                   .DateTime;

                    DateTime sunset = DateTimeOffset
                        .FromUnixTimeSeconds((long)rascunho["sys"]["sunset"])
                        .ToLocalTime()
                        .DateTime;

                    t = new()
                    {
                        lat = (double?)rascunho["coord"]?["lat"]?.Value<double>(),
                        lon = (double?)rascunho["coord"]?["lon"]?.Value<double>(),
                        description = (string?)rascunho["weather"]?[0]?["description"]?.Value<string>(),
                        main = (string?)rascunho["weather"]?[0]?["main"]?.Value<string>(),
                        temp_min = (double?)rascunho["main"]?["temp_min"]?.Value<double>(),
                        temp_max = (double?)rascunho["main"]?["temp_max"]?.Value<double>(),
                        speed = (double?)rascunho["wind"]?["speed"]?.Value<double>(),
                        visibility = (int?)rascunho["visibility"]
                    }; // Fecha obj do temp.
                } // Fecha If se o status do servidor for sucesso
            } // Fecha laço using


            return t;
        }
    }
}
