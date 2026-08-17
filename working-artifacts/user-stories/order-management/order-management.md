# User Stories — Order Management

## Artifact Header

| Field | Value |
|---|---|
| Project/Client | NashTech Shop |
| Module/Process/Domain | Order Management |
| Artifact Purpose | Define sprint-ready user stories with full acceptance criteria for Order Management MVP |
| Audience | Developers, QA, Product Owner, Scrum Master |
| Source Inputs | `docs/product-brief.md`, `docs/requirements/prd.md`, `docs/requirements/user-stories.md` |
| Version/Date | 1.1 / 2026-08-17 |
| Author/Reviewer | BA Agent |
| Status | OQs Resolved |

---

## Epic: Order Management

**Business Objective:** Enable customers to submit an order from their cart, receive confirmation, and view order details — completing the purchase loop.

**Personas:**
- **Guest / Customer** — places an order from a non-empty cart.

**Key constraints (from product-brief.md):**
- No online payment integration (payment is simulated / placeholder).
- No customer registration/login (authentication is out of scope for MVP).
- Guest checkout assumed for MVP.

---

## US-ORD-001 — Submit Order from Cart (Checkout)

### Story Summary

> **As a** guest or customer,  
> **I want to** submit my cart as an order by providing a delivery address,  
> **So that** I can complete my purchase and have items sent to me.

| Field | Value |
|---|---|
| ID | US-ORD-001 |
| Epic | Order Management |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §3, US-007 |

### Preconditions

- Session cart contains at least one item.
- Each item in the cart has `Stock ≥ quantity requested`.
- User is on the `/cart` page and clicks "Proceed to Checkout".

### Workflow

1. User clicks "Proceed to Checkout" from `/cart`.
2. System navigates to `/checkout`.
3. User fills in the delivery address form.
4. User clicks "Place Order".
5. System validates:
   a. All form fields pass validation.
   b. For each cart line: current `Stock ≥ requested quantity` (re-checked at order creation time).
6. If valid:
   a. Order record is created with status `Confirmed`.
   b. Stock is decremented for each ordered product.
   c. Session cart is cleared.
   d. User is redirected to the order confirmation page (`/orders/{orderId}/confirmation`).
7. If stock check fails: user is returned to the cart with an error message identifying the out-of-stock item(s).

### Screen Definition

**Page: Checkout (`/checkout`)**

| Element | Description | Rules |
|---|---|---|
| Order summary | Read-only list of cart items with quantities and subtotals | Mirrors cart contents; not editable on this page |
| Grand total | Final total from cart | `decimal(18,2)` |
| Full name field | Text input | Required; max 100 chars |
| Email field | Email input | Required; valid email format; max 200 chars |
| Phone field | Text input | **Required**; max 20 chars |
| Street address field | Text input | Required; max 200 chars |
| City field | Text input | Required; max 100 chars |
| Postal code field | Text input | Required; max 20 chars |
| Country field | Dropdown (pre-populated list) | Required; default "Vietnam" |
| Payment section | Placeholder label "Payment on delivery" | No real payment processing (MVP) |
| "Place Order" button | Primary CTA submit | Disabled until all required fields are valid |
| Back to cart link | Secondary action | Returns user to `/cart` without losing form data (best-effort) |

### Acceptance Criteria

**Happy Path**

- GIVEN a non-empty cart and all required address fields filled  
  WHEN the user clicks "Place Order"  
  THEN an order is created with status `Confirmed`, stock is decremented for each item, the session cart is emptied, and the user is redirected to `/orders/{orderId}/confirmation?token={accessToken}`.

- GIVEN the order is created  
  WHEN the confirmation page loads  
  THEN the order number, list of ordered items with quantities and prices, grand total, delivery address, and status `Confirmed` are displayed.

**Stock Validation at Order Creation**

- GIVEN a product in the cart whose stock drops to 0 (race condition) between cart load and order submission  
  WHEN the user clicks "Place Order"  
  THEN the system detects the shortage, does not create the order, and returns the user to the cart with the message "[Product Name] is no longer available in the requested quantity."

- GIVEN a cart item with requested quantity 3 but only 2 units remain  
  WHEN the user places the order  
  THEN the order is rejected with a clear message; no partial order is created; stock is not decremented.

**Form Validation**

- GIVEN a user submits the checkout form with a missing required field (e.g. no city)  
  WHEN the form is submitted  
  THEN server-side validation returns the form with an inline error on the missing field; no order is created.

- GIVEN a user submits with an invalid email format  
  WHEN the form is submitted  
  THEN server-side validation shows "Please enter a valid email address"; no order is created.

**Empty Cart Guard**

- GIVEN a user navigates directly to `/checkout` with an empty session cart  
  WHEN the page loads  
  THEN the user is redirected to `/cart` with the message "Your cart is empty."; no checkout form is shown.

**Security**

- GIVEN any checkout POST request  
  WHEN submitted  
  THEN an antiforgery token is validated server-side (NFR-04).

