## Sample 1: Labeling and validating an input

Place the input directly inside `FormItem` and set `LabelText` and `HintText`. `FormItem` uses the input's validation binding to display errors.

Click **Save** with an empty field to see the required-field message, then enter a name and try again. `ValidatorPosition="After"` places the message after the input. Use `ValidationIcon` to replace the default icon, or `ShowValidationIcon="false"` to show only the message.
