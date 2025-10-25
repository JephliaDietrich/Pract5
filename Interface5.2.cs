using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5._1
{
    internal interface Interface1
    {
        
        string Name { get; set; }
        string About { get; set; }

    }

    internal interface Isecond : Interface1
    {
        double Get_Price();

    }

    internal interface Ithird : Isecond
    {
        int Count();
    }
}
