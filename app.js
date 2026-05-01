const products = [
  {
    id: "creator-bundle",
    name: "Creator Launch Bundle",
    category: "Bundle",
    price: 49,
    description:
      "Templates, brand assets, and launch checklists for your next product drop.",
    badge: "Best value",
    fileType: "ZIP + PDF",
  },
  {
    id: "launchkit",
    name: "LaunchKit Templates",
    category: "Templates",
    price: 29,
    description:
      "Landing page, checkout, and email templates for new digital creators.",
    badge: "Best seller",
    fileType: "ZIP + Figma",
  },
  {
    id: "growth-playbook",
    name: "Growth Playbook",
    category: "Ebook",
    price: 19,
    description:
      "A concise guide to validating, launching, and promoting digital products.",
    badge: "New",
    fileType: "PDF",
  },
  {
    id: "icon-studio",
    name: "Icon Studio Pack",
    category: "Design assets",
    price: 39,
    description:
      "1,200 editable icons for SaaS dashboards, creator tools, and ecommerce projects.",
    badge: "Pro",
    fileType: "SVG + PNG",
  },
  {
    id: "analytics-dashboard",
    name: "Analytics Dashboard UI",
    category: "Templates",
    price: 49,
    description:
      "A polished dashboard kit with charts, cards, and responsive admin layouts.",
    badge: "Premium",
    fileType: "Figma",
  },
];

const cart = new Map();

const productGrid = document.querySelector("#product-grid");
const cartPanel = document.querySelector("#cart-panel");
const cartItems = document.querySelector("#cart-items");
const cartTotal = document.querySelector("#cart-total");
const cartCount = document.querySelector("#cart-count");
const cartToggle = document.querySelector(".cart-toggle");
const closeCartButton = document.querySelector(".close-cart");
const overlay = document.querySelector("[data-overlay]");
const checkoutButton = document.querySelector("#checkout-button");
const checkoutMessage = document.querySelector("#checkout-message");
const contactForm = document.querySelector("#contact-form");
const contactMessage = document.querySelector("#contact-message");

function formatCurrency(amount) {
  return new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
    maximumFractionDigits: 0,
  }).format(amount);
}

function renderProducts() {
  productGrid.innerHTML = products
    .map(
      (product) => `
        <article class="product-card">
          <div class="product-card__header">
            <span>${product.category}</span>
            <span>${product.badge}</span>
          </div>
          <h3>${product.name}</h3>
          <p>${product.description}</p>
          <div class="product-card__meta">
            <span>${product.fileType}</span>
            <strong>${formatCurrency(product.price)}</strong>
          </div>
          <button class="button button-dark" data-product-id="${product.id}">
            Add to cart
          </button>
        </article>
      `,
    )
    .join("");
}

function getCartTotal() {
  return Array.from(cart.values()).reduce(
    (total, item) => total + item.product.price * item.quantity,
    0,
  );
}

function getCartCount() {
  return Array.from(cart.values()).reduce(
    (total, item) => total + item.quantity,
    0,
  );
}

function openCart() {
  cartPanel.classList.add("is-open");
  cartPanel.setAttribute("aria-hidden", "false");
  cartToggle.setAttribute("aria-expanded", "true");
  overlay.hidden = false;
  document.body.classList.add("cart-open");
}

function closeCart() {
  cartPanel.classList.remove("is-open");
  cartPanel.setAttribute("aria-hidden", "true");
  cartToggle.setAttribute("aria-expanded", "false");
  overlay.hidden = true;
  document.body.classList.remove("cart-open");
}

function renderCart() {
  const items = Array.from(cart.values());
  const count = getCartCount();

  cartCount.textContent = count;
  cartTotal.textContent = formatCurrency(getCartTotal());
  checkoutButton.disabled = items.length === 0;

  if (items.length === 0) {
    cartItems.innerHTML =
      '<p class="cart-empty">Your cart is empty. Add a digital product to get started.</p>';
    return;
  }

  cartItems.innerHTML = items
    .map(
      ({ product, quantity }) => `
        <div class="cart-item">
          <div>
            <strong>${product.name}</strong>
            <span>${formatCurrency(product.price)} x ${quantity}</span>
          </div>
          <div class="cart-item__actions">
            <button aria-label="Decrease ${product.name}" data-decrease="${product.id}">-</button>
            <span>${quantity}</span>
            <button aria-label="Increase ${product.name}" data-increase="${product.id}">+</button>
          </div>
        </div>
      `,
    )
    .join("");
}

function addToCart(productId) {
  const product = products.find((item) => item.id === productId);
  if (!product) {
    return;
  }

  const item = cart.get(productId);
  cart.set(productId, {
    product,
    quantity: item ? item.quantity + 1 : 1,
  });

  checkoutMessage.textContent = "";
  renderCart();
  openCart();
}

function updateQuantity(productId, change) {
  const item = cart.get(productId);
  if (!item) {
    return;
  }

  const quantity = item.quantity + change;
  if (quantity <= 0) {
    cart.delete(productId);
  } else {
    cart.set(productId, { ...item, quantity });
  }

  checkoutMessage.textContent = "";
  renderCart();
}

document.addEventListener("click", (event) => {
  const addButton = event.target.closest("[data-product-id]");
  if (addButton) {
    addToCart(addButton.dataset.productId);
  }
});

cartItems.addEventListener("click", (event) => {
  const increaseButton = event.target.closest("[data-increase]");
  const decreaseButton = event.target.closest("[data-decrease]");

  if (increaseButton) {
    updateQuantity(increaseButton.dataset.increase, 1);
  }

  if (decreaseButton) {
    updateQuantity(decreaseButton.dataset.decrease, -1);
  }
});

cartToggle.addEventListener("click", openCart);
closeCartButton.addEventListener("click", closeCart);
overlay.addEventListener("click", closeCart);

checkoutButton.addEventListener("click", () => {
  if (cart.size === 0) {
    return;
  }

  checkoutMessage.textContent =
    "Demo checkout ready. Connect this button to Stripe, Lemon Squeezy, Gumroad, or Paddle to process payments and deliver download links automatically.";
});

contactForm.addEventListener("submit", (event) => {
  event.preventDefault();
  contactForm.reset();
  contactMessage.textContent =
    "Thanks! This demo form is ready to connect to your email or help desk provider.";
});

document.addEventListener("keydown", (event) => {
  if (event.key === "Escape") {
    closeCart();
  }
});

renderProducts();
renderCart();
