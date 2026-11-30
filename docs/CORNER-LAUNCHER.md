# Corner launcher (0.20.0 preview)

Open **Settings → Corner launcher** to enable a small FishTank icon above the taskbar. It is off by default. Clicking it follows FishTank's existing restore path, including its app-lock/authentication checks. It does not grant access to a locked app or change Windows protection. It remains available while minimized or parked in the tray; normal FishTank exit also disposes the launcher.

The icon uses the current app artwork, measures 40 logical pixels and scales with Windows display settings. It occupies its own corner slot alongside Aquarium, FishBowl and FishNet. Preferences are stored separately in the local FishTank profile as `corner-launcher.json`. Saves are atomic and refuse a conflicting revision. Unsupported/corrupt settings remain untouched, with editing disabled. Aquarium is not required.

The launcher is excluded from FishTank's ordinary dialog checks, so enabling it does not prevent tray parking or explicit tray exit. Existing close confirmations and live-alert behavior remain authoritative. Native authentication, tray lifetime, accessibility and monitor/DPI acceptance remain required before release.
