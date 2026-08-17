# User Stories

Priority: P1 = MVP must-have, P2 = should-have, P3 = later.

| ID | Epic | Story | Acceptance Criteria | Priority |
|----|------|-------|---------------------|----------|
| US-001 | Catalogue | As a guest I want to browse products by category so that I can find items | GIVEN a category with products WHEN I open the category page THEN products are listed with name, image, price and paging of 12 per page | P1 |
| US-002 | Catalogue | As a guest I want to search products by keyword so that I find items quickly | GIVEN products exist WHEN I search a keyword THEN only products whose name or description matches are shown; empty result shows a "no products found" message | P1 |
| US-003 | Catalogue | As a guest I want a product detail page so that I can decide to buy | GIVEN a product WHEN I open its page THEN name, description, price, images and stock status are shown; out-of-stock disables the add-to-cart button | P1 |
| US-004 | Cart | As a guest I want to add a product to my cart via AJAX so that I stay on the page | GIVEN an in-stock product WHEN I click add-to-cart THEN the cart badge updates without reload and the item quantity increments | P1 |
| US-005 | Cart | As a shopper I want to update quantities and remove items so that I control my order | GIVEN items in the cart WHEN I change quantity to n>0 THEN totals recalculate; WHEN quantity is 0 or remove is clicked THEN the line is deleted | P1 |
| US-006 | Account | As a visitor I want to register and sign in so that I can place orders | GIVEN valid details WHEN I register THEN an account is created and I am signed in; invalid input shows server-side validation errors | P1 |
| US-007 | Checkout | As a customer I want to check out so that I can buy my cart | GIVEN a non-empty cart WHEN I submit checkout with a valid address THEN an order is created, stock is decremented, the cart is emptied and a confirmation page shows the order number | P1 |
| US-008 | Orders | As a customer I want to see my order history so that I can track purchases | GIVEN past orders WHEN I open my orders page THEN only my orders are listed with date, total and status | P1 |
| US-009 | Admin | As a store admin I want to manage products so that the catalogue stays current | GIVEN admin role WHEN I create/edit/delete a product THEN changes appear in the catalogue; non-admins receive 403 | P1 |
| US-010 | Admin | As a store admin I want to update order status so that customers see fulfilment progress | GIVEN an order WHEN I change status to Paid/Shipped/Cancelled THEN the customer sees the new status | P2 |
