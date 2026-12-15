using OpenMeteoWPF.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
                Hetnapos data = await client.GetFromJsonAsync<Hetnapos>(url);
                return data;
            }
            catch (OperationCanceledException ex)
            {
                return null;
            }

        }
    }
}
