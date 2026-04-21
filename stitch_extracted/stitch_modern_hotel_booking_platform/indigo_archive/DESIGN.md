# Design System: The Editorial Concierge

## 1. Overview & Creative North Star
**Creative North Star: "The Digital Curator"**

This design system is not a template; it is a bespoke editorial framework. It moves away from the "boxy" nature of traditional SaaS and towards the fluid, intentional layout of a high-end travel monograph. We achieve this through **Intentional Asymmetry** and **Tonal Depth**. 

While the admin dashboard prioritizes high-density utility, the public-facing experience utilizes generous whitespace and serif-interplay to guide the user’s eye. The goal is to make the user feel like they are flipping through a curated portfolio rather than browsing a database. We reject rigid borders in favor of soft, layered surfaces that mimic the physical stacking of fine stationery.

---

## 2. Colors & Surface Philosophy
The palette balances the authority of Indigo with the modern vibrance of Teal and Purple. 

### The "No-Line" Rule
**Explicit Instruction:** Do not use 1px solid borders to define sections. Layout boundaries must be established via background color shifts. For example, a `surface-container-low` section should sit atop a `surface` background to create a "well" effect.

### Surface Hierarchy & Nesting
Treat the UI as a series of physical layers. Use the `surface-container` tokens to create "nested" depth:
- **Base Layer:** `surface` (#f8f9fa)
- **Secondary Sectioning:** `surface-container-low` (#f3f4f5)
- **Primary Content Cards:** `surface-container-lowest` (#ffffff)
- **Prominent Utility/Sidebars:** `surface-container-high` (#e7e8e9)

### The "Glass & Gradient" Rule
To elevate the "Editorial" feel, use **Glassmorphism** for floating navigation bars or booking modals. Apply a `surface` color at 70% opacity with a `backdrop-blur` of 12px. For primary CTAs, use a subtle linear gradient from `primary` (#24389c) to `primary_container` (#3f51b5) at a 135-degree angle to add "soul" and dimension.

---

## 3. Typography
We use a dual-typeface system to bridge the gap between "Editorial Luxury" and "SaaS Functionality."

*   **Display & Headlines:** `Newsreader` (Serif). This brings the "Editorial" brand to life. It should be used for property names, hero statements, and section titles. It conveys prestige and a curated touch.
*   **Interface & Body:** `Inter` (Sans-Serif). Used for all functional elements, labels, and long-form descriptions to ensure maximum legibility and a modern SaaS feel.

**Scale Highlights:**
- **Display-LG (Newsreader, 3.5rem):** Reserved for hero titles. Use `-0.02em` letter spacing.
- **Title-MD (Inter, 1.125rem):** Standard for card titles and navigation links.
- **Label-SM (Inter, 0.6875rem):** Used for metadata (e.g., "Price per night") in All-Caps with `0.05em` tracking.

---

## 4. Elevation & Depth
Hierarchy is achieved through **Tonal Layering** rather than structural lines.

*   **The Layering Principle:** Place a `surface-container-lowest` card on a `surface-container-low` background. This creates a soft "lift" that feels integrated into the environment.
*   **Ambient Shadows:** For floating elements (Modals, Dropdowns), use a `primary-fixed` tinted shadow: `0px 12px 32px -4px rgba(36, 56, 156, 0.08)`. Avoid pure black/grey shadows.
*   **The "Ghost Border" Fallback:** If a border is required for accessibility, use `outline-variant` (#c5c5d4) at **20% opacity**. Never use 100% opaque borders.
*   **Glassmorphism:** Use for the public-facing header. This allows property imagery to bleed through the navigation, softening the transition from content to interface.

---

## 5. Components

### Buttons & Interaction
- **Primary:** Gradient-filled (`primary` to `primary-container`). Roundedness: `md` (0.75rem). Use `on-primary` text.
- **Secondary:** `surface-container-high` background with `primary` text. No border.
- **Tertiary:** Ghost style. `primary` text, no background until hover (`surface-container-low`).

### Cards & High-Density Lists
- **The Divider Rule:** Forbid 1px divider lines. Separate list items using 12px of vertical whitespace or alternating `surface` and `surface-container-low` backgrounds.
- **Booking Cards:** Use `xl` (1.5rem) corner radius for public-facing imagery, but `sm` (0.25rem) for admin dashboard data cards to maximize space.

### Input Fields
- **Style:** Background-filled using `surface-container-highest`. 
- **Active State:** Change background to `surface-container-lowest` and add a 2px `primary` bottom-bar (rather than a full perimeter stroke).

### Admin Dashboard Sidebar
- **Density:** High. Use `label-md` for navigation links.
- **Color:** Use `surface-dim` for the sidebar background to distinguish the "engine room" from the content "stage."

---

## 6. Do's and Don'ts

### Do
- **Do** use `Newsreader` for any text that is meant to be "read" (storytelling) and `Inter` for text meant to be "used" (data).
- **Do** use asymmetrical padding (e.g., more padding on the left of a hero section) to create an editorial layout.
- **Do** use `surface-tint` at 5% opacity for large background areas to give the site a "warm" paper feel rather than "cold" digital white.

### Don'ts
- **Don't** use 1px solid black or grey borders. They break the editorial flow.
- **Don't** use standard "drop shadows." Only use tinted, diffused ambient shadows.
- **Don't** clutter the public-facing site. If an element isn't vital for the "Curator" experience, hide it in a "More Details" secondary surface.
- **Don't** use vibrant green/red for status if they clash with the Indigo brand. Use `on-error-container` or `on-secondary-container` for more sophisticated, muted feedback tones.