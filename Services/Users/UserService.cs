using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EpiApp.Models;
using EpiApp.Services.RequestProvider;

namespace EpiApp.Services.Users
{
    public class UserService(IRequestProvider requestProvider) : IUserServices
    {

        private readonly IRequestProvider _requestProvider = requestProvider;
        public async Task<LoginData> Autorizacao(LoginData user)
        {

            try
            {
                var uri = GlobalSettings.Instance.UserEndpoint + "authorization";
                return await _requestProvider.PostAsync(uri, user);
            }
            catch (Exception ex)
            {
                return new LoginData();
            }
        }

    }

}
