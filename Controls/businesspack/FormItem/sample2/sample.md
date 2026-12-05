## Sample 2: Adding context around a field

Use `LabelTemplate` and `HintTemplate` instead of plain text when the label or hint needs markup. `BeforeControlTemplate` and `AfterControlTemplate` show which parts of the address are fixed; only the subdomain is editable.

`Control` names the field explicitly. `AutoGenerateValidator="false"` omits the generated validator, not the validation rules on the viewmodel.
