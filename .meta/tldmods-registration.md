# TLD mod-list registration

SurvivalBody's version-2 author manifest is [tldmods.json](tldmods.json).
Its public URL is:

```text
https://raw.githubusercontent.com/mireksson/games.tld-survivalbody/main/.meta/tldmods.json
```

The manifest describes the published binary ZIP, dependencies, screenshot, tested
versions, beta status and known limitations. It does not enable automatic updating.
`gameversion` is left empty: the listing makes no claim that a particular DLC is
required. The recorded test environment is Windows x64 Survival Mode.

## Registration status

Submitted on 12 December 2026:
[PR #7 — Add SurvivalBody author manifest](https://github.com/TLD-Mods/ModLists/pull/7).
At the last check, the PR was open and had not been merged. Do not create a
duplicate submission. The manifest is already published on SurvivalBody's `main`.

The registration branch adds only our manifest URL to the active `lists` array in
`TLD-Mods/ModLists`'s `SiteData.json`. It does not copy our binaries or source into
the catalog repository.

1. Follow PR #7 for maintainer feedback. Registration changes belong on
   `mireksson/ModLists:add-survivalbody`; changes there update the existing PR.
2. Maintain our release metadata in this repository's `.meta/tldmods.json` and
   publish it on `main`. The PR registers that stable public URL.
3. After acceptance, verify that SurvivalBody appears on [tldmods.net](https://tldmods.net/),
   that the download works, and that both dependencies are shown. An open or merged
   PR alone does not establish that the live website has refreshed.

The source repository, binary release and author manifest are maintained by
`mireksson`. The separate `TLD-Mods/ModLists` maintainers control catalog inclusion
and may request changes or prefer a Discord submission.
The site links its [modding Discord](https://tldmods.net/) in its navigation.

### Submitted pull request title

```text
Add SurvivalBody author manifest
```

### Submitted pull request description

```markdown
Registers mireksson's SurvivalBody version-2 author manifest in the active list sources.

- Manifest: https://raw.githubusercontent.com/mireksson/games.tld-survivalbody/main/.meta/tldmods.json
- Source and documentation: https://github.com/mireksson/games.tld-survivalbody
- Release: https://github.com/mireksson/games.tld-survivalbody/releases/tag/v0.9.261212
- Binary ZIP: https://github.com/mireksson/games.tld-survivalbody/releases/download/v0.9.261212/SurvivalBody-0.9.261212.zip
- Dependencies: ModSettings and ModData
- Tested environment: Windows x64 Survival, TLD 2.61, MelonLoader 0.7.2, ModSettings 2.2.6, ModData 1.6.5

SurvivalBody provides a simplified body energy and warmth simulation: separate fullness and stored energy, body-weight change, configurable food/activity calories, cold thermogenesis, travois expenditure, retained activity warmth and HUD information.

This is the first public preview, marked beta. It has not been fully tested or tuned for extended gameplay. The manifest records known limitations: sleep/task previews omit additional cold-thermogenesis expenditure, walking warmth/cold compensation need further calibration, and cooking-menu prefab previews may show native calories. Compatibility with other hunger/calorie/temperature overhauls is unverified. Automatic updating is disabled.

Validation: JSON structure matches current version-2 entries; category and dependency identifiers exist in the live catalog; release asset and screenshot URLs were checked. The registration changes only SiteData.json by adding the manifest URL.
```

## Publish later versions

1. Build and verify the new release. Publish its version tag and binary asset.
2. Update `.meta/tldmods.json`: version, updated date, explicit release-asset URL,
   release notes, tested versions, beta state and any known issues.
3. Keep the original `released` date and the manifest's `name` (`SurvivalBody`)
   stable. Its name matches the MelonLoader mod identity.
4. Validate the JSON and its public links, then publish the manifest update on
   `main`. The registered manifest URL stays the same.
5. Verify the refreshed entry on tldmods.net. If it does not refresh, ask the
   maintainers rather than submitting duplicate registrations.

Keep version-specific download URLs while publishing pre-releases. GitHub's
latest-release endpoint excludes pre-releases. Enabling updater support later
requires verifying the updater's packaging and installation behavior first.
