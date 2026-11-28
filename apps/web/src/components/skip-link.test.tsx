import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { SkipLink } from './skip-link';

// ST-1.03 sample component test / NFR-A11Y-01 (WCAG 2.2 SC 2.4.1 Bypass Blocks).
describe('SkipLink', () => {
  it('ST-1.03 renders a link to the main content with the translated label', () => {
    render(<SkipLink targetId="main-content" label="Saltar al contenido principal" />);

    const link = screen.getByRole('link', { name: 'Saltar al contenido principal' });
    expect(link).toHaveAttribute('href', '#main-content');
  });
});
