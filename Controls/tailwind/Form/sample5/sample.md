## Sample 5: GridView in the Form and the Wrapper Tag

By default, the `Form` renders the `form` element. The `GridView` with filtering contains its own `form` elements which cannot be nested, so the first form sets `WrapperTagName="div"`.

Set `RenderWrapperTag="false"` if you want to render the header, body, and footer into your own element. The second form uses a custom `section` element with the `form` CSS class.

> The `WrapperTagName` and `RenderWrapperTag` properties are new in DotVVM 5.1.
