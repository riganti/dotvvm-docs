using System;
using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.DateRangePicker.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public DateTime Today => DateTime.Today;
        public DateTime LastBookingDate => Today.AddMonths(6);
        public int Changes { get; set; }
        public DateTime? Departure { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
