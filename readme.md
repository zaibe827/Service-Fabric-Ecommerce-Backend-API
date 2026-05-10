This is a sample Service Fabric ecommerce application created for practice and personalization.

The solution demonstrates a lightweight checkout flow with a separate product catalog service, a stateful checkout service, and an actor-based shopping cart.

Key design points:

- Checkout processing uses a batched product lookup so the checkout service requests catalog details for all cart items in a single call.
- The checkout summary computes the total dynamically at runtime instead of storing it as a separate field.
- API controllers and service helpers have been reorganized for clarity and maintainability.

The code has been adjusted from its reference, built as a learning exercise in Service Fabric architecture — implements a REST API with stateful checkout and product catalog services.