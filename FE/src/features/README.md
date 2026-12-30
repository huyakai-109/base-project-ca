# Features

One folder per feature: `src/features/<feature>/{components,hooks,utils}`, plus its API
calls in `src/api/<feature>.ts`.

- A feature imports from `shared/` and `api/`, never from `app/` or another feature
  (oxlint `no-restricted-imports`). Code two features need moves to `shared/`.
- Server state goes through TanStack Query hooks in the feature's `hooks/`.
- The feature exports its pages; `src/app/router.tsx` composes them.
