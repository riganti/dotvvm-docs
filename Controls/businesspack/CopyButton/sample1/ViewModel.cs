using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.CopyButton.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public string Reference { get; set; } = "INV-1042";
        public int Copies { get; set; }
    }
}
