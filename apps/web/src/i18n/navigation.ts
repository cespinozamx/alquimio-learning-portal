import { createNavigation } from 'next-intl/navigation';
import { routing } from './routing';

/** Locale-aware navigation: use these instead of next/link and next/navigation so slugs stay localized. */
export const { Link, getPathname, redirect, usePathname, useRouter } = createNavigation(routing);
