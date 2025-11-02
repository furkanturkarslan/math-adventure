using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MatematikMacerasi
{
    public class SkorEntry
    {
        public string OyuncuAdi { get; set; }
        public int Puan { get; set; }

        public override string ToString()
        {
            return $"{OyuncuAdi} - {Puan} Puan";
        }
    }
}