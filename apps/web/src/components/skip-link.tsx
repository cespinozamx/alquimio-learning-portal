import type { ReactElement } from 'react';

export interface SkipLinkProps {
  /** `id` of the element that holds the main content. */
  readonly targetId: string;
  /** Already-translated label (i18n: no literal UI strings). */
  readonly label: string;
}

/**
 * First focusable element of every page: lets keyboard and screen-reader users skip the navigation
 * (WCAG 2.2 SC 2.4.1 Bypass Blocks, NFR-A11Y-01).
 */
export function SkipLink({ targetId, label }: SkipLinkProps): ReactElement {
  return (
    <a className="skip-link" href={`#${targetId}`}>
      {label}
    </a>
  );
}
