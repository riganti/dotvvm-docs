using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.ReadonlySelector.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public int WarehouseId { get; set; } = 1;
        public Warehouse[] Warehouses { get; set; } = new[]
        {
            new Warehouse { Id = 1, Name = "North depot" },
            new Warehouse { Id = 2, Name = "South depot" }
        };
    }

    public class Warehouse
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
