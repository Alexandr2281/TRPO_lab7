using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRPO_lab7
{
    internal class TransmittedValues
    {
        public static int methodology;

        public void insertvalues(int methodologyINPUT) { methodology = methodologyINPUT; }
        public void updatevalues(ref int methodologyINPUT) { methodologyINPUT = methodology; }

    }
}
