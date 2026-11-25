The Tailwind form controls include `Form`, `FormRow`, `FormField`, and the specialized `TextBoxFormField`, `ComboBoxFormField`, `MultiSelectFormField`, `CheckBoxFormField`, and `DateTimePickerFormField`. Use them to build labeled forms with consistent spacing and validation messages.

All form fields share the same set of properties: `LabelText` or `LabelTemplate`, `HelpText` or `HelpTemplate`, `Size` (the width of the field in a `FormRow`), `InputSize` (the size of the input), `Enabled`, and `ValidatorProperty`. HTML attributes with the `Control-` prefix (for example `Control-class` or `Control-data-id`) are applied to the input element instead of the outer field element.

By default, the `Form` control renders the HTML `form` element. Set `IsSubmitButton="true"` on the main button, and its `Click` command will be invoked also when the user presses Enter in any of the fields. The browser never submits the form natively, so the page is not reloaded - if you need a native submission (for example, to another application), set the `action` attribute on the control.

HTML does not allow nested `form` elements. If the form contains a [GridView](~/controls/tailwind/GridView) with filtering or another `Form`, or if it is placed inside another `form` element, set `WrapperTagName` to a different element, for example `div`. Pressing Enter does not submit such a form. You can also set `RenderWrapperTag` to `false` to render only the header, body, and footer without any wrapper element - HTML attributes and the `Visible` property cannot be set on the control in this case.

> **Changed in DotVVM 5.1:**
> * The `Form` control renders the `form` element instead of `div`. Use the new `WrapperTagName` and `RenderWrapperTag` properties to change it.
> * The `MultiSelectFormField` control was added.
> * All form fields now support `HelpText` and `HelpTemplate`, and the `TextBoxFormField` supports `Placeholder`.
> * The prefix of HTML attributes applied to the input element was unified to `Control-` (previously `TextBox-`, `ComboBox-`, or `CheckBox-`).
> * The `Wrap` property of `FormRow` was renamed to `IsWrappingEnabled`.
> * The validation message is displayed for the bound value automatically, even when `ValidatorProperty` is not set.
