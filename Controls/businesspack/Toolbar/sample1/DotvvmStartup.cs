using DotVVM.Framework.Configuration;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.Toolbar.sample1
{
    public class Startup : IDotvvmStartup
    {
        public void Configure(DotvvmConfiguration config, string applicationPath)
        {
            config.Markup.AddCodeControls("review", typeof(ToolbarGroup));
        }
    }
}
