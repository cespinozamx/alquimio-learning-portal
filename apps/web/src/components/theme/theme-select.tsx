'use client';

import { useId, useSyncExternalStore, type ChangeEvent, type ReactElement } from 'react';
import {
  applyTheme,
  isThemePreference,
  readStoredTheme,
  storeTheme,
  THEME_PREFERENCES,
  type ThemePreference,
} from './theme';

export type ThemeSelectLabels = Readonly<Record<'label' | ThemePreference, string>>;

export interface ThemeSelectProps {
  /** Already-translated labels (i18n: no literal UI strings). */
  readonly labels: ThemeSelectLabels;
}

const listeners = new Set<() => void>();

function subscribe(listener: () => void): () => void {
  listeners.add(listener);
  // Another tab changed the theme.
  window.addEventListener('storage', listener);
  return () => {
    listeners.delete(listener);
    window.removeEventListener('storage', listener);
  };
}

function serverSnapshot(): ThemePreference {
  return 'system';
}

/** Native select (keyboard and screen-reader friendly) for system / light / dark. */
export function ThemeSelect({ labels }: ThemeSelectProps): ReactElement {
  const id = useId();
  const theme = useSyncExternalStore(subscribe, readStoredTheme, serverSnapshot);

  function handleChange(event: ChangeEvent<HTMLSelectElement>): void {
    const preference = event.target.value;
    if (!isThemePreference(preference)) {
      return;
    }

    storeTheme(preference);
    applyTheme(preference);
    listeners.forEach((listener) => listener());
  }

  return (
    <div className="theme-select">
      <label htmlFor={id}>{labels.label}</label>
      <select id={id} value={theme} onChange={handleChange}>
        {THEME_PREFERENCES.map((preference) => (
          <option key={preference} value={preference}>
            {labels[preference]}
          </option>
        ))}
      </select>
    </div>
  );
}
