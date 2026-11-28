using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmPOS
{

    public static class Session
    {
        public static int StaffID { get; set; }
        public static string StaffName { get; set; }
        public static int CustomerID { get; set; } // will be set from Info Management form

        public static string Role = "";
    }


}
