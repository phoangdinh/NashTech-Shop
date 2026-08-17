# User Stories — Shopping Cart

## Artifact Header

| Field | Value |
|---|---|
| Project/Client | NashTech Shop |
| Module/Process/Domain | Shopping Cart |
| Artifact Purpose | Define sprint-ready user stories with full acceptance criteria for Shopping Cart MVP |
| Audience | Developers, QA, Product Owner, Scrum Master |
| Source Inputs | `docs/product-brief.md`, `docs/requirements/prd.md`, `docs/requirements/user-stories.md` |
| Version/Date | 1.1 / 2026-08-17 |
| Author/Reviewer | BA Agent |
| Status | OQs Resolved |

---

## Epic: Shopping Cart

**Business Objective:** Enable guests and customers to build and manage a cart of desired products before placing an order.

**Personas:**
- **Guest** — unauthenticated visitor; cart stored in session.
- **Customer** — authenticated user; cart may be persisted (deferred to prd.md §3.3, out of MVP scope per product-brief.md).

**Cart storage assumption (MVP):** Session-based cart for all users. Persistence across sessions is out of scope.

---

## US-CART-001 — Add Product to Cart

### Story Summary

> **As a** guest or customer,  
> **I want to** add a product to my cart from the product list or product detail page,  
> **So that** I can collect items I intend to purchase.

| Field | Value |
|---|---|
| ID | US-CART-001 |
| Epic | Shopping Cart |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §2, US-004 |

### Preconditions

- Product is in stock (`Stock > 0`).
- Cart session is initialised (created on first add if it does not exist).
- User is on the product list page or the product detail page.

### Workflow

1. User clicks "Add to Cart" on a product card (product list) or the product detail page.
2. Request is sent via AJAX (no full page reload).
3. Server validates stock availability.
4. If valid: item is added to the session cart (quantity +1 if already present).
5. Response updates the cart badge count in the nav bar.
6. A brief confirmation toast/notification is shown.

### Screen Definition

**Product List card / Product Detail page — Add-to-Cart trigger**

| Element | Description | Rules |
|---|---|---|
| "Add to Cart" button | Primary action on product card and detail page | Disabled + labelled "Out of stock" when `Stock = 0` |
| Cart badge | Item count shown in the navigation bar | Updated via AJAX response; shows **total item quantity** across all lines (e.g. 3 lines × 2 qty each = badge shows 6) |
| Toast notification | Brief success message (e.g. "Added to cart") | Auto-dismisses after ~3 s; does not block navigation |

### Acceptance Criteria

**Happy Path**

- GIVEN an in-stock product  
  WHEN the user clicks "Add to Cart"  
  THEN the item is added to the session cart without a full page reload and the cart badge increments.

- GIVEN the product is already in the cart  
  WHEN the user clicks "Add to Cart" again  
  THEN the quantity for that line item increments by 1; no duplicate line is created.

- GIVEN a product with `Stock = 5` already in the cart with quantity 5  
  WHEN the user clicks "Add to Cart" again  
  THEN the server rejects the add with a message "Maximum available quantity reached"; quantity remains at 5.

**Out-of-Stock Guard**

- GIVEN a product with `Stock = 0`  
  WHEN the page renders  
  THEN the "Add to Cart" button is disabled and labelled "Out of stock"; it cannot be clicked.

- GIVEN a product that becomes out of stock after the page loaded  
  WHEN the user submits an add-to-cart request (direct HTTP or race condition)  
  THEN the server rejects with a user-friendly error; no cart line is created.

**Security**

- GIVEN any add-to-cart POST request  
  WHEN submitted  
  THEN an antiforgery token is validated server-side; requests without a valid token are rejected (NFR-04).

- GIVEN a manipulated request with a negative quantity or non-existent product ID  
  WHEN the server processes it  
  THEN the request is rejected with a 400/404; no cart or stock mutation occurs.

