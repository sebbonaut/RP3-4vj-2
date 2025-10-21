using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sucelja
{
    internal interface IOsnovniInfo
    {
        void KratkiInfo();
    }
    internal interface IInfo : IOsnovniInfo
    {
        string Id { get; }
        void Info();
    }
}
