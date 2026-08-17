# User Stories — Product Catalogue

## Artifact Header

| Field | Value |
|---|---|
| Project/Client | NashTech Shop |
| Module/Process/Domain | Product Catalogue |
| Artifact Purpose | Define sprint-ready user stories with full acceptance criteria for Product Catalogue MVP |
| Audience | Developers, QA, Product Owner, Scrum Master |
| Source Inputs | `docs/product-brief.md`, `docs/requirements/prd.md`, `docs/requirements/user-stories.md` |
| Version/Date | 1.1 / 2026-08-17 |
| Author/Reviewer | BA Agent |
| Status | OQs Resolved |

---

## Epic: Product Catalogue

**Business Objective:** Enable guests and customers to discover, browse, and evaluate products so they can make informed purchase decisions.

**Personas:**
- **Guest** — unauthenticated visitor browsing the storefront.
- **Customer** — authenticated user who may also browse and add to cart.

---

## US-CAT-001 — Browse Product List

### Story Summary

> **As a** guest or customer,  
> **I want to** view a paginated list of all available products,  
> **So that** I can discover and explore the product catalogue.

| Field | Value |
|---|---|
| ID | US-CAT-001 |
| Epic | Product Catalogue |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §1, PRD §3.1, US-001 |

### Preconditions

- At least one published product exists in the database.
- The homepage or catalogue route (`/products`) is publicly accessible (no authentication required).

### Workflow

1. User navigates to `/products`.
2. System retrieves all published products, ordered by name ascending (default).
3. System returns the first page of results (12 products per page).
4. Page displays product cards and pagination controls.
5. User clicks a page number or next/previous to load the next page.

### Screen Definition

**Page: Product List (`/products`)**

| Element | Description | Rules |
|---|---|---|
| Page title | "Products" or "Shop" | Static heading |
| Product card | Shows: thumbnail, product name, category tag, price | Required fields; if image missing show placeholder |
| Price display | Formatted as currency (e.g. `$12.99`) | `decimal(18,2)`; no negative values shown |
| Pagination | Shows current page, total pages, previous/next controls | Hidden when total ≤ 12 products |
| Page size | 12 products per page | Fixed for MVP |
| Out-of-stock card | Product card displayed with "Out of stock" badge | "Add to Cart" button disabled; card still rendered in list |
| Empty state | "No products found." message | Shown when catalogue is empty |

### Acceptance Criteria

**Happy Path**

- GIVEN the catalogue has products  
  WHEN a user navigates to `/products`  
  THEN up to 12 product cards are displayed, each showing thumbnail, name, category, and price.

- GIVEN more than 12 products exist  
  WHEN the user is on page 1  
  THEN pagination controls are visible and reflect the correct total page count.

- GIVEN the user is on page 1 with more pages available  
  WHEN the user clicks "Next"  
  THEN the next 12 products are displayed and the URL reflects the new page (e.g. `?page=2`).

**Edge Cases**

- GIVEN the catalogue is empty  
  WHEN a user navigates to `/products`  
  THEN the message "No products found." is displayed and no product cards render.

- GIVEN a user requests a page number beyond the total (e.g. `?page=999`)  
  WHEN the page loads  
  THEN the system redirects to page 1 or returns the last valid page without an error.

**Out-of-Stock Products**

- GIVEN the catalogue contains both in-stock and out-of-stock products
  WHEN a user navigates to `/products`
  THEN out-of-stock products are displayed with an "Out of stock" badge and a disabled "Add to Cart" button.

  THEN response time is ≤ 500 ms at p95 (NFR-01).

### Out of Scope (this story)

- Sorting / ordering controls (beyond default alphabetical).
- Filtering by category (see US-CAT-002).
- Keyword search (see US-CAT-003).

### NFRs

| ID | Requirement |
|---|---|
| NFR-01 | Catalogue page responds in < 500 ms at p95 with 10k products |
| NFR-02 | Page is usable on mobile viewports from 360 px |

### Resolved Decisions

| # | Question | Decision |
|---|---|---|
| OQ-1 | Default sort order | **Name ascending (A-Z)** — already reflected in workflow |
| OQ-2 | Out-of-stock products in list? | **Yes — shown with "Out of stock" badge; Add to Cart disabled** |

---

