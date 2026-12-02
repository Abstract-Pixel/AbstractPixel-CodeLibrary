
## Gap 2 (builder)
- No step from 1 exists today, so every v1-shaped file at a v2 path now logs an error and is kept untouched instead of
  loading empty. Reused the existing "missing step" error path; no new message.
