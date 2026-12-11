# Child Lock

## RIP NIghtmare Eclipse 
I was working on this project at the time Nightmare Eclipse passed away. This repo is dedicated to him. RIP Nightmare, you are an eternal legend, and will be missed by many.

A lightweight Windows system tray utility that blocks system-wide keyboard and mouse input while keeping your screen visible—ideal for letting children watch videos, preventing pet keyboard walks, or cleaning your peripherals without pausing playback or locking Windows.

## Features

### System-Wide Input Locking
- **Global Low-Level Hooks**: Blocks all keyboard and mouse activity (movement, clicks, scroll, and extra mouse buttons) across standard and elevated windows using Windows low-level hooks (`WH_KEYBOARD_LL` and `WH_MOUSE_LL`).
- **No Stuck Keys or Drags**: Allows release (`KEYUP` / button-up) events for keys or mouse buttons that were already physically held when Child Lock was activated, preventing stuck inputs after unlocking.
- **Single-Instance Enforcement**: Uses a global system mutex so only one instance runs in the system tray at a time.

### Flexible Lock & Unlock Triggers
- **Two Trigger Modes**:
  - **Key Combo (Simultaneous)**: Combine any modifiers (`Ctrl`, `Alt`, `Shift`, `Win`) with a trigger key.
  - **Key Sequence (Pressed in Order)**: Define a rolling sequence of 1–16 keys with a configurable inter-key timeout (`1.0` to `15.0` seconds, default `3.5s`). Sequences match regardless of prior random keystrokes.
- **Automatic Opposite-Mode Fallback Unlock**: Optionally configure a secondary fallback unlock trigger that is automatically set to the opposite mode of your primary unlock trigger (e.g., a key sequence fallback when using a key combo primary, or vice versa).
- **Optional Global Lock Trigger**: Activate Child Lock with a global keyboard trigger or exclusively from the system tray menu.
- **Live Trigger Recorder**: Record combos and sequences directly inside the Settings dialog without triggering lock state while configuring.

### Cursor Hiding & Visual Feedback
- **System-Wide Cursor Hiding**: Replaces standard Windows system cursors with transparent cursors and uses a click-through cursor shield so custom app cursors are hidden immediately while locked.
- **Guaranteed Cursor Restoration**: Automatically restores system cursors on unlock, app exit, process exit, and Windows session shutdown/sign-out.
- **Floating Status Overlay**: Optional non-intrusive, click-through, topmost status badge (`Child Lock Active • Unlock: ...`) centered at the top of the primary monitor.
- **Dynamic Tray Icon & Notifications**: System tray padlock icon switches between unlocked (blue open padlock) and locked (red closed padlock), with optional tray balloon notifications.
- **Dark-Mode Native UI**: Built with dark mode support, Per-Monitor V2 high-DPI scaling, custom dark tray menus, and dark-themed dialogs.

## Default Shortcuts

| Action | Mode | Default Trigger |
| :--- | :--- | :--- |
| **Activate Child Lock** | Key Combo | `Ctrl + Alt + L` *(or tray menu)* |
| **Primary Unlock** | Key Combo | `Ctrl + Alt + U` |
| **Fallback Unlock** | Key Sequence | `U → N → L → O → C → K` *(3.5s between keys)* |
| **OS Emergency Escape** | Windows Built-in | `Ctrl + Alt + Del` |

## Requirements

- **OS**: Windows 10 or Windows 11
- **Privileges**: Administrator privileges (required by Windows for global low-level input hooks to block input across elevated/admin windows)
- **Runtime (to run)**: .NET 10 Windows Desktop Runtime *(unless using a self-contained build)*
- **Build Tools (to build from source)**:
  - **Visual Studio 2026** (with the **.NET desktop development** workload installed)
  - **.NET 10 SDK**

## Getting Started

### Running from Releases
1. Download the latest release from the **Releases** page.
2. Extract the archive and run `ChildLock.exe` **as Administrator**.
3. Look for the blue padlock icon in your Windows system tray.

### Building from Source

