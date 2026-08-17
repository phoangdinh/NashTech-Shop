---
description: "Razor view and jQuery front-end conventions for the NashTech Shop"
applyTo: "**/*.cshtml,**/wwwroot/js/**/*.js"
---
# Razor + jQuery Conventions

- Views are presentation only: no LINQ over entities, no service calls, no business rules.
- Always use strongly typed views with `@model` and a dedicated view model.
- Never write inline `<script>` blocks with logic; put scripts in `wwwroot/js/<feature>.js`
  and register them in the `Scripts` section.
- Select elements with `data-*` hooks: `$('[data-cart-add]')`, not class or tag selectors.
- Bind events with delegation for dynamic content: `$(document).on('click', '[data-cart-add]', handler)`.
- AJAX: POST JSON to controller actions, always send the antiforgery token:
  ```js
  $.ajax({ url, method: 'POST', data, headers: { 'RequestVerificationToken': token } });
  ```
- XSS: render user data with `.text()`, never `.html()`. In Razor use `@value` (auto-encoded);
  `Html.Raw` is forbidden for user-supplied content.
- Keep client validation with `jquery-validation-unobtrusive`, but treat server validation as the
  source of truth.
- Disable submit buttons while a request is in flight to prevent duplicate orders.
- Accessibility: labels tied to inputs, keyboard-reachable controls, `aria-live` for cart updates.
