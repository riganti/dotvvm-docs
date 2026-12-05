using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.Toolbar.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public string Title { get; set; } = "Field notes";
        public string ApprovedTitle { get; set; } = "None";
        public string[] Sections { get; set; } = new[] { "News", "Opinion" };
        public string Section { get; set; } = "News";
        public bool Priority { get; set; }
    }
}
