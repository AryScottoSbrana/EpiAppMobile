using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpiApp.Services.RequestProvider
{
    public interface IRequestProvider
    {
        Task<TSend> PostAsync<TSend>(string uri, TSend data, string token = "");
    }

}
