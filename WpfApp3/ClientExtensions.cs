using System;
using System.Diagnostics;
using System.Linq;
using System.Xml.Linq;
using WpfApp3;

namespace WpfApp3
{
    public partial class basepart_
    {
        public string DisplayName => "{name} ({manufacturer_?.name})";

        public string PriceFormatted => "{price:C0}";
    }

    public partial class assembly_
    {
        public decimal TotalPrice
        {
            get
            {
                return partassembly_?.Sum(p => p.basepart_?.price ?? 0) ?? 0;
            }
        }
    }
}