## US-CAT-002 — Filter Products by Category

### Story Summary

> **As a** guest or customer,  
> **I want to** filter the product list by category,  
> **So that** I can quickly narrow the catalogue to products relevant to me.

| Field | Value |
|---|---|
| ID | US-CAT-002 |
| Epic | Product Catalogue |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §1, PRD §3.1, US-001 |

### Preconditions

- At least one category with at least one product exists.
- Categories are managed by the admin (admin CRUD is out of scope for this story).

### Workflow

1. User is on `/products`.
2. A category list/sidebar or dropdown is visible.
3. User selects a category.
4. System filters the product list to that category and resets to page 1.
5. URL reflects the filter (e.g. `?category=electronics`).
6. User can clear the filter by clicking "All" or removing the category param.

### Screen Definition

**Filter Controls (on Product List page)**

| Element | Description | Rules |
|---|---|---|
| Category filter | List of available categories (links or buttons) | Dynamically loaded from DB; "All" option always present; no product count shown per label |
| Active state | Selected category is visually highlighted | |
| Result count | "Showing X products in [Category]" | Shown when a filter is active |

### Acceptance Criteria

**Happy Path**

- GIVEN categories exist  
  WHEN the user loads `/products`  
  THEN the category filter is visible with all available categories and an "All" option.

- GIVEN a category with products  
  WHEN the user selects that category  
  THEN only products in that category are displayed and the page resets to page 1.

- GIVEN a category filter is active  
  WHEN the user clicks "All"  
  THEN the full product list is restored without a page reload (or with a standard redirect).

**Edge Cases**

- GIVEN a category with no products  
  WHEN the user selects it  
  THEN the message "No products found in this category." is displayed.

- GIVEN a category filter is active and the user pages forward  
  WHEN the user clicks "Next"  
  THEN the next page still respects the active category filter.

**Negative / Security**

- GIVEN a URL with an invalid or non-existent category slug  
  WHEN the page loads  
  THEN the system returns an empty-state message; no server error (500) occurs.

### Out of Scope (this story)

- Multi-category selection / OR filtering.
- Price range or attribute filters.

### NFRs

| ID | Requirement |
|---|---|
| NFR-01 | Filtered catalogue page responds in < 500 ms at p95 |
| NFR-02 | Filter controls usable on 360 px mobile viewports |

### Open Questions

| # | Question | Impact | Owner |
|---|---|---|---|
| OQ-3 | Show product count next to each category (e.g. "Electronics (24)")? | UX | Product Owner |
| OQ-4 | Should the category filter combine with keyword search (AND logic)? | Scope | Product Owner |

---

## US-CAT-003 — Search Products by Keyword

### Story Summary

> **As a** guest or customer,  
> **I want to** search for products by keyword,  
> **So that** I can quickly find a specific product without browsing the full catalogue.

| Field | Value |
|---|---|
| ID | US-CAT-003 |
| Epic | Product Catalogue |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | PRD §3.1, US-002 |

### Preconditions

- Products with names exist in the database.
- Search bar is visible on the product list page.

### Workflow

1. User types a keyword into the search bar on `/products`.
2. User submits (Enter key or search button click).
3. System queries products where **name** contains all keywords (case-insensitive AND logic — each keyword must match).
4. System displays matching results.
5. URL reflects the query (e.g. `?q=laptop`).
6. If a category filter is also active, results are further narrowed to that category (AND logic with filter).
7. Clearing the search box and submitting returns the full catalogue (category filter, if active, remains).

### Screen Definition

**Search Bar (on Product List page)**

| Element | Description | Rules |
|---|---|---|
| Search input | Text field, placeholder "Search products…" | Max 200 characters; trims whitespace |
| Search button | "Search" or magnifier icon | Submits the form |
| Query display | "Showing results for: [keyword]" banner | Visible when a search is active |
| Clear / reset | "X" button or "Clear search" link | Removes `?q` param and reloads full list |

### Acceptance Criteria

**Happy Path**

- GIVEN products exist  
  WHEN a user searches for a keyword matching one or more product **names**  
  THEN only products whose name contains that keyword are displayed.

- GIVEN a user enters two keywords (e.g. "blue shirt")  
  WHEN the search executes  
  THEN only products whose name contains **both** "blue" AND "shirt" are returned.

