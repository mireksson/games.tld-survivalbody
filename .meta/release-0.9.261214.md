# Release preparation — 0.9.261214

Prepared version: **0.9.261214**, dated **14 December 2026**.
Git tag to create: `v0.9.261214`.
Release asset: `SurvivalBody-0.9.261214.zip`.

## Publication

Release page: https://github.com/mireksson/games.tld-survivalbody/releases/tag/v0.9.261214

The checklist below records the publication procedure. Git tags and GitHub Releases
are the authoritative publication record.

## Release description

SurvivalBody — Simplified body energy and warmth simulation for The Long Dark.

- Configurable Overeating fullness/weight ratio, default 33%, and Fullness
  depletion multiplier, default 1.00x.
- Food condition scales usable energy when consumed, with a 10% minimum;
  fullness and symmetric fat-and-associated-water weight conversion stay separate.
- Effort warmth includes running, climbing, towing and other physical work.
- Embedded settings and per-save support; no standalone ModSettings or ModData
  dependency. Settings are available under Options > SurvivalBody.
- Fixed repeated food-calorie conversion during saving, which could produce
  extremely long fish/meat cooking times.
- Tighter HUD spacing, responsive settings descriptions, corrected loader
  version metadata and a new screenshot from the running game.

Tested baseline: Windows x64, TLD 2.61, MelonLoader 0.7.2.
This remains an early 0.9 release. Long-play balance and the latest food-condition
rule require broader live testing. See README version history for validation
limits and known behavior.

## Publication order

1. Review the intended changes on local dev. Build the Release configuration and
   verify the resulting assembly version and package contents.
2. Prepare a clean public main commit following this repository's branch policy.
   Do not publish the private dev branch or force-push public history.
3. Create tag v0.9.261214 on that commit. Publish the matching GitHub Release and
   upload SurvivalBody-0.9.261214.zip. The date-based version is intentionally set
   to 14 December; do not silently relabel it to the preparation date.
4. Verify the exact version-specific release and ZIP URLs in README and the
   manifest. The ZIP must contain SurvivalBody.dll, LICENSE,
   THIRD_PARTY_NOTICES.md and survivalbody-gameplay-hud.png; do not bundle game,
   MelonLoader, standalone dependency DLLs or user settings/save data.
5. Publish the updated main documentation and author manifest only once their
   matching asset exists. The original mod-list released date stays 2026-12-12;
   updated becomes 2026-12-14. Keep beta true until longer testing justifies a
   different status.
6. Deploy the prepared JustBlogs article and image after download verification.
   Its existing publication date and URL stay unchanged.
