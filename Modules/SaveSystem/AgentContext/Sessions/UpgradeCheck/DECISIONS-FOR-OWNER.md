
## Gap 2 (builder)
- No step from 1 exists today, so every v1-shaped file at a v2 path now logs an error and is kept untouched instead of
  loading empty. Reused the existing "missing step" error path; no new message.

## Gap 1 (build)
- The "was upgraded" flag lives in `SaveFileStore` as a set of keys, cleared on any successful write of that key,
  not as a new out parameter on `TryRead` (that would change four public overloads).
- An upgraded file is written by the next Save of any kind, not at load time, so loading never writes.