- GIVEN a checkout POST with a manipulated order total in the request body  
  WHEN the server processes it  
  THEN the total is recalculated server-side from current product prices; the client-supplied total is ignored.

### Out of Scope (this story)

- Online payment processing (out of scope per product-brief.md).
- Coupon/discount codes.
- Shipping cost calculation.
- Multiple shipping addresses.

### NFRs

| ID | Requirement |
|---|---|
| NFR-04 | Checkout POST protected by antiforgery token |
| NFR-05 | Order total computed as `decimal(18,2)` |
| NFR-02 | Checkout form usable on 360 px mobile viewports |
| NFR-06 | Checkout form meets WCAG 2.1 AA (labels, error messages, focus management) |

### Open Questions

| # | Question | Impact | Owner |
|---|---|---|---|
| OQ-1 | Country field: free text or fixed dropdown? Default country? | UX / Data | Product Owner |
| OQ-2 | Is phone number required or optional? | Business rule | Product Owner |
| OQ-3 | What happens when stock check partially fails (some items OK, some not)? Allow partial order or reject all? | Business rule | Product Owner |
| OQ-4 | What order statuses exist for MVP: `Pending` only, or also `Confirmed`? | Domain model | Dev / PO |

---

## US-ORD-002 — View Order Confirmation

### Story Summary

> **As a** guest or customer,  
> **I want to** see an order confirmation page after placing my order,  
> **So that** I have a record of my purchase and know the order was received.

| Field | Value |
|---|---|
| ID | US-ORD-002 |
| Epic | Order Management |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §3, US-007 |

### Preconditions

- Order was successfully created (US-ORD-001 completed successfully).
- User is redirected to `/orders/{orderId}/confirmation`.

### Workflow

1. System redirects user to `/orders/{orderId}/confirmation` after order creation.
2. Page displays full order summary: order number, items, totals, and delivery address.
3. A call-to-action links back to the product catalogue ("Continue Shopping").

### Screen Definition

**Page: Order Confirmation (`/orders/{orderId}/confirmation`)**

| Element | Description | Rules |
|---|---|---|
| Confirmation heading | "Order placed successfully!" or similar | Prominent success indicator |
| Order number | UUID format (e.g. `a3f2-...`) | Unique, system-generated; not a sequential integer |
| Order access token | Embedded in the confirmation URL as `?token={accessToken}` | Short-lived random token; required to view the confirmation page |
| Ordered items table | Product name, quantity, unit price, line subtotal per row | Read-only |
| Grand total | Sum of all line subtotals | `decimal(18,2)` |
| Delivery address | Full address as entered at checkout | Read-only display |
| Order status | e.g. "Pending" | Reflects initial status at creation |
| "Continue Shopping" link | Returns to `/products` | Always visible |

### Acceptance Criteria

**Happy Path**

- GIVEN an order was just created  
  WHEN the confirmation page loads  
  THEN the order number, all ordered items with quantities and prices, grand total, and delivery address are displayed correctly.

- GIVEN the confirmation page  
  WHEN the user clicks "Continue Shopping"  
  THEN they are navigated to `/products`.

**Direct URL Access (Security)**

- GIVEN a user tries to access `/orders/{orderId}/confirmation` for an order that does not belong to their session  
  WHEN the page is requested  
  THEN a 404 or 403 is returned; order details are not exposed to unauthorized users.

- GIVEN a user navigates back to the confirmation page after 24 hours (token expired)  
  WHEN the page loads  
  THEN a message "Order confirmation is no longer available." is shown; no order data is exposed.

- GIVEN a confirmation URL with an invalid or mismatched access token  
  WHEN the page is requested  
  THEN a 403 is returned; no order data is exposed.

### Out of Scope (this story)

- Email confirmation sent to customer (no email service in MVP).
- Printable invoice / PDF.

### NFRs

| ID | Requirement |
|---|---|
| NFR-05 | Totals displayed as `decimal(18,2)` |
| NFR-02 | Confirmation page usable on 360 px mobile viewports |

### Resolved Decisions

| # | Question | Decision |
|---|---|---|
| OQ-5 | Confirmation page accessibility duration? | **24 hours** via a short-lived access token in the URL |
| OQ-6 | Order number format? | **UUID** |

---

## US-ORD-003 — View Order Details

### Story Summary

> **As a** guest or customer,  
> **I want to** view the full details of a specific order,  
> **So that** I can review what I ordered, the delivery address, and the current status.

| Field | Value |
|---|---|
| ID | US-ORD-003 |
| Epic | Order Management |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §3 ("view their order confirmation and order details"), US-007 |

### Preconditions

- A confirmed order exists.
- This is a **separate page** from the order confirmation page (`/orders/{orderId}/confirmation`).
- User has the order detail link (e.g. from the confirmation page).

### Workflow

