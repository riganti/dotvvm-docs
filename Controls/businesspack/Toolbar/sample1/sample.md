## Sample 1: Review a draft

`ButtonItem` approves the current title, `ToggleButtonItem` flags the draft, and `DropDownListItem` selects its section. The right-aligned `DropDownButtonItem` opens a `PopupTemplate` for renaming the draft. Other toolbar inputs include `ComboBoxItem` and `ColorPickerItem`.

In Business Pack 5.0.1 the built-in `tb:ItemGroup.Items` is a `List<IToolbarItem>`, which DotVVM 5 cannot populate from markup. In C# you can assign this list directly. Here, `ToolbarGroup` derives from `ItemGroupBase` and accepts a list of `DotvvmControl` so you can write the items and their bindings in DotHTML. Register the group once at startup.
