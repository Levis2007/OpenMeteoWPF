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
                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                {
                    request.Headers.CacheControl =
                        new System.Net.Http.Headers.CacheControlHeaderValue
                        {
                            NoCache = true,
                            NoStore = true
                        };

                    var response = await client.SendAsync(request);

                    response.EnsureSuccessStatusCode();

                    return await response.Content.ReadFromJsonAsync<Hetnapos>();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
