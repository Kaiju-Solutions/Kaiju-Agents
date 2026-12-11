(() => {
  const toggle = document.getElementById("theme-toggle");
  const themeKey = "theme";
  let preference;
  try {
    preference = localStorage.getItem(themeKey);
  } catch {
    // Some browsers restrict storage for file URLs.
  }

  function setDarkMode(dark) {
    document.body.classList.toggle("dark-mode", dark);
    toggle.setAttribute("aria-pressed", String(dark));
  }

  setDarkMode(preference ? preference === "dark" : matchMedia("(prefers-color-scheme: dark)").matches);
  toggle.addEventListener("click", () => {
    const dark = !document.body.classList.contains("dark-mode");
    setDarkMode(dark);
    try {
      localStorage.setItem(themeKey, dark ? "dark" : "light");
    } catch {
      // The toggle still works for the current page.
    }
  });

  const contents = document.querySelector(".offline-contents");
  const narrow = matchMedia("(max-width: 768px)");
  contents.open = !narrow.matches;
  narrow.addEventListener("change", event => { contents.open = !event.matches; });

  const filter = document.getElementById("affix-filter");
  const headings = Array.from(document.querySelectorAll("#affix li")).reverse();
  filter.addEventListener("input", () => {
    const query = filter.value.trim().toLowerCase();
    for (const item of headings) {
      const match = item.firstElementChild.textContent.toLowerCase().includes(query);
      item.hidden = !match && !item.querySelector("li:not([hidden])");
    }
  });
})();
