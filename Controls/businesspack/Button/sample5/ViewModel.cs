using System.Threading.Tasks;
using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.Button.sample5
{
    public class ViewModel : DotvvmViewModelBase
    {
        public int Tickets { get; set; }

        public async Task RequestTicket()
        {
            await Task.Delay(500);
            Tickets++;
        }
    }
}
