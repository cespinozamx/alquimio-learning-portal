/**
 * Theme preference (FR-PLT-02, doc 08 §2). `system` follows `prefers-color-scheme`; `light` and `dark` set
 * `data-theme` on <html>, which the CSS tokens read. The choice is kept on this device (localStorage); once a learner
 * signs in, `/me/settings` stores it server-side too (ST-1.18).
 */
export const THEME_PREFERENCES = ['system', 'light', 'dark'] as const;
export type ThemePreference = (typeof THEME_PREFERENCES)[number];

export const THEME_STORAGE_KEY = 'alquimio-theme';

export function isThemePreference(value: unknown): value is ThemePreference {
  return typeof value === 'string' && (THEME_PREFERENCES as readonly string[]).includes(value);
}

export function readStoredTheme(): ThemePreference {
  try {
    const stored = window.localStorage.getItem(THEME_STORAGE_KEY);
    return isThemePreference(stored) ? stored : 'system';
  } catch {
    // Storage blocked (privacy settings): fall back to the OS preference.
    return 'system';
  }
}

export function storeTheme(preference: ThemePreference): void {
  try {
    if (preference === 'system') {
      window.localStorage.removeItem(THEME_STORAGE_KEY);
    } else {
      window.localStorage.setItem(THEME_STORAGE_KEY, preference);
    }
  } catch {
    // Storage blocked: the theme still applies for this page view.
  }
}

export function applyTheme(
  preference: ThemePreference,
  root: HTMLElement = document.documentElement,
): void {
  if (preference === 'system') {
    delete root.dataset.theme;
  } else {
    root.dataset.theme = preference;
  }
}

/**
 * Inline script in <head>: applies a stored theme before the first paint, so a dark-theme learner never sees a light
 * flash. It mirrors `readStoredTheme` + `applyTheme`. Its content is fixed, so the CSP of ST-1.25 can allow it by hash.
 */
export const THEME_BOOTSTRAP_SCRIPT = `(function(){try{var t=localStorage.getItem('${THEME_STORAGE_KEY}');if(t==='light'||t==='dark'){document.documentElement.dataset.theme=t}}catch(e){}})();`;

/** CSP source for {@link THEME_BOOTSTRAP_SCRIPT}; a unit test fails if the script changes without this hash. */
export const THEME_BOOTSTRAP_SCRIPT_HASH = 'sha256-Cn270Eqm48osLVCCy53VVh9RoDl3Ov5x72ePk4CGfIk=';