### Out of Scope (this story)

- Choosing a quantity > 1 on add (fixed at +1 per click; bulk quantity is set in the cart — see US-CART-003).
- Cart persistence across browser sessions.

### NFRs

| ID | Requirement |
|---|---|
| NFR-04 | All state-changing requests protected by antiforgery tokens |
| NFR-02 | Button and toast usable on 360 px mobile viewports |

### Open Questions

| # | Question | Impact | Owner |
|---|---|---|---|
| OQ-1 | Cart badge shows total distinct lines or total item quantity? | UX | Product Owner |
| OQ-2 | Should adding the same product multiple times be capped at available stock? | Inventory | Product Owner |

---

## US-CART-002 — View Cart Contents and Total Price

### Story Summary

> **As a** guest or customer,  
> **I want to** view all items in my cart along with the total price,  
> **So that** I can review my selection before checking out.

| Field | Value |
|---|---|
| ID | US-CART-002 |
| Epic | Shopping Cart |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §2, US-004, US-005 |

### Preconditions

- Session cart exists (may be empty).
- User navigates to `/cart`.

### Workflow

1. User clicks the cart icon/badge in the navigation bar or navigates to `/cart`.
2. System loads the cart from session.
3. Page displays all line items, per-line subtotals, and the cart grand total.
4. If the cart is empty, an empty-state message and a link back to the catalogue are shown.

### Screen Definition

**Page: Cart (`/cart`)**

| Element | Description | Rules |
|---|---|---|
| Cart line item | Product thumbnail, name, unit price, quantity, line subtotal | One row per distinct product |
| Unit price | Formatted currency | `decimal(18,2)` |
| Line subtotal | `unit price × quantity` | Recalculates when quantity changes |
| Grand total | Sum of all line subtotals | `decimal(18,2)`; shown prominently |
| "Proceed to Checkout" button | Primary CTA | Disabled / hidden when cart is empty |
| Empty state | "Your cart is empty." + link to `/products` | Shown when cart has no items |
| Cart item count | Shown in page heading and/or nav badge | Reflects current session |

### Acceptance Criteria

**Happy Path**

- GIVEN a cart with items  
  WHEN the user opens `/cart`  
  THEN all line items are displayed with name, unit price, quantity, and line subtotal; the grand total equals the sum of all subtotals.

- GIVEN a cart with multiple items  
  WHEN the grand total is computed  
  THEN it matches `SUM(unit_price × quantity)` for all lines, using `decimal(18,2)` arithmetic (NFR-05).

**Empty Cart**

- GIVEN an empty session cart  
  WHEN the user opens `/cart`  
  THEN the message "Your cart is empty." is displayed, no line items render, and "Proceed to Checkout" is not shown.

**Stale Price**

- GIVEN a product's price was changed by an admin after the item was added to cart  
  WHEN the cart page loads  
  THEN the price shown reflects the **current** product price (re-fetched from DB), not the price at time of adding.

### Out of Scope (this story)

- Tax or shipping cost line (out of MVP scope).
- Discount/coupon codes (out of scope per product-brief.md).

### NFRs

| ID | Requirement |
|---|---|
| NFR-05 | Money stored and computed as `decimal(18,2)` |
| NFR-02 | Cart page usable on 360 px mobile viewports |

### Open Questions

| # | Question | Impact | Owner |
|---|---|---|---|
| OQ-3 | Should cart prices be locked at time of adding, or always reflect the current price? | Business rule | Product Owner |
| OQ-4 | Is the cart accessible via a slide-out drawer (mini-cart) or a dedicated `/cart` page only? | UX / Dev effort | Product Owner |

---

## US-CART-003 — Update Item Quantity in Cart

### Story Summary

> **As a** guest or customer,  
> **I want to** change the quantity of an item in my cart,  
> **So that** I can adjust how many of each product I intend to buy.

