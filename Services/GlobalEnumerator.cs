using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpiApp.Services
{

    public class GlobalEnumerator
    {

        private static GlobalEnumerator _instance;
        private List<string> _items;

        /// <summary>
        /// Carrega os Parâmetros Enumerator
        /// [0] = Identificação da Versão
        /// [1] = Data da Versão
        /// </summary>
        private GlobalEnumerator()
        {
            _items = new List<string> { "Versão Antena 1", "26/04/1958" };
        }

        public static GlobalEnumerator Instance => _instance ??= new GlobalEnumerator();

        public IEnumerator<string> GetEnumerator() => _items.GetEnumerator();
    }

    public static class GlobalVariables
    {

        /// <summary>
        /// Identifica a Tela Atual que carregou o Menu Inferior
        /// 1 = Tela de Lista dos Materiais (ListMasteriais)
        /// 2 = Tela de Lista das Entregas para Colaboradores (ListEntregas)
        /// </summary>
        public static int currentScreen = 0;

    }

}
