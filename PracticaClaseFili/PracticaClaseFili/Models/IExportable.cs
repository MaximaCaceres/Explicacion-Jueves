using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaClaseFili.Models
{
    internal interface IExportable
    {
        string Escribir();
        void Importar(string cadena);
    }
}
