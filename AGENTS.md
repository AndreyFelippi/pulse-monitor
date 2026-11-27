# Pulse project workflow

The canonical public repository is https://github.com/AndreyFelippi/pulse-monitor. Source is in `Pulse/source/Pulse.cs`; build with `Pulse/source/build.ps1` after closing the target executable. Keep the transparent native taskbar controls, low sensor polling rate, stable z-order and existing click/close behavior intact.

For an authorized application update, compile and version the executable together with the source and regenerate the public `Pulse.zip` using `Pulse/source/package.ps1`. Run checks appropriate to the change. Do not commit preferences, logs, diagnostic snapshots, temporary executables, credentials or machine-specific data. The distribution package is named `Pulse.zip`; do not publish a new package named `Pulse-backup.zip`.

On the original development PC, the installed copy is in `../Pulse` relative to the canonical checkout and starts through the existing `\Pulse\Monitor da barra` task. Updating the repository alone does not replace the running executable. Preserve user preferences when deploying a tested build and restart through that task. On other PCs, discover the actual installation instead of assuming this layout.

For requested GitHub updates, inspect the diff and include only Pulse changes. Commit and push normally to `AndreyFelippi/pulse-monitor`; never force-push or overwrite remote history. Use the repository-local GitHub noreply author identity for AndreyFelippi. The original project history is preserved in the public repository; its former remote remains only as a local reference.
