# Analytics Reporting .NET Upskill Notes

## Core patterns

- Store report definitions as validated data, not arbitrary SQL.
- Limit filter ranges and export sizes.
- Put CSV/PDF exports on a background queue.
- Enforce report ownership and visibility on both query and export.

## Production checklist

- Add materialized aggregate tables or views.
- Add queued export worker and output storage.
- Escape CSV formula cells.
- Add schedule timezone and recipient permission checks.

## Interview prompts

- Why should exports be asynchronous?
- How do you prevent arbitrary query execution?
- How would you speed up a dashboard over millions of rows?
