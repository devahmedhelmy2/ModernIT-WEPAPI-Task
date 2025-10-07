using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.Interface
{
    public interface ICountryValidationService
    {
        Task<bool> IsValidCountryAsync(string countryName);
    }
}
