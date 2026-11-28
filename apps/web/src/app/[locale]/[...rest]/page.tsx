import { notFound } from 'next/navigation';

/** Any path that no page matches (e.g. `/es/no-existe`) renders the localized `[locale]/not-found.tsx` with a 404. */
export default function CatchAllPage(): never {
  notFound();
}
