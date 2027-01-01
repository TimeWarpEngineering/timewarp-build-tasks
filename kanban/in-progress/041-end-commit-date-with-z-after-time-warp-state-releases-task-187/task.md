# End CommitDate with Z after TimeWarp.State releases task 187

## Description

Wait for a TimeWarp.State release containing task 187 so its version dialog reads UTC correctly. Then mark the UTC commit timestamp explicitly.

## Checklist

- [ ] Verify the release includes timewarp-state task 187. Append a literal Z to GitMetadataTask.CommitDate and update its documentation.
- [ ] Update fixture expectations to 2020-01-02T03:04:05Z and verify failures still leave both outputs empty.

## Session

- Created: 3248490 (2026-12-25)

## Notes

Deferred from task 037. See task 030, RR-package-04.
