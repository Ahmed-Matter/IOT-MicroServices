using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sesnor.Authentication.Services
{
    public interface IServiceAuth
    {
        Task<string> GenerateToken(string clientId, string clientSecret);
    }
}
