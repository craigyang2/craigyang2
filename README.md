# PixelVault Digital Store

A responsive online store for selling digital products such as templates, ebooks, design assets, and UI kits. The storefront is built with plain HTML, CSS, and JavaScript so it can be hosted on any static hosting provider.

## Features

- Product catalog with prices, categories, badges, and file types
- Interactive cart drawer with quantity controls and running totals
- Checkout call-to-action that explains instant digital delivery
- Responsive landing page sections for benefits, products, FAQs, and a creator contact form
- No build step or external JavaScript dependencies

## Run locally

Open `index.html` in a browser, or serve the folder with any static server:

```bash
python3 -m http.server 8000
```

Then visit `http://localhost:8000`.

## Customize products

Edit the `products` array in `app.js` to change names, descriptions, prices, badges, and file types.
