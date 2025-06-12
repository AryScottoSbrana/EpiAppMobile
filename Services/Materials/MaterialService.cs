using EpiApp.Services.RequestProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EpiApp.Models;
using System.Text.Json;

namespace EpiApp.Services.Materials
{
    public class MaterialService(IRequestProvider requestProvider) : IMaterialServices
    {


        private readonly IRequestProvider _requestProvider = requestProvider;
        public async Task<List<Material>> GetShipmentDate(string dataEntrega)
        {
            var uri = GlobalSettings.Instance.UserEndpoint + "EntregasMateriais";
            var json = await _requestProvider.PostAsync(uri, dataEntrega);
            return JsonSerializer.Deserialize<List<Material>>(json);
        }

    }

}
