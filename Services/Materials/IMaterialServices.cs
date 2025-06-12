using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EpiApp.Models;

namespace EpiApp.Services.Materials
{
    public interface IMaterialServices
    {
        Task<List<Material>> GetShipmentDate(string dataEntrega);
    }

}
