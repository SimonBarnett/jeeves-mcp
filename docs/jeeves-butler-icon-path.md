# Jeeves butler icon path (FR #28)

Tray, Start Menu shortcuts, and bob MSI vendor gates take the icon from the
**embedded** `jeeves-butler.ico` inside `JeevesAgent.exe` (not a loose `.ico`
beside the release). Canonical artwork: `launcher/jeeves-butler.ico` (same bytes
as `docs/mocks/jeeves-butler.ico`).

`launcher/JeevesAgent.csproj` sets `ApplicationIcon` to `jeeves-butler.ico` in
that folder. Do not add a second artwork file.

Optional: `jeeves-butler.ico` beside the exe still sets the console window icon
via `ConsoleBranding`; the release asset does not require shipping that sidecar.