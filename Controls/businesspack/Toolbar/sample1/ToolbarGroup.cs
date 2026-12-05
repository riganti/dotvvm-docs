using System.Collections.Generic;
using DotVVM.BusinessPack.Controls.ToolbarItems;
using DotVVM.Framework.Binding;
using DotVVM.Framework.Controls;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.Toolbar.sample1
{
    [ControlMarkupOptions(AllowContent = false, DefaultContentProperty = nameof(Items))]
    public class ToolbarGroup : ItemGroupBase
    {
        public ToolbarGroup(BindingCompilationService bindingService) : base(bindingService) { }

        [MarkupOptions(AllowBinding = false, MappingMode = MappingMode.InnerElement, Required = true)]
        public List<DotvvmControl> Items
        {
            get => (List<DotvvmControl>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public static readonly DotvvmProperty ItemsProperty =
            DotvvmProperty.Register<List<DotvvmControl>, ToolbarGroup>(g => g.Items);

        protected override IEnumerable<DotvvmControl> GetToolbarControls() => Items;
    }
}
