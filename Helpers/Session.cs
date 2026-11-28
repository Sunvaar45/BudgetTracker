using BudgetTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetTracker.Helpers
{
    public static class Session
    {
        public static User? CurrentUser { get; set; }
    }
}
