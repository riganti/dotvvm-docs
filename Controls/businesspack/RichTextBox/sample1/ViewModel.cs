using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.RichTextBox.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public string Announcement { get; set; } = "<p>The library opens at <strong>nine</strong>.</p>";
        public bool Editing { get; set; } = true;
        public int Changes { get; set; }
    }
}
