using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpiApp.Services
{
    public class GlobalSettings
    {

        //public const string DefaultEndpoint = "https://www.synthesis.com.br/EpiApi/";
        public const string DefaultEndpoint = "https://localhost:7059/";
        public string UserEndpoint { get; set; }

        public static GlobalSettings Instance { get; } = new GlobalSettings();

        public GlobalSettings()
        {
            UserEndpoint = $"{DefaultEndpoint}user/";

        }

    }

}
