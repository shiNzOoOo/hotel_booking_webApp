/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  darkMode: "class",
  theme: {
      extend: {
          "colors": {
              "inverse-surface": "#2e3132",
              "secondary-fixed": "#93f2f2",
              "on-tertiary-fixed-variant": "#5727a6",
              "on-secondary-fixed-variant": "#004f4f",
              "surface-container-highest": "#e1e3e4",
              "secondary": "#006a6a",
              "on-surface-variant": "#454652",
              "secondary-container": "#90efef",
              "outline": "#757684",
              "outline-variant": "#c5c5d4",
              "on-tertiary-container": "#ddc9ff",
              "surface-dim": "#d9dadb",
              "surface-container-high": "#e7e8e9",
              "error": "#ba1a1a",
              "on-primary-fixed": "#00105c",
              "surface-container-low": "#f3f4f5",
              "on-primary": "#ffffff",
              "surface-variant": "#e1e3e4",
              "on-primary-container": "#cacfff",
              "primary-container": "#3f51b5",
              "tertiary-fixed-dim": "#d3bbff",
              "surface": "#f8f9fa",
              "surface-tint": "#4355b9",
              "tertiary-fixed": "#ebddff",
              "inverse-on-surface": "#f0f1f2",
              "on-secondary-container": "#006e6e",
              "surface-container": "#edeeef",
              "on-tertiary": "#ffffff",
              "on-tertiary-fixed": "#250059",
              "surface-container-lowest": "#ffffff",
              "on-secondary": "#ffffff",
              "primary-fixed": "#dee0ff",
              "secondary-fixed-dim": "#76d6d5",
              "inverse-primary": "#bac3ff",
              "primary": "#24389c",
              "on-surface": "#191c1d",
              "on-primary-fixed-variant": "#293ca0",
              "on-error": "#ffffff",
              "background": "#f8f9fa",
              "error-container": "#ffdad6",
              "tertiary": "#5322a2",
              "primary-fixed-dim": "#bac3ff",
              "surface-bright": "#f8f9fa",
              "on-error-container": "#93000a",
              "tertiary-container": "#6b3fbb",
              "on-background": "#191c1d",
              "on-secondary-fixed": "#002020"
          },
          "borderRadius": {
              "DEFAULT": "0.25rem",
              "lg": "0.5rem",
              "xl": "0.75rem",
              "full": "9999px"
          },
          "fontFamily": {
              "headline": ["Newsreader", "serif"],
              "body": ["Inter", "sans-serif"],
              "label": ["Inter", "sans-serif"]
          }
      },
  },
  plugins: [
      require('@tailwindcss/container-queries'),
      require('@tailwindcss/forms')
  ],
}