- GIVEN a search is active  
  WHEN the user views the page  
  THEN a banner "Showing results for: [keyword]" is visible.

**Filter + Search Combination**

- GIVEN a category filter is active AND a keyword is entered  
  WHEN the search executes  
  THEN only products in that category whose name matches the keyword are returned (AND logic).

**Edge Cases**

- GIVEN no products match the keyword  
  WHEN the search completes  
  THEN the message "No products found for '[keyword]'." is displayed and no product cards render.

- GIVEN the user submits an empty search  
  WHEN the page loads  
  THEN the full product list is returned (same as no filter).

- GIVEN a keyword with only whitespace  
  WHEN submitted  
  THEN the system treats it as an empty search and returns the full list.

**Security**

- GIVEN a user submits a search with SQL injection characters (e.g. `'; DROP TABLE --`)  
  WHEN the system processes the query  
  THEN it is parameterized / sanitized; no database error occurs and no data is leaked.

- GIVEN a user submits a search with HTML/script tags  
  WHEN the keyword is displayed back on the page  
  THEN the output is HTML-encoded; no XSS occurs.

### Out of Scope (this story)

- Full-text search ranking / relevance scoring.
- Autocomplete or type-ahead suggestions.
- Search by description or SKU (name-only match confirmed).

### NFRs

| ID | Requirement |
|---|---|
| NFR-01 | Search results page responds in < 500 ms at p95 |
| NFR-03 | No secrets or raw SQL exposed; parameterized queries required |

### Resolved Decisions

| # | Question | Decision |
|---|---|---|
| OQ-5 | Match SKU/description in search? | **No — name only** |
| OQ-6 | Multi-keyword AND vs ANY? | **AND** — all keywords must match the product name |

---

## US-CAT-004 — View Product Detail Page

### Story Summary

> **As a** guest or customer,  
> **I want to** view a product's full details on a dedicated page,  
> **So that** I can evaluate the product before deciding to add it to my cart.

| Field | Value |
|---|---|
| ID | US-CAT-004 |
| Epic | Product Catalogue |
| Priority | P1 — MVP Must-Have |
| Story Points | TBD |
| Status | Draft |
| Traces To | Product Brief §Core Features §1, PRD §3.2, US-003 |

### Preconditions

- Product exists and has `IsPublished = true`.
- User arrives via product list or a direct URL (`/products/{slug}`).

### Workflow

1. User clicks a product card in the product list.
2. System loads the product detail page for that product.
3. Page displays all product information.
4. If product is in stock, "Add to Cart" button is enabled.
5. If product is out of stock, "Add to Cart" button is disabled and an "Out of stock" badge is shown.

### Screen Definition

**Page: Product Detail (`/products/{slug}`)**

| Element | Description | Rules |
|---|---|---|
| Product name | H1 heading | Required |
| Product images | Primary image; optional gallery (MVP: single image) | Show placeholder if no image |
| Price | Formatted currency | `decimal(18,2)`; required |
| Category | Category name, linked to filtered catalogue | Required |
| Description | Multi-line text | Render as HTML-safe text; required |
| Stock status | "In stock" (green) / "Out of stock" (red/grey) | Derived from `StockQuantity > 0` |
| Quantity selector | Number input (min 1, max = current `Stock` value) | Hidden or disabled when out of stock; enforced both client-side and server-side |
| "Add to Cart" button | Primary CTA | Disabled + greyed when out of stock |
| Breadcrumb | Home > Products > [Category] > [Product Name] | Navigation aid |

### Acceptance Criteria

**Happy Path**

- GIVEN a published (`IsPublished = true`), in-stock product  
  WHEN a user opens `/products/{slug}`  
  THEN name, description, price, category, image, and "In stock" status are displayed.

- GIVEN an in-stock product  
  WHEN the page loads  
  THEN the "Add to Cart" button is enabled.

**Out-of-Stock**

- GIVEN a product with `StockQuantity = 0`  
  WHEN a user opens the product detail page  
  THEN an "Out of stock" badge is shown and the "Add to Cart" button is visibly disabled.

- GIVEN a product is out of stock  
  WHEN a user attempts to submit an add-to-cart request via direct HTTP  
  THEN the server rejects the request with an appropriate error (stock validation in the Application layer).

