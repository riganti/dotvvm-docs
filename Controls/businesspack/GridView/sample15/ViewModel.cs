using DotVVM.BusinessPack.Controls;
using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.GridView.sample15
{
    public class ViewModel : DotvvmViewModelBase
    {
        public string[] Products { get; set; } = { "Pencil", "Notebook", "Ruler" };
        public string[] Methods { get; set; } = { "Pickup", "Courier" };
        public BusinessPackDataSet<OrderLine> Lines { get; set; } = new BusinessPackDataSet<OrderLine>
        {
            RowEditOptions = { PrimaryKeyPropertyName = nameof(OrderLine.Id) },
            Items = { new OrderLine { Id = 1, Product = "Pencil", Shipping = "Pickup", Bin = "0123", Quantity = 2 } }
        };
    }

    public class OrderLine
    {
        public int Id { get; set; }
        public string Product { get; set; }
        public string Shipping { get; set; }
        public string Bin { get; set; }
        public double? Quantity { get; set; }
    }
}
