# NashTech Shop — Product Requirements

- **Status**: Draft
- **Owner**: TBD

## 1. Vision

An online sales website where visitors browse a product catalogue, add items to a cart,
check out, and track orders; store administrators manage catalogue, stock, and orders.

## 2. Personas

| Persona | Goal |
|---------|------|
| Guest | Browse and search products, add to cart, register at checkout |
| Customer | Place orders, view order history, manage profile and addresses |
| Store Admin | Manage products, categories, stock, prices, and order fulfilment |

## 3. In Scope (MVP)

1. Product catalogue with categories, search, and filtering.
2. Product detail page with images, price, and stock availability.
3. Shopping cart (session for guests, persisted for signed-in customers).
4. Checkout: address, delivery option, payment placeholder, order confirmation.
5. Authentication and profile management (ASP.NET Core Identity).
6. Order history for customers.
7. Admin area: product/category CRUD, stock adjustment, order status updates.

## 4. Out of Scope (MVP)

Real payment gateway settlement, multi-currency, marketplace sellers, returns/refunds workflow,
recommendation engine, mobile apps.

## 5. Non-Functional Requirements

| ID | Requirement |
|----|-------------|
| NFR-01 | Catalogue page responds in < 500 ms at p95 with 10k products |
| NFR-02 | All pages usable on mobile viewports from 360 px |
| NFR-03 | Passwords hashed by ASP.NET Core Identity; no secret in source control |
| NFR-04 | All state-changing requests protected by antiforgery tokens |
| NFR-05 | Money stored and computed as `decimal(18,2)` |
| NFR-06 | WCAG 2.1 AA for catalogue and checkout flows |
| NFR-07 | Availability 99.5% monthly; health endpoint at `/health` |

## 6. Assumptions

- Single currency and single warehouse for MVP.
- Payment is simulated; integration is a later epic.

## 7. Open Questions

- Guest checkout allowed, or account required?
- Tax and shipping rules per region?
