using System.Linq;
using DotVVM.BusinessPack.Controls;
using DotVVM.Framework.Controls;
using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.GridViewUserSettingsEditor.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public BusinessPackDataSet<StockItem> Stock { get; set; } = new BusinessPackDataSet<StockItem>();
        public GridViewUserSettings Settings { get; set; } = new GridViewUserSettings {
            ColumnsSettings = {
                new GridViewColumnSettings { ColumnName = "Item", DisplayText = "Item", DisplayOrder = 0 },
                new GridViewColumnSettings { ColumnName = "Bin", DisplayText = "Storage bin", DisplayOrder = 1, Visible = false }
            }
        };

        public ViewModel()
        {
            Stock.LoadFromQueryable(new[] {
                new StockItem { Item = "Notebook", Bin = "A1" },
                new StockItem { Item = "Pencil", Bin = "B2" }
            }.AsQueryable());
        }
    }

    public class StockItem
    {
        public string Item { get; set; }
        public string Bin { get; set; }
    }
}