#### Option 1: Build with Visual Studio 2026 (IDE)
1. Clone the repository:
   ~~~powershell
   git clone https://github.com/codeon314/ChildLock.git
   ~~~
2. Launch **Visual Studio 2026** **as Administrator** *(required if you plan to run or debug the app directly from the IDE)*.
3. Open the solution (`ChildLock.sln` / `ChildLock.slnx`) or open `ChildLock\ChildLock.csproj`.
4. In the top toolbar, select your target build configuration (**Debug** or **Release**).
5. Build the project via **Build → Build Solution** (`Ctrl + Shift + B`).
6. Press **F5** to launch with the debugger attached, or **Ctrl + F5** to run without debugging.

#### Option 2: Standard CLI Build (.NET 10 SDK)
Ensure the **.NET 10 SDK** is installed, then run the following commands from a terminal:

~~~powershell
git clone https://github.com/codeon314/ChildLock.git
cd ChildLock
dotnet restore
dotnet build -c Release
~~~

To publish a release output folder:

~~~powershell
dotnet publish ChildLock -c Release -o ./publish
~~~

Run the compiled `ChildLock.exe` from the output directory (e.g., `ChildLock\bin\Release\net10.0-windows\ChildLock.exe` or `.\publish\ChildLock.exe`) **as Administrator**.

## Usage & Configuration

- **Lock Now**: Press your configured Lock trigger (default `Ctrl + Alt + L`) or right-click the tray icon and select **Enable Child Lock Now**.
- **Unlock**: Press your Primary Unlock trigger (default `Ctrl + Alt + U`) or your Fallback Unlock trigger (default typing `UNLOCK`).
- **Open Settings**: Double-click the tray icon (while unlocked) or right-click the tray icon and select **Settings...**.
- **Reset Defaults**: Click **Reset Defaults** in Settings at any time to restore all built-in triggers and visual options.

### Settings Storage
Settings are automatically saved as JSON to:
~~~text
%AppData%\ChildLock\settings.json
~~~

If the configuration file is missing or corrupted, Child Lock safely falls back to valid defaults so you can never be locked out due to a bad config.

## Safety & Emergency Escape

- **`Ctrl + Alt + Del` Always Works**: Windows does not allow applications to block `Ctrl + Alt + Del`. Pressing it always switches to the Windows Secure Desktop as an OS-level emergency escape.
- **Modifier State Reconciliation**: Modifier key states are reconciled after Secure Desktop / UAC transitions and stale swallowed modifiers expire automatically while locked.
- **Clean Exit**: Exiting Child Lock from the tray menu always releases input locks and restores system cursors.

## Project Structure

| Path | Responsibility |
| :--- | :--- |
| `ChildLock/Program.cs` | Entry point, dark/DPI initialization, single-instance mutex, and admin check |
| `ChildLock/TrayApplicationContext.cs` | System tray icon, dark context menu, lock/unlock orchestration |
| `ChildLock/Services/InputHookManager.cs` | Global `WH_KEYBOARD_LL` & `WH_MOUSE_LL` hooks, combo/sequence matching, key capture |
| `ChildLock/Services/SystemCursorHider.cs` | System cursor hiding/restoration and `CursorShieldForm` |
| `ChildLock/Services/SettingsService.cs` | JSON load/save and validation for `%AppData%\ChildLock\settings.json` |
| `ChildLock/Services/TrayIconFactory.cs` | Runtime padlock icon rendering and multi-size `.ico` export |
| `ChildLock/Models/AppSettings.cs` | Settings and `TriggerDefinition` models and formatting helpers |
| `ChildLock/UI/SettingsForm.cs` | Trigger and feedback configuration window |
| `ChildLock/UI/TriggerEditorControl.cs` | Reusable combo/sequence trigger recorder control |
| `ChildLock/UI/LockOverlayForm.cs` | Click-through topmost floating status badge |
| `ChildLock/Utils/DarkMessageBox.cs` | Dark-themed native-style dialog helper |
| `ChildLock/Utils/ReThemer.cs` | Win32 DWM/UxTheme dark styling helpers |