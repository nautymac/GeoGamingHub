# Bundled fixes made for the hub — reference copies

The hub reads its shipped fixes from `Packages\Fixes\<exe file name>\` in the release package (see
`Packages\Fixes\README.md` there). `Packages/` is not in this repository, so the fixes made for the hub itself are
kept here as reference copies, in the same layout. Copy a folder to `Packages\Fixes\` of the package to ship it.
Community fixes (STAR WARS Battlefront II) are not copied here: they stay in the release package, as distributed.

| Game | Folder | What it fixes |
| --- | --- | --- |
| Red Faction Guerrilla Re-Mars-tered | `rfg.exe` | Sun and cloud shadows in one eye only: the shadow-mask shaders rebuild positions from depth in mono (see `rfg.exe/CREDITS.txt`) |
