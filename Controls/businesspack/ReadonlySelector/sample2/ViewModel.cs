using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.ReadonlySelector.sample2
{
    public class ViewModel : DotvvmViewModelBase
    {
        public Location[] Locations { get; set; } = new[]
        {
            new Location { Code = "N", Name = "North depot" },
            new Location { Code = "S", Name = "South depot" }
        };

        public Location SelectedLocation { get; set; }

        public ViewModel()
        {
            SelectedLocation = Locations[0];
        }
    }

    public class Location
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
