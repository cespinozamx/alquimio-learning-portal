// ESLint flat config for the web app (ST-1.03).
import { defineConfig, globalIgnores } from 'eslint/config';
import nextCoreWebVitals from 'eslint-config-next/core-web-vitals';
import nextTypescript from 'eslint-config-next/typescript';

// Attributes whose values are read by people or assistive technology, so they must be translated too.
const TRANSLATABLE_ATTRIBUTES =
  'alt|title|placeholder|aria-label|aria-description|aria-placeholder|aria-roledescription|aria-valuetext';
const TRANSLATABLE = `JSXAttribute[name.name=/^(${TRANSLATABLE_ATTRIBUTES})$/]`;
// A non-blank string literal or any template literal.
const TEXT = ':matches(Literal[value=/\\S/], TemplateLiteral)';
// Expressions that pick or build text: c ? 'a' : 'b', x ?? 'a', x || 'a', 'a' + b.
const COMPOSED =
  ":matches(ConditionalExpression, LogicalExpression, BinaryExpression[operator='+'])";
const ATTRIBUTE_MESSAGE = 'Translatable attributes must use an i18n message, not a literal string.';
const CHILD_MESSAGE = 'JSX text must use an i18n message, not a literal string.';

export default defineConfig([
  ...nextCoreWebVitals,
  ...nextTypescript,
  {
    // i18n (NFR-I18N-01, CLAUDE.md rule 7): no literal UI strings; text comes from es-419/en messages.
    // Known limits: ternaries nested more than one level and createElement calls in .ts files are not checked.
    files: ['**/*.{jsx,tsx}'],
    rules: {
      'react/jsx-no-literals': [
        'error',
        { noStrings: true, ignoreProps: true, allowedStrings: [] },
      ],
      'no-restricted-syntax': [
        'error',
        { selector: `${TRANSLATABLE} > Literal`, message: ATTRIBUTE_MESSAGE },
        {
          selector: `${TRANSLATABLE} > JSXExpressionContainer > ${TEXT}`,
          message: ATTRIBUTE_MESSAGE,
        },
        {
          selector: `${TRANSLATABLE} > JSXExpressionContainer > ${COMPOSED} > ${TEXT}`,
          message: ATTRIBUTE_MESSAGE,
        },
        {
          selector: `:matches(JSXElement, JSXFragment) > JSXExpressionContainer > ${COMPOSED} > ${TEXT}`,
          message: CHILD_MESSAGE,
        },
      ],
    },
  },
  globalIgnores(['.next/**', 'coverage/**', 'next-env.d.ts']),
]);
