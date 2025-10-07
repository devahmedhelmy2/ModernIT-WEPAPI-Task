using ModernIT_WEPAPI_Task.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Infrastructure.Services
{
    public class CountryValidationService : ICountryValidationService
    {
        private readonly HttpClient _httpClient;

        public CountryValidationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://restcountries.com/v3.1/");
        }

        public async Task<bool> IsValidCountryAsync(string countryName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(countryName))
                    return false;

                var response = await _httpClient.GetAsync($"name/{countryName}?fullText=true");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var document = JsonDocument.Parse(content);

                    return document.RootElement.GetArrayLength() > 0;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
