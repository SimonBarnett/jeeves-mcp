# Jeeves butler icon path (FR #28)

Tray, Start Menu shortcuts, and bob MSI vendor gates take the icon from the
**embedded** `jeeves-butler.ico` inside `JeevesAgent.exe` (not a loose `.ico`
beside the release). Canonical artwork: `launcher/jeeves-butler.ico` (same bytes
as `docs/mocks/jeeves-butler.ico`).

`launcher/JeevesAgent.csproj` sets `ApplicationIcon` to `jeeves-butler.ico` in
that folder. Do not add a second artwork file.

`ConsoleBranding` sets the console taskbar icon (`WM_SETICON` / `ICON_BIG`)
and the title-bar icon (`ICON_SMALL`) from the icon embedded in
`JeevesAgent.exe`. A loose `jeeves-butler.ico` beside the exe is only a
fallback when the binary has no embedded icon.