# Pulse project workflow

This repository is the canonical editable copy of Pulse. Source is in `Pulse/source/Pulse.cs`; build with `Pulse/source/build.ps1` after closing the target executable. Keep the transparent native taskbar control, low sensor polling rate, stable z-order and existing click/close behavior intact.

For an authorized application update, compile the executable and recreate the root `Pulse-backup.zip` containing the entire `Pulse` folder, including source, DLLs, licenses and restore scripts. Exclude preferences, logs, diagnostic snapshots, temporary executables and Git metadata. The archive must restore independently of this PC's username and directory.

The installed copy on this computer is in `../Pulse`, relative to this repository directory. Its startup task points to that installed copy. Updating this repository alone does not replace the running executable. Preserve the user's preferences when deploying a tested build there, and restart via the existing `\Pulse\Monitor da barra` scheduled task.

When the user requests a GitHub update, inspect the diff and include only Pulse changes. Commit and push normally; never force-push or overwrite remote history. Keep secrets and machine diagnostics out of commits. Use the repository-local noreply author identity already configured.