**Navigation**

- GIVEN a user on the product detail page  
  WHEN they click the category breadcrumb link  
  THEN they are returned to the product list filtered by that category.

**Not Found / Unpublished**

- GIVEN a URL with a non-existent or invalid product slug  
  WHEN the page is requested  
  THEN a 404 Not Found response is returned with a user-friendly "Product not found" message; no unhandled exception.

- GIVEN a product with `IsPublished = false`  
  WHEN a user requests its URL  
  THEN a 404 is returned; the product is not visible to guests or customers.

### Out of Scope (this story)

- Product reviews and ratings (explicitly out of scope per `product-brief.md`).
- Multiple product images / image gallery (deferred post-MVP).
- Related products / recommendations.

### NFRs

| ID | Requirement |
|---|---|
| NFR-02 | Page usable on mobile viewports from 360 px |
| NFR-04 | All state-changing requests (add-to-cart) protected by antiforgery tokens |
| NFR-05 | Price stored and computed as `decimal(18,2)` |

### Resolved Decisions

| # | Question | Decision |
|---|---|---|
| OQ-7 | Product URL: ID or slug? | **Slug** — SEO-friendly URL `/products/{slug}` |
| OQ-8 | Quantity selector max = available stock? | **Yes** — enforced client-side and server-side |
| OQ-9 | Published flag or all products visible? | **Published flag** — `IsPublished = true` required; unpublished products return 404 |

---

## Traceability Table

| Story ID | Source | Requirement | Upstream ID | Status |
|---|---|---|---|---|
| US-CAT-001 | product-brief.md, prd.md | Browse paginated product list | US-001 | Draft |
| US-CAT-002 | product-brief.md, prd.md | Filter by category | US-001 | Draft |
| US-CAT-003 | prd.md | Keyword search | US-002 | Draft |
| US-CAT-004 | product-brief.md, prd.md | Product detail page with stock status | US-003 | Draft |

---

## Risk, Assumption, Issue, Dependency Log

| Type | Description | Impact | Owner |
|---|---|---|---|
| Decision | `IsPublished` flag controls product visibility; unpublished products are hidden from guests | Requires admin tooling to set flag (admin epic) | Dev |
| Assumption | Single image per product for MVP | Gallery deferred | Dev |
| Assumption | Search uses SQL `LIKE` / EF Core `Contains()` on `Name` column — no full-text search engine | Acceptable for MVP scale | Dev |
| Dependency | US-CAT-002 and US-CAT-003 share `/products` page; filter + search use AND logic with combined query params | Sprint ordering | Dev |
| Risk | `LIKE` search on large product tables may not meet NFR-01 at scale | Add DB index on `Name` column | Dev |

---

## Resolved Decisions Summary

| # | Question | Story | Decision |
|---|---|---|---|
| OQ-1 | Default product sort order | US-CAT-001 | ✅ **Name ascending (A-Z)** |
| OQ-2 | Display out-of-stock products in list with badge? | US-CAT-001 | ✅ **Yes — shown, Add to Cart disabled** |
| OQ-3 | Show product count per category label? | US-CAT-002 | ✅ **No** |
| OQ-4 | Category filter + keyword search combined (AND logic)? | US-CAT-002/003 | ✅ **Yes — AND logic** |
| OQ-5 | Match SKU/code in search? | US-CAT-003 | ✅ **No — name only** |
| OQ-6 | Multi-keyword AND vs ANY? | US-CAT-003 | ✅ **AND** |
| OQ-7 | Product URL: numeric ID or slug? | US-CAT-004 | ✅ **Slug** |
| OQ-8 | Quantity selector max = available stock? | US-CAT-004 | ✅ **Yes** |
| OQ-9 | Published flag or all products visible? | US-CAT-004 | ✅ **Published flag (`IsPublished`)** |

---

## INVEST Check

| Story | Independent | Negotiable | Valuable | Estimable | Small | Testable |
|---|---|---|---|---|---|---|
| US-CAT-001 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-CAT-002 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-CAT-003 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| US-CAT-004 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |

> **Note:** US-CAT-002 and US-CAT-003 share the same `/products` page and must be tested together — filter (`?category=`) and search (`?q=`) are combined with AND logic.
