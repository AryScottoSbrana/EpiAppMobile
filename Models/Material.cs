using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpiApp.Models
{
    public class Material
    {
        public string NmImagem { get; set; }
        public string NmEpi { get; set; }
        public string NmCategoria { get; set; }
        public string NrCa { get; set; }

        public ObservableCollection<Material> Materiais { get; set; }


    }
}
