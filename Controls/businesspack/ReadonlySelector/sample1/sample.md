## Sample 1: Displaying a name for a stored ID

`SelectedValue` contains a warehouse ID. `ItemValueBinding` identifies which property to match against that ID, while `ItemTextBinding` selects the name to show. Use the drop-down to change the ID and see the read-only label update.

With script chunks enabled (the default), the `GridView` script registers the selector's client binding. The sample requests that resource explicitly because it does not contain a grid. Omit `dot:RequiredResource` when using the full Business Pack bundle.
