using OpenMeteoWPF.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Services
{
    public static class HetnaposService
    {
        public static HttpClient client = new HttpClient();
        public static async Task<Hetnapos> GetHetnapos(String url) 
        {
            try
            {
                client.DefaultRequestHeaders.CacheControl =
                    new CacheControlHeaderValue
                    {
                        NoCache = true,
                        NoStore = true
                    };

                var response = await client.GetAsync(url);

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<Hetnapos>();
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