1. User navigates to `/orders/{orderId}`.
2. System loads the order for that ID.
3. System verifies the access token matches the order (Order ID + Order Access Token pair).
4. Page displays full order details.

### Screen Definition

**Page: Order Detail (`/orders/{orderId}`)**

| Element | Description | Rules |
|---|---|---|
| Order number | Heading, e.g. "Order UUID" | Required |
| Order date | Date/time the order was placed | ISO 8601 formatted display |
| Order status | Current status (e.g. Pending) | Read-only |
| Ordered items table | Product name, quantity, unit price, line subtotal | Read-only |
| Grand total | Sum of all line subtotals | `decimal(18,2)` |
| Delivery address | Full address as submitted at checkout | Read-only |
| Back link | "Back" or "Continue Shopping" | Navigates to `/products` |

### Acceptance Criteria

**Happy Path**

- GIVEN a valid order ID  
  WHEN the user opens `/orders/{orderId}`  
  THEN the order number, date, status, items, totals, and delivery address are displayed.

**Not Found**

- GIVEN a non-existent order ID in the URL  
  WHEN the page is requested  
  THEN a 404 response is returned with a user-friendly "Order not found" message.

**Access Control**

- GIVEN a URL with a valid order ID but missing or incorrect access token  
  WHEN the page is requested  
  THEN a 403 is returned; no order data is exposed.

- GIVEN a valid order ID and correct access token  
  WHEN the user opens the order detail page  
  THEN full order information is displayed.

### Out of Scope (this story)

- Order cancellation or modification.
- Order tracking / shipment status integration.

### NFRs

| ID | Requirement |
|---|---|
| NFR-05 | Totals displayed as `decimal(18,2)` |
| NFR-02 | Page usable on 360 px mobile viewports |

### Resolved Decisions

| # | Question | Decision |
|---|---|---|
| OQ-7 | Confirmation page and order detail page: same or separate? | **Separate pages** — `/orders/{id}/confirmation` (24h token) and `/orders/{id}` (token-gated detail) |
| OQ-8 | Order ownership without auth? | **Order ID + random Order Access Token** embedded in URL |

---

## Traceability Table

| Story ID | Source | Requirement | Upstream ID | Status |
|---|---|---|---|---|
| US-ORD-001 | product-brief.md | Submit order; system validates stock; stock decremented | US-007 | Draft |
| US-ORD-002 | product-brief.md | View order confirmation | US-007 | Draft |
| US-ORD-003 | product-brief.md | View order details | US-007 | Draft |

---

## Risk, Assumption, Issue, Dependency Log

| Type | Description | Impact | Owner |
|---|---|---|---|
| Assumption | Guest checkout (no authentication) for MVP | Order ownership tied to session token; no persistent user account | Dev / PO |
| Assumption | Payment is placeholder "Pay on delivery" — no gateway integration | No real payment flow; simulated only | Dev |
| Assumption | No partial orders; all items must be in stock for order to succeed | Stricter UX but simpler domain model | Dev |
| Dependency | US-ORD-001 depends on US-CART-002 (cart must be viewable and non-empty) | Sprint ordering | Dev |
| Dependency | Stock decrement in US-ORD-001 must use a database transaction to prevent race conditions | Data integrity | Dev |
| Risk | Two users simultaneously buying the last unit — stock could go negative without pessimistic locking or optimistic concurrency check | Inventory integrity | Dev — use EF Core concurrency token or row-level lock |
| Risk | Order confirmation page accessible only during session — user cannot retrieve order later without authentication | UX gap | PO — consider storing order ID in a short-lived token or cookie |

---

## Resolved Decisions Summary

| # | Question | Story | Decision |
|---|---|---|---|
| OQ-1 | Country field: dropdown or free text? | US-ORD-001 | ✅ **Dropdown, default Vietnam** |
| OQ-2 | Phone required or optional? | US-ORD-001 | ✅ **Required** |
| OQ-3 | Partial stock failure: reject all or partial? | US-ORD-001 | ✅ **Reject all** |
| OQ-4 | Order status for MVP? | US-ORD-001 | ✅ **`Confirmed`** |
| OQ-5 | Confirmation page duration? | US-ORD-002 | ✅ **24 hours via access token** |
| OQ-6 | Order number format? | US-ORD-002 | ✅ **UUID** |
| OQ-7 | Confirmation page = order detail? | US-ORD-003 | ✅ **Separate pages** |
| OQ-8 | Order ownership without auth? | US-ORD-003 | ✅ **Order ID + Access Token** |

---

## INVEST Check

| Story | Independent | Negotiable | Valuable | Estimable | Small | Testable |
|---|---|---|---|---|---|---|
| US-ORD-001 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-ORD-002 | ✓ (depends on ORD-001 for data, but can be developed with stub) | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-ORD-003 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |

> **Note:** US-ORD-001 is the most critical story in this epic — it spans cart read, stock validation, order write, and stock decrement in a single transaction. It should be estimated with Dev and broken into sub-tasks if the team's velocity requires it.
