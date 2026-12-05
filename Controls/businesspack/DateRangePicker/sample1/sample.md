## Sample 1: Selecting a travel period

Bind `SelectedStartDate` and `SelectedEndDate` to separate nullable `DateTime` properties. `StartDatePlaceholder` and `EndDatePlaceholder` identify the inputs before the user selects dates. Both the editor and the inline calendars below update the same period.

`MinDate` and `MaxDate` define the booking window. The inline view starts each week on Monday and shows week numbers; the `Changed` command counts edits in either view.
