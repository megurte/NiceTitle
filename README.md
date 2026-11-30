# Nice Title

Dalamud plugin for Final Fantasy XIV that colors titles on player nameplates by how rare they are.

| Tier | Owned by | Look |
|---|---|---|
| Common | 40% or more | unchanged |
| Rare | under 40% | blue |
| Epic | under 20% | purple |
| Legendary | under 4% | gold |
| Ultimate | under 1.2% | rainbow shimmer |

Ownership comes from a snapshot of [FFXIV Collect](https://ffxivcollect.com/titles) statistics baked into the plugin.
The plugin makes no network requests, and only you see the colors.

Command: `/nicetitle` opens the settings.

## Updating the data

```
python Tools/bake_titles.py --input titles.json
```

`titles.json` is the response of `https://ffxivcollect.com/api/titles` saved from a browser.
