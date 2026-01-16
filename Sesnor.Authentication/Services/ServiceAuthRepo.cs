using Sensor.DTO.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Sesnor.Authentication.Services
{
    public class ServiceAuthRepo : IServiceAuth
    {
        public async Task<string> GenerateToken(string clientId, string clientSecret)
        {
            var http = new HttpClient();

            var response = await http.PostAsJsonAsync(
                "https://localhost:5001/internal/token",
                new
                {
                    clientId = "api-gateway",
                    clientSecret = "secret"
                });

            var token = (await response.Content.ReadFromJsonAsync<TokenResponse>())!.AccessToken;

            return token;

        }
    }
}
