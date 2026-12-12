# Cooldown — Agent Notes

Windows 11 taskbar widget showing AI coding tool usage limits (`src/Cooldown/`, C# / WPF on .NET Framework 4.8).

## Build and Development

- Build: `dotnet build src/Cooldown -c Release`
- Demo mode (sample numbers without touching real local accounts): set `COOLDOWN_DEMO=1`.
- Adding a built-in service: implement `IUsageProvider` in `src/Cooldown/Providers/`, add a single-color SVG in `src/Cooldown/Assets/logos/`, and register it in `src/Cooldown/Providers/ProviderRegistry.cs`.
- Keep changes lean and native (.NET Framework 4.8, small single executable footprint).

## Privacy Invariant

- Never store, log, or send user credentials anywhere other than each service's own endpoint.
- Read existing local CLI sign-ins only; the sole credential write allowed is refreshing an expired Claude Code token back to Claude Code's own credentials file.

## Conventions

- Write every user-facing reply and summary in Korean; keep code, commit messages, and English documentation in English.
- Never add `Co-Authored-By:` AI trailers to commits or AI-generated footers to PR descriptions. Commit solely under the repository's configured git author identity.
- On Windows, delete user files/folders via the Recycle Bin rather than permanent removal (tracked `git rm` and self-created temporary files are exempt).
