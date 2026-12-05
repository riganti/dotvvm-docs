## Sample 1: Choose visible columns

Bind the grid and the editor to the **same** `UserSettings` property. This sample starts with the bin hidden. Check **Storage bin** to reveal it, or drag the grid headers to reorder columns (`AllowReorderColumns` is a grid option).

Use stable, unique `ColumnName` values so saved settings still identify columns after their headers or positions change. You can also leave the bound property `null` initially: the grid then populates settings from its columns. To remember preferences across visits, save and restore the `GridViewUserSettings` object in your application.
