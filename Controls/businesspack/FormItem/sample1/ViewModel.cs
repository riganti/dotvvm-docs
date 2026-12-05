using System.ComponentModel.DataAnnotations;
using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.FormItem.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        [Required(ErrorMessage = "Enter a display name.")]
        public string Name { get; set; }
        public string SavedName { get; set; }
    }
}
