---
version: "0.1.2"
level: copilot
processes:
  design: pair
  implementation: copilot
  testing: assist
  documentation: copilot
  deployment: assist
---

This format is based on [AI-DECLARATION.md](https://ai-declaration.md/en/0.1.2).

## Notes

- The idea, rarity tiers, thresholds, colors and settings behavior were decided by the author.
- The code was written with Claude Code from the author's prompts, following the architecture of the author's WhichMount plugin and the DalamudInjector library.
- The nameplate anti-flash workaround follows the approach used by Honorific.
- Testing was done in game by the author; AI read the Dalamud logs to find the causes of blinking.
- The data bake script was written with AI; the ownership data comes from FFXIV Collect.
- README and plugin manifest texts were drafted with AI and edited by the author.
