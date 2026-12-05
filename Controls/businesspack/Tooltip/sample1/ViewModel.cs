using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.Tooltip.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public string ReferenceHint => "Include this reference when contacting support.";
        public bool HintVisible { get; set; }
    }
}
