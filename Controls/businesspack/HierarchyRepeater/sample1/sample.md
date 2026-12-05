## Sample 1: Rendering nested folders

Bind `DataSource` to the root folders and `ItemChildrenBinding` to the children of each folder. `ItemTemplate` has the current folder as its data context at every depth. `LevelTagName` and `ItemTagName` turn the hierarchy into nested HTML lists.

Clear the list to see `EmptyDataTemplate`, then restore it to see the folders again.
