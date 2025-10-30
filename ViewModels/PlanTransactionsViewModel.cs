using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc; // <-- This is the required line to fix the error

namespace AnshVivah.ViewModels // Ensure this namespace matches your project
{
    public class PlanTransactionsViewModel
    {
        public string Title { get; set; }
        public List<string> Headers { get; set; }
        public DataTable Data { get; set; }
        public List<SelectListItem> AllPlans { get; set; }
    }
}

