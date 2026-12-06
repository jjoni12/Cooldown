<div align="center">

# Cooldown

**Your AI coding limits, right on the Windows 11 taskbar.**

[![Latest release](https://img.shields.io/github/v/release/jjoni12/Cooldown?label=release)](https://github.com/jjoni12/Cooldown/releases/latest)
[![Windows 11](https://img.shields.io/badge/Windows-11-0078D4)](#install)
[![License: MIT](https://img.shields.io/github/license/jjoni12/Cooldown)](LICENSE)

**English** · [한국어](README.ko.md)

</div>

Cooldown is a free, open-source Windows 11 taskbar widget that shows how much of your AI coding tools' usage limits you've used, and how long until each limit resets. It covers Claude Code, OpenAI Codex, Grok Build (formerly Cursor), GitHub Copilot, Google Antigravity, Grok and OpenCode Go.

<p align="center">
  <img src="docs/screenshot.png" alt="Cooldown on the Windows 11 taskbar, with its panel showing Claude, GPT and Cursor limits" width="600">
</p>

<p align="center">
  <a href="https://github.com/jjoni12/Cooldown/releases/latest"><b>Download Cooldown.zip</b></a> · no installer · nothing else to install
</p>

## Why Cooldown

- **In the taskbar itself** — next to the clock, not hidden in the tray's overflow menu, so your limits are always in view
- **Seven services in one place** — two bars per service: the short limit (usually 5 hours) on top, the weekly one below, with the time until each resets
- **Color at a glance** — blue, yellow from 70%, red from 90%
- **Uses the sign-ins you already have** — no account and no password; each sign-in goes only to that service's own server ([details](#privacy))
- **Small and native** — one exe of under 200 KB on .NET Framework 4.8, which comes with Windows 11
- **Fits in** — follows dark and light mode, uses the taskbar's font, and speaks 10 languages

## Install

1. Download `Cooldown.zip` from [Releases](https://github.com/jjoni12/Cooldown/releases/latest).
2. Unzip it into a folder you'll keep, such as `%LOCALAPPDATA%\Programs\Cooldown`.
3. Run `Cooldown.exe`.

> [!NOTE]
> The app isn't code-signed, so Windows may show a SmartScreen warning the first time. Choose **More info → Run anyway**.

> [!TIP]
> To have Cooldown start with Windows, open the panel's **Settings** and turn on **Start with Windows**. This adds a sign-in task to Task Scheduler. Turn it off before you delete Cooldown's folder.

To update, quit Cooldown (**Settings → Quit Cooldown**) and unzip the new version over the old one.

## Using it

<p align="center">
  <img src="docs/demo.gif" alt="Opening Cooldown's panel from the taskbar, then switching the taskbar to show usage percentages in Settings" width="600">
</p>

- Each service on the taskbar shows a logo, two bars and the time left until reset, like `5h 12m` or `1d 1h`.
- To see how much you've used instead, like `42%`, set **Settings → On the taskbar** to **Usage**.
- A limit you haven't used yet shows its length dimmed (`5h`, `7d`), since its clock hasn't started.
- Click the taskbar item to open the panel with every limit. The gear opens settings: services to show, Antigravity limit group, what the taskbar shows, refresh interval, language and start with Windows.

## Supported services

| Service | Limits shown | What you need |
|---|---|---|
| Claude | 5-hour, weekly and per-model weekly (such as Fable). Verified Ultra accounts have no 5-hour limit | Signed in to [Claude Code](https://code.claude.com) (`claude auth login`) on a paid plan; Free has no Claude Code |
| GPT (Codex) | 5-hour (none on Pro), weekly (30 days on Free), plus extra model limits and workspace credit caps | Signed in to [Codex CLI](https://github.com/openai/codex) |
| Grok Build (formerly Cursor) | Monthly on Cursor plans. Plans unified with Grok spend Grok's weekly pool, so Cursor and Grok show as one **Grok Build** item | Signed in to the Grok Build desktop app; on Cursor plans Cooldown still labels it Cursor |
| GitHub Copilot | Monthly. On plans billed in AI credits, the credits used, since GitHub's usage data doesn't include the allowance | Signed in to [GitHub CLI](https://cli.github.com) (`gh auth login`) |
| Antigravity | 5-hour and weekly; Free and Google AI Plus get weekly only | Signed in to the Antigravity CLI (`agy` 1.1.11+) |
| Grok | Weekly: the pool that Grok's apps and Grok Build share on paid Grok plans | Signed in to the Grok Build CLI (`grok login`) |
| OpenCode Go | 5-hour, weekly and monthly | [OpenCode](https://opencode.ai) with a Console sign-in or Go API key |

Cooldown shows the services it finds on your PC; turn others on or off in **Settings**. Plans and limits were last checked in December 2026; since December, ChatGPT use counts toward the same Codex limits on Plus, Pro and Business.

## Privacy

Cooldown has no account and never asks for a password. It reads the sign-in that each tool has already saved on your PC, and sends it only to that service's own server to ask for your usage. Nothing is stored, logged or sent anywhere else.

The one sign-in Cooldown writes is Claude Code's: once it has expired, Cooldown renews it the way Claude Code does and saves it back to Claude Code's own file, so both keep working.

<details>
<summary>Where each number comes from</summary>

| Service | Source |
|---|---|
| Claude | Claude Code's sign-in → `api.anthropic.com/api/oauth/usage`, the data behind Claude Code's `/usage`. An expired sign-in is renewed at `platform.claude.com/v1/oauth/token`, as Claude Code renews it |
| GPT | Codex CLI's sign-in → `chatgpt.com/backend-api/wham/usage`, as the Codex CLI asks it |
| Grok Build (Cursor) | The desktop app's saved sign-in (read-only) → `cursor.com/api/usage-summary`, as the web dashboard asks it |
| GitHub Copilot | `gh api /copilot_internal/user`; the GitHub CLI signs the request, so Cooldown never handles your GitHub token |
| Antigravity | The official `agy -p /usage` command, run at most every 2 minutes since each run starts the CLI |
| Grok | Grok Build CLI's sign-in (`~/.grok/auth.json`, read-only) → `cli-chat-proxy.grok.com/v1/billing`, as the Grok CLI asks it. The sign-in lasts about a week and only the `grok` CLI renews it |
| OpenCode Go | OpenCode's saved sign-in → `opencode.ai/zen/go/v1/usage`, as OpenCode's own client asks it |

Apart from Antigravity's command, these aren't documented public APIs, so a service may change them without notice. If one stops working, only that service shows an error.

</details>

## FAQ

**How do I see my Claude Code usage limit on Windows?**
Install Cooldown and sign in to Claude Code. The taskbar then shows the same 5-hour and weekly numbers as Claude Code's `/usage`, with the time until each resets.

**How do I know when my Codex 5-hour limit resets?**
Cooldown shows the time left on the taskbar, such as `2h 14m`. Click it to see every Codex limit with its reset time.

**Does it work with Grok Build, the app that used to be Cursor?**
Yes. Cursor became the Grok Build desktop app in November 2026, and Cooldown reads the same sign-in. On a legacy Cursor plan it shows as **Cursor**, with its own monthly limit, and the Grok Build CLI (`grok`) shows separately as **Grok**. Once the plan is unified with Grok, both spend one weekly pool, so Cooldown shows them as a single **Grok Build** item.

**Why is there no 5-hour bar for my account?**
Some plans have no 5-hour limit: verified Claude Ultra, ChatGPT Pro in Codex, and Antigravity's Free and Google AI Plus plans. Cooldown shows only the limits the service reports.

**Is it safe? Does it send my sign-in anywhere?**
Only to the service it belongs to, to ask for your usage. Cooldown has no server of its own; see [Privacy](#privacy).

**A service says "Sign in to …".**
Sign in to that tool's app or CLI; Cooldown picks it up at the next refresh.

**Does it work on Windows 10?**
It hasn't been tested there.

**How does it get into the taskbar?**
Windows has no official way to add items to the taskbar, so Cooldown attaches itself to it. A major Windows update could change how that behaves.

## Customize

### Languages

English, 한국어, 日本語, 简体中文, 繁體中文, Español, Português (Brasil), Deutsch, Français and Русский are built in. Cooldown follows your Windows display language; choose another in **Settings → Language**.

To add a language, copy [`en.json`](src/Cooldown/Assets/lang/en.json), translate the values (including `LanguageName`), and save it as `%APPDATA%\Cooldown\lang\<code>.json` — for example `it.json`. It then appears in the language list. Pull requests that add languages are welcome.

### Your own services

Any tool can be added without changing Cooldown: point it at a command that prints its limits as JSON. See [`examples/`](examples/) for a working sample and the format.

<details>
<summary>Format</summary>

List the service in `%APPDATA%\Cooldown\services.json` and restart Cooldown:

```json
[
  {
    "id": "my-service",
    "name": "My Service",
    "command": "powershell.exe",
    "arguments": "-NoProfile -ExecutionPolicy Bypass -File \"%USERPROFILE%\\Cooldown\\my-service.ps1\"",
    "timeoutSeconds": 30
  }
]
```

The command prints:

```json
{
  "windows": [
    { "lengthSeconds": 18000,  "usedPercent": 42, "resetsAt": "2026-11-01T12:00:00Z" },
    { "lengthSeconds": 604800, "usedPercent": 12, "resetsAt": 1793534400 }
  ]
}
```

`resetsAt` can be an ISO-8601 time or Unix seconds. To show an error instead, print `{ "error": "Please sign in" }`. Add a single-color logo as `%APPDATA%\Cooldown\logos\<id>.svg`.

</details>

### Logos

Put a single-color SVG named after the service (`claude.svg`, `gpt.svg`, …) in `%APPDATA%\Cooldown\logos\` to replace its logo.

## Build from source

With the [.NET SDK](https://dotnet.microsoft.com/download) installed:

```
dotnet build src/Cooldown -c Release
```

Set the environment variable `COOLDOWN_DEMO=1` to run it with sample numbers instead of your accounts. The app is written in C# / WPF. To add a built-in service, implement `IUsageProvider` in `src/Cooldown/Providers/`, add its logo to `Assets/logos/`, and list it in `ProviderRegistry.cs`.

## License

[MIT](LICENSE). Claude, GPT, Codex, Cursor, Grok Build, GitHub Copilot, Antigravity, Gemini, Grok and OpenCode are trademarks of their respective owners; logos come from [LobeHub Icons](https://github.com/lobehub/lobe-icons) and are used only to identify each service. Cooldown isn't affiliated with any of them.
