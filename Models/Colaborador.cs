using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpiApp.Models
{
    public class Colaborador
    {
     
        public int IdColaborador { get; set; }
        public string NmColaborador { get; set; }
        public string DsCargo { get; set; }
        public string NmDepartamento { get; set; }
        public string CodigoColaborador { get; set; }
        public string DtUltimaEntrega { get; set; }
        public string QtEpisObrigatorios { get; set; }
        public string DsStatus { get; set; }

    }
}
