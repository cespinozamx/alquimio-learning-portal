import { fireEvent, render, screen } from '@testing-library/react';
import { afterEach, describe, expect, it } from 'vitest';
import {
  applyTheme,
  readStoredTheme,
  THEME_BOOTSTRAP_SCRIPT,
  THEME_BOOTSTRAP_SCRIPT_HASH,
  THEME_STORAGE_KEY,
} from './theme';
import { ThemeSelect } from './theme-select';

// ST-1.24 / FR-PLT-02: system, light and dark themes; the choice persists and applies without reload.
afterEach(() => {
  localStorage.clear();
  delete document.documentElement.dataset.theme;
});

describe('theme preference', () => {
  it('ST-1.24 light and dark set data-theme; system follows the OS (no attribute)', () => {
    applyTheme('dark');
    expect(document.documentElement.dataset.theme).toBe('dark');
    applyTheme('light');
    expect(document.documentElement.dataset.theme).toBe('light');
    applyTheme('system');
    expect(document.documentElement.dataset.theme).toBeUndefined();
  });

  it('ST-1.24 an unknown stored value falls back to system', () => {
    localStorage.setItem(THEME_STORAGE_KEY, 'purple');
    expect(readStoredTheme()).toBe('system');
    localStorage.setItem(THEME_STORAGE_KEY, 'dark');
    expect(readStoredTheme()).toBe('dark');
  });
});

describe('theme bootstrap script', () => {
  // ST-1.25 allows this inline script by its SHA-256 in the CSP: any edit must update the CSP hash on purpose.
  it('ST-1.24 has a pinned SHA-256 (CSP hash, ST-1.25)', async () => {
    const digest = await crypto.subtle.digest(
      'SHA-256',
      new TextEncoder().encode(THEME_BOOTSTRAP_SCRIPT),
    );
    const hash = btoa(String.fromCharCode(...new Uint8Array(digest)));

    expect(`sha256-${hash}`).toBe(THEME_BOOTSTRAP_SCRIPT_HASH);
  });
});

describe('ThemeSelect', () => {
  const labels = { label: 'Tema', system: 'Sistema', light: 'Claro', dark: 'Oscuro' };

  it('ST-1.24 choosing a theme applies it and remembers it', () => {
    render(<ThemeSelect labels={labels} />);

    const select = screen.getByRole('combobox', { name: 'Tema' });
    expect(select).toHaveValue('system');
    fireEvent.change(select, { target: { value: 'dark' } });

    expect(document.documentElement.dataset.theme).toBe('dark');
    expect(localStorage.getItem(THEME_STORAGE_KEY)).toBe('dark');
    expect(select).toHaveValue('dark');
  });

  it('ST-1.24 shows the stored preference', () => {
    localStorage.setItem(THEME_STORAGE_KEY, 'light');
    render(<ThemeSelect labels={labels} />);

    expect(screen.getByRole('combobox', { name: 'Tema' })).toHaveValue('light');
    expect(screen.getByRole('option', { name: 'Claro' })).toBeInTheDocument();
  });
});
