using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdmissionSystem.WinForms
{
    public static class Session
    {
        public static long UserId { get; set; }
        public static string Role { get; set; } = "";
    }
}
