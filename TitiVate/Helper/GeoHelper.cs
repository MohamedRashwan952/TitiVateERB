using System.Data;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;

namespace TitiVat
{

    public static class GeoHelper
    {
        public static async Task<string> GetLocationFromIP(string ip)
        {
            try
            {
                if (string.IsNullOrEmpty(ip) || ip == "::1")
                    return "Localhost";

                using (var http = new HttpClient())
                {
                    var url = $"http://ip-api.com/json/{ip}";
                    var response = await http.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(json) ?? "NULL";
                        return $"{data.city}, {data.country}";
                    }
                }
            }
            catch
            {
                // تقدر تسجل الخطأ هنا لو عايز
            }

            return "Unknown";
        }
       
    }
}