using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Code_Generator.Helper;

namespace Code_Generator.LayersGenerate
{
    public class LayerOptions
    {
        public string Namespace { get; set; }
        public clsTable Table { get; set; }
        public bool IsAsync { get; set; }
        public bool IsSecured { get; set; }

        public string DB_Name { get; set; }
    }
}
