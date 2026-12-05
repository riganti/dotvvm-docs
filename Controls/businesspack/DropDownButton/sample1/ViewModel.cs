using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.DropDownButton.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public bool Expanded { get; set; }
        public bool Bold { get; set; }
        public bool ColorsEnabled { get; set; } = true;
        public bool Highlight { get; set; }
    }
}