| Field | Value |
|---|---|
| ID | US-CART-003 |
| Epic | Shopping Cart |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §2, US-005 |

### Preconditions

- Cart has at least one line item.
- User is on the `/cart` page.

### Workflow

1. User changes the quantity input for a line item (spinner / number field).
2. Change is submitted (on-blur, Enter, or an "Update" button).
3. System validates: quantity > 0 and ≤ available stock.
4. Session cart is updated; line subtotal and grand total recalculate.
5. Page reflects the new values via **AJAX** (no full page reload); subtotal and grand total update in place.

### Screen Definition

**Cart Line — Quantity Control**

| Element | Description | Rules |
|---|---|---|
| Quantity input | Number field per line | Min 1; max = available stock (TBD OQ-2); integer only |
| Update trigger | On-blur / Enter / explicit "Update" button | Must prevent accidental updates |
| Updated subtotal | Recalculated immediately after update | `unit_price × new_quantity` |
| Updated grand total | Sum of all updated subtotals | Reflects change in real time |
| Validation message | Inline error if quantity is invalid | e.g. "Only X items available" |

### Acceptance Criteria

**Happy Path**

- GIVEN a line item with quantity 1  
  WHEN the user changes the quantity to 3 and confirms  
  THEN the line subtotal updates to `unit_price × 3` and the grand total recalculates correctly.

**Boundary**

- GIVEN a product with 5 units in stock  
  WHEN the user sets the quantity to 5  
  THEN the update is accepted and the grand total reflects the new value.

- GIVEN a product with 5 units in stock  
  WHEN the user attempts to set quantity to 6  
  THEN an inline message "Only 5 items available" is shown and the quantity is not saved above 5.

**Invalid Input**

- GIVEN a user enters 0 in the quantity field  
  WHEN they confirm  
  THEN the line is **automatically removed** from the cart (no confirmation prompt); grand total recalculates.

- GIVEN a user enters a non-integer or negative value  
  WHEN they confirm  
  THEN the field reverts to the previous valid value; no cart mutation occurs.

### Out of Scope (this story)

- Removing items via quantity = 0 triggers a remove (covered by US-CART-004).
- Stock reservation (stock is only decremented on order creation).

### NFRs

| ID | Requirement |
|---|---|
| NFR-04 | Cart update POST requests protected by antiforgery tokens |
| NFR-05 | Totals computed as `decimal(18,2)` |

### Resolved Decisions

| # | Question | Decision |
|---|---|---|
| OQ-5 | Quantity update via AJAX or post-back? | **AJAX** — no page reload |
| OQ-6 | Quantity = 0: auto-remove or prompt? | **Auto-remove** — line deleted immediately |

---

## US-CART-004 — Remove Item from Cart

### Story Summary

> **As a** guest or customer,  
> **I want to** remove a specific item from my cart,  
> **So that** I can discard products I no longer want to purchase.

| Field | Value |
|---|---|
| ID | US-CART-004 |
| Epic | Shopping Cart |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §2, US-005 |

### Preconditions

- Cart has at least one line item.
- User is on the `/cart` page.

### Workflow

1. User clicks "Remove" (or trash icon) on a cart line item.
2. A confirmation prompt appears inline: "Remove [Product Name] from your cart?" with Confirm / Cancel buttons.
3. User confirms.
4. System removes the line from the session cart.
5. Grand total recalculates; cart badge count decrements.
6. If the last item is removed, the empty-cart state is shown.

### Screen Definition

**Cart Line — Remove Action**

| Element | Description | Rules |
|---|---|---|
| "Remove" button / icon | Per-line action (trash icon or "Remove" link) | Visible on every line item |
| Confirmation prompt | Inline: "Remove [Product Name] from your cart?" with Confirm / Cancel | Appears after clicking Remove; Cancel restores original state |
| Empty state transition | "Your cart is empty." message | Shown immediately when last item is removed |

### Acceptance Criteria

