# Product Brief

## Overview
Build a web store that allows customers to browse products, view product details, add products to a shopping cart, and place orders.

The system will provide a customer-facing storefront and basic product management functionality.

## Target users
- Customers who want to browse products and purchase items online.
- Store administrators who manage products and inventory.

## Core features (MVP — max 3)
1. Product browsing and product details
   - Customers can view the product list.
   - Customers can filter products by category.
   - Customers can view product details, including name, price, description, image, and available stock.

2. Shopping cart
   - Customers can add products to the cart.
   - Customers can update product quantities.
   - Customers can remove products from the cart.
   - The cart displays the total price.

3. Order management
   - Customers can submit an order from the shopping cart.
   - The system validates product availability before creating the order.
   - Customers can view their order confirmation and order details.

## Out of scope (explicitly NOT building today)
- Online payment integration.
- Customer registration, login, and social authentication.
- Product reviews and ratings.
- Discount codes and promotions.
- Shipping provider integration.

## Tech stack (align with your harness)
- Frontend: ASP.NET Core Razor Pages (.NET 9)
- Backend: ASP.NET Core Web API (.NET 9)
- Data/storage: SQL Server with Entity Framework Core