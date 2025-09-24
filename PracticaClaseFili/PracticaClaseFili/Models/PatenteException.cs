using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaClaseFili.Models
{
    internal class PatenteException : ApplicationException
    {
        public PatenteException():base("Incorrect Format") { }
        public PatenteException(string msg):base(msg){ }
        public PatenteException(string msg, Exception inner):base(msg, inner) { }
        
    }
}