**Happy Path**

- GIVEN a cart with multiple items  
  WHEN the user clicks "Remove" on one line  
  THEN a confirmation prompt appears; upon confirming, that line is deleted, the cart badge decrements, and the grand total recalculates.

- GIVEN the user clicks "Remove" but then clicks "Cancel" on the prompt  
  WHEN the prompt is dismissed  
  THEN the cart is unchanged.

**Last Item**

- GIVEN a cart with exactly one item  
  WHEN the user removes it  
  THEN the cart is empty, the empty-state message is displayed, and "Proceed to Checkout" is hidden.

**Security**

- GIVEN a remove request with a line ID that belongs to a different session  
  WHEN the server processes it  
  THEN the request is rejected; no cross-session cart manipulation is possible.

- GIVEN any remove POST request  
  WHEN submitted  
  THEN an antiforgery token is validated (NFR-04).

### Out of Scope (this story)

- Undo / restore removed item.
- Bulk "Clear cart" (not in scope for MVP).

### NFRs

| ID | Requirement |
|---|---|
| NFR-04 | Remove request protected by antiforgery token |

### Resolved Decisions

| # | Question | Decision |
|---|---|---|
| OQ-7 | Remove: immediate or confirm dialog? | **Confirmation dialog** before removing |
| OQ-8 | "Clear cart" button in scope? | **No** — out of MVP scope |

---

## Traceability Table

| Story ID | Source | Requirement | Upstream ID | Status |
|---|---|---|---|---|
| US-CART-001 | product-brief.md | Add products to cart | US-004 | Draft |
| US-CART-002 | product-brief.md | View cart, display total price | US-004, US-005 | Draft |
| US-CART-003 | product-brief.md | Update product quantities | US-005 | Draft |
| US-CART-004 | product-brief.md | Remove products from cart | US-005 | Draft |

---

## Risk, Assumption, Issue, Dependency Log

| Type | Description | Impact | Owner |
|---|---|---|---|
| Assumption | Cart is session-based (cookie); no DB persistence for MVP | Cart lost on session expiry or browser close | Dev / PO |
| Assumption | No stock reservation during cart session; stock decremented on order create only | Race condition possible if two users buy the last item simultaneously | Dev |
| Dependency | US-CART-001 depends on US-CAT-004 (product detail page must exist) | Sprint ordering | Dev |
| Dependency | US-CART-002 and US-CART-003 depend on US-CART-001 (cart must have items) | Sprint ordering | Dev |
| Risk | Session cart lost on server restart (unless session backed by distributed cache/DB) | Data loss for users mid-shop | Dev — consider sticky sessions or cookie-based cart serialization |

---

## Resolved Decisions Summary

| # | Question | Story | Decision |
|---|---|---|---|
| OQ-1 | Cart badge: distinct lines or total quantity? | US-CART-001 | ✅ **Total item quantity** |
| OQ-2 | Max quantity capped at available stock? | US-CART-001, US-CART-003 | ✅ **Yes** |
| OQ-3 | Cart price: locked or live from DB? | US-CART-002 | ✅ **Live from DB** |
| OQ-4 | Mini-cart drawer or dedicated page? | US-CART-002 | ✅ **Dedicated `/cart` page** |
| OQ-5 | Quantity update: AJAX or post-back? | US-CART-003 | ✅ **AJAX** |
| OQ-6 | Quantity = 0: auto-remove or prompt? | US-CART-003 | ✅ **Auto-remove** |
| OQ-7 | Remove: immediate or confirm dialog? | US-CART-004 | ✅ **Confirmation dialog** |
| OQ-8 | "Clear cart" in scope? | US-CART-004 | ✅ **No** |

---

## INVEST Check

| Story | Independent | Negotiable | Valuable | Estimable | Small | Testable |
|---|---|---|---|---|---|---|
| US-CART-001 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-CART-002 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-CART-003 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-CART-004 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
