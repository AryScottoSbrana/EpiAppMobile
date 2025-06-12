using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpiApp.Models
{
    public class Material
    {
        public string Nm_Imagem { get; set; }
        public int Id_Colaborador { get; set; }
        public string Nm_Colaborador { get; set; }
        public int Id_Material { get; set; }
        public string Ds_Material { get; set; }
        public string Ds_Especificacao { get; set; }
        public string Dt_Entrega { get; set; }
        public string Qt_Entrega { get; set; }

        public static implicit operator List<object>(Material v)
        {
            throw new NotImplementedException();
        }
    }
}
