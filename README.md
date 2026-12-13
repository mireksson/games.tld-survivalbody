# SurvivalBody

*Simplified body energy and warmth simulation*

Version **0.9.261214** · 14 December 2026

Author and maintainer: **Mirek Marcinkowski (mireksson)**. SurvivalBody's original contributions are
copyright © 2026 Mirek Marcinkowski; inherited code retains its original attribution.
See [LICENSE](LICENSE), [third-party notices](THIRD_PARTY_NOTICES.md) and the
[contribution policy](CONTRIBUTING.md).

This early version has not yet been fully tested or tuned for extended gameplay.
Future versions will likely include balance, performance and simulation adjustments
as longer playthroughs reveal where they are needed.

I've spent several thousand hours in The Long Dark, and I love the game. But its
food and energy systems have always felt like an area where the developers missed
the mark. I'm happy for difficulties such as Pilgrim and Voyageur to make the outside
world more forgiving or more demanding, but I believe the body's basic food and
energy rules should stay the same across every difficulty. SurvivalBody grew out
of that belief.

SurvivalBody connects food intake, fullness, stored energy and body-weight change
through a simplified energy-balance model. Calorie expenditure depends on body mass
and activity, with additional costs for pulling a loaded travois and producing heat
in the cold. Activity also generates warmth that builds and fades over time, with
retention influenced by clothing insulation and its condition, including wetness.

The aim is believable survival gameplay, with deliberate physiological simplifications:
condition-adjusted food energy immediately changes the body deposit and modeled tissue weight, while
fullness falls with energy expenditure. Digestion, appetite and tissue turnover are
not modeled separately. SurvivalBody was inspired by
[Hunger Revamped](https://github.com/zeobviouslyfakeacc/HungerRevamped) by
zeobviouslyfakeacc, whose source code served as the reference implementation.

![SurvivalBody outside Quonset with body weight change, temperature readings and the orange fullness overlay visible on the gameplay HUD](Images/survivalbody-gameplay-hud.png)

*Captured in-game outside Quonset: body weight change +0.7 kg, air temperature −15.2°C, windchill −6.6°C, body warmth modifier +0.8°C and feels like 13.6°C.*

## Download and installation

**Latest version: 0.9.261214** — [Download ZIP](https://github.com/mireksson/games.tld-survivalbody/releases/download/v0.9.261214/SurvivalBody-0.9.261214.zip)

For older versions, release notes and version-specific requirements, see the
[release downloads table](#version-history) below.

Each binary ZIP includes `SurvivalBody.dll`, license notices and the gameplay
screenshot. GitHub's automatic source archives are for developers.

Settings and save support are embedded in `SurvivalBody.dll`. Separate
`ModSettings.dll` and `ModData.dll` files are not required. When upgrading from
0.9.261212, follow the [upgrade instructions](DEPENDENCIES.md#upgrading-from-the-external-dependencies).
Keep shared dependency DLLs installed if other mods need them.

Tested with **Windows x64, The Long Dark 2.61 and MelonLoader 0.7.2**.

1. Install MelonLoader using the
   [dependency downloads and installation guide](DEPENDENCIES.md#playing-the-mod).
2. With the game closed, extract the release ZIP and copy `SurvivalBody.dll` into
   `<game>/Mods/`. Keep `LICENSE` and `THIRD_PARTY_NOTICES.md` with the installation.
3. Launch the game and open **Options > SurvivalBody**.

The JSON configuration files are created automatically on first launch.
Players do not need the source code, a .NET SDK, or the `.external` build folder.

## Contents

- [Version history](#version-history)
- [Body reserves and hunger](#body-reserves-and-hunger)
- [Body weight](#body-weight)
- [Activity calorie expenditure](#activity-calorie-expenditure)
- [Cold thermogenesis](#cold-thermogenesis)
- [Travois expenditure](#travois-expenditure)
- [Food energy](#food-energy)
- [Body thermoregulation](#body-thermoregulation)
- [Information displays](#information-displays)
- [Saved state and configuration](#saved-state-and-configuration)
- [Possible enhancements](#possible-enhancements-for-the-next-version)
- [Installation and build](#installation-and-build)
- [Source architecture](#source-architecture)

Each system below states its relationship to the game:

- **Simulation: overridden** — SurvivalBody replaces the specified game calculation while enabled.
- **Simulation: complemented** — SurvivalBody adds state or behavior alongside the game.

The settings menu is grouped under **BODY & FOOD**, **INFORMATION DISPLAY**,
**CALORIE EXPENDITURE** and **BODY THERMOREGULATION**. Activity rates are specified
at 75 kg; the walking/effort warmth sliders remain the final two options.

## Version history

Choose **Download ZIP** to install a version, or **Release page** for its GitHub
release notes and assets. Installation instructions above apply to the latest
version; older versions have the requirements listed here.

| Version | Date | Binary download | GitHub release | Requirements |
| --- | --- | --- | --- | --- |
| **0.9.261214 · latest** | 14 Dec 2026 | [Download ZIP](https://github.com/mireksson/games.tld-survivalbody/releases/download/v0.9.261214/SurvivalBody-0.9.261214.zip) | [Release page](https://github.com/mireksson/games.tld-survivalbody/releases/tag/v0.9.261214) | TLD 2.61, MelonLoader 0.7.2. Settings and save support included. |
| 0.9.261212 | 12 Dec 2026 | [Download ZIP](https://github.com/mireksson/games.tld-survivalbody/releases/download/v0.9.261212/SurvivalBody-0.9.261212.zip) | [Release page](https://github.com/mireksson/games.tld-survivalbody/releases/tag/v0.9.261212) | TLD 2.61, MelonLoader 0.7.2, ModSettings 2.2.6 and ModData 1.6.5. |

[Browse all GitHub releases](https://github.com/mireksson/games.tld-survivalbody/releases).

### 0.9.261214 — 14 December 2026

Changes since the first SurvivalBody release, Git tag `v0.9.261212`.

#### Engine changes

- **Overeating fullness/weight ratio:** added a 0–100% setting, default **33%**.
  The initial version credited all food equally toward fullness. Now only the
  portion above normal fullness receives the selected credit. Every usable food
  calorie still enters the body deposit and affects weight independently of this
  setting; the ratio does not divide calories between fullness and fat.
  The white/orange meter still represents 2,500 normal plus 1,250 extra fullness
  units and displays 100–200% across its orange range. At 33%, filling that extra
  range takes approximately 3,788 food kcal, before allowing for expenditure.
- **Fullness depletion multiplier:** added **0.75–1.25x**, default **1.00x**.
  This controls how quickly expenditure makes room for another meal, including
  during sleep and accelerated tasks. Spending 300 kcal removes 225–375 fullness
  units across the range, while body reserves always lose exactly 300 kcal.
- **Food condition at consumption:** usable energy is now multiplied by food
  condition, with a **10% minimum**. A consumed 1,000-kcal portion at 50% condition
  credits 500 kcal to reserves. Physical fullness uses the undiscounted food
  amount, with the overeating ratio applied where appropriate. This rule also
  applies when Realistic food calories is disabled; it does not rewrite item
  calorie fields, weight or cooking properties.
- **Effort warmth:** renamed Running warmth multiplier to **Effort warmth
  multiplier** and explicitly classified climbing and towing as effort, even when
  native movement also reports walking. Walking remains 0.25x by default; effort
  remains 2.00x. These sliders affect warmth, not the activity calorie bill.
  The old Running setting name is not migrated.
- **Food save/cooking fix:** both gear-level and food-component serialization
  now save native calorie units and restore mapped values afterward. Repeated
  conversion previously inflated fish calories and produced cooking times of
  hundreds of days. A narrowly matched repair handles recognizable whole-food
  corruption from that conversion; it does not attempt to reconstruct arbitrary
  damaged partial portions or undo energy already consumed.

#### Integration and display

- Embedded settings and save support replaces separate ModSettings and ModData
  DLL requirements. The menu is now **Options > SurvivalBody**. Existing private
  save state takes precedence; otherwise SurvivalBody's entry can be imported
  from an older ModData save without changing other mods' entries. See the
  [upgrade instructions](DEPENDENCIES.md#upgrading-from-the-external-dependencies).
- Settings descriptions adapt to available screen width, with the scrollbar next
  to the controls. The ultrawide layout was checked in-game; narrower aspect
  ratios still need visual testing.
- Tightened gameplay HUD label/value spacing, aligned temperature icons, and
  refreshed the main screenshot from the current running game session.
- Generated MelonLoader metadata now uses the project version, correcting the
  startup console's former `0.1.0` version display.

Targeted checks cover overeating, interrupted intake, condition-adjusted energy,
reversible tissue-weight changes and food serialization across 20 reload cycles.
The cooking fix was reported working in-game. The latest condition-based energy
rule and balance settings still need broader live and long-play verification.

### 0.9.261212 — 12 December 2026 (initial release)

Established the separate fullness, body-energy and retained-warmth simulations;
the normal white circle and orange overeating overlay; per-food JSON calories;
body-mass-scaled activity expenditure; travois work and cold thermogenesis; and
clothing-dependent warmth retention with per-save persistence.

The **75 kg starting body**, **120,000 kcal starting reserves** and symmetric
**8,178 kcal/kg fat-and-associated-water conversion** were already present. They
remain unchanged: every usable calorie gained or spent changes modeled tissue
weight through the same calculation in opposite directions. These are retained
features, rather than new additions in 0.9.261214.

## Body reserves and hunger

**Simulation: overridden**

Eating 800 kcal of 100%-condition food immediately credits **800 kcal to the body deposit**. Below normal
fullness it also adds **800 fullness units**; only the portion eaten above normal
fullness receives the configured **Overeating fullness/weight ratio** credit
(default **33%**). For example, an extra 1,000 kcal adds 1,000 kcal to the deposit
at 100% condition but only 330 fullness units. A portion that crosses normal
fullness receives full credit below the boundary and the selected credit above it.
At the default fullness depletion multiplier of **1.00x**, spending
300 kcal removes **300 from each**. The multiplier adjusts fullness depletion only:
at **1.25x**, the same expenditure removes **375 fullness units**, while reserves
still lose **300 kcal**. At **0.75x**, fullness falls by **225 units**.
Fullness is a parallel
indicator, not a second energy store: weight uses the deposit only. Fullness stops
at zero; activity continues drawing from the deposit. There is no timed fullness
drain and no delayed transfer between pools. Starvation damage begins only when
expenditure cannot be funded by the body deposit, even if the stomach feels full.

Normal fullness is **2,500 satisfaction units**, reached by eating 2,500 kcal from
empty without expenditure, and shown as a **full white hunger circle**.
A meal begun below normal fullness stops there. Choose Eat again to take a second
helping with up to approximately **3,788 additional food kcal** at the default 33%
ratio (ignoring expenditure during the meal). Those extra calories add at most 1,250 satisfaction units, keeping
the fullness cap at **3,750 units**. An orange ring fills over the same circle:
2,500 fullness units is 0% orange, 3,125 is 50%, and 3,750 is 100%.
Text readouts show **Fullness** from 0% to 200%: 100% is normal capacity
(2,500 units), 150% is half of the extra satisfaction band (3,125 units), and 200% is
the overeating cap (3,750 units). At 33%, filling the whole meter from empty takes
approximately 6,288 food kcal. At 50%, the extra allowance is 2,500 food kcal;
at 100%, it is 1,250. At 0%, overeating adds no fullness and has no fullness-based
intake limit. Normal first helpings still stop at 2,500 units in every case.
The white circle stays full beneath it. The **green +** indicates normal fullness
reached, including during overeating; a 5-unit tolerance handles rounding.
After reaching normal fullness, the second-helping opportunity remains available
until the meter drops below 2,400 satisfaction units.

The game supplies food portions, food effects, thirst, activity and simulated time.
Its normal activity debit is suppressed during native calorie-reserve updates; SurvivalBody applies
one expenditure calculation to energy and uses its value, scaled by the fullness
depletion multiplier, to reduce fullness. Interrupted meals credit
only the portion actually consumed. Sleep and accelerated tasks use the same path.

| Setting | Default | Effect |
| --- | ---: | --- |
| Starting body reserves (kcal) | 120000 | Initial reserves for new survival games. Accepts finite, non-negative numbers. Existing saves retain their reserves. |
| Overeating fullness/weight ratio | 33% | Range 0–100%, step 1%. Controls fullness credit only above normal fullness. Condition-adjusted energy and fat-plus-water weight gain are independent of this ratio. Saved as a global menu setting; existing fullness is not rescaled. |
| Fullness depletion multiplier | 1.00x | Range 0.75–1.25x, step 0.05. Higher values create room to eat sooner; lower values keep the player full longer. Changes fullness only, including during sleep and accelerated tasks. Saved through the integrated settings system; the default preserves existing behavior. |

Reserves have no gameplay storage ceiling and use double precision. This is a simplified
energy-buffer model, not a fat/carbohydrate/protein digestion simulation.

## Body weight

**Simulation: complemented**

Adds a body-mass model starting at **75 kg**, configurable through
`CalorieExpenditure.json`. Net energy gains or losses change modeled body weight:

`weight change (kg) = net energy change (kcal) / 8178`

The default tissue composition is 87% lipid at 9.4 kcal/g and 13% associated water:
one kilogram contains 870 g lipid storing 8,178 kcal, plus 130 g water storing no energy.
Fullness contributes no additional energy or weight. The starting
reference and composition are saved per survival game.

The conversion is symmetric: crediting 1,000 usable kcal adds approximately **122.3 g of
tissue** (106.4 g fat plus 15.9 g associated water); spending 1,000 kcal removes
the same amounts. This uses usable energy after the food-condition factor, during
normal eating and overeating alike; reduced overeating fullness credit does not
further reduce energy. Water contributes weight but no energy. These are
the default composition values; each save retains its recorded composition.

This associated water affects modeled weight only. Thirst and drinking-water inventory
remain native. Hydration changes, glycogen, lean tissue and gut contents are not simulated.
Weight alone does not impose a new movement-speed or carry-capacity penalty.

## Activity calorie expenditure

**Simulation: overridden**

| Setting | Default | Effect |
| --- | --- | --- |
| Realistic calorie expenditure | Yes | Uses the editable activity rates below, independent of difficulty. Also enables travois expenditure. |

All ten rate settings are **total kcal per game hour at 75 kg**, including resting
metabolism. Inputs accept finite, non-negative numbers and round fractional rates up
to whole kcal/h. Units and the 75 kg reference appear in descriptions rather than labels.

| Activity rate setting | Default kcal/h at 75 kg |
| --- | ---: |
| Sleeping | 75 |
| Standing / light tasks | 98 |
| Walking | 285 |
| Running | 638 |
| Breaking down objects | 450 |
| Building snow shelter | 450 |
| Repairing snow shelter | 338 |
| Dismantling snow shelter | 338 |
| Harvesting carcass | 225 |
| Climbing | 600 |

`actual kcal/h = configured kcal/h × current body mass / 75`

For example, the default walking rate becomes 228 kcal/h at 60 kg and 342 kcal/h
at 90 kg. The settings always refer to 75 kg, even if starting body mass is changed.

SurvivalBody supplies the ten native Hunger activity rates and bypasses native difficulty,
encumbrance, feat/food burn modifiers and the inherited reserve burn multiplier.
Native cold-related burn modifiers are also bypassed; the separate cold model below
supplies that cost when enabled.
The game selects activities and advances time, including accelerated sleep and tasks;
SurvivalBody applies the resulting expenditure once to each parallel simulation. Native categories are shared:
standing also covers light tasks such as fishing, and harvesting has one common rate.

Disabling the option restores the captured game activity rates and native modifiers.
The inherited reserve-dependent burn multiplier then remains active.
Body reserves and weight tracking continue in either mode.

Defaults use the [2024 Adult Compendium](https://pacompendium.com/adult-compendium/)
approximation `kcal/h = MET × kg`. Sprinting, shelter work and rope climbing use
representative activity proxies. Backpack load, walking slope, snow depth, wind resistance,
and metabolic adaptation are not separately calibrated.

## Cold thermogenesis

**Simulation: complemented**

| Setting | Default | Effect |
| --- | --- | --- |
| Cold thermogenesis | Yes | Adds body-weight-scaled energy expenditure for producing heat when cold. Requires Realistic calorie expenditure. |

The calorie calculation is `weight-scaled activity + towing work + cold thermogenesis`.
Native cold-meter depletion provides exposure history. Environmental temperature below
the native freezing threshold supplies a smaller early response; native clothing, wind,
shelter and fire affect that temperature. Metabolic warmth is removed from this input
because activity heat is credited explicitly, rather than twice through Feels Like.

Cold stress is the greater of the 0–1 cold-meter depletion and a temperature exposure
fraction. A smoothstep curve produces additional heat demand; 80% of activity/towing
expenditure above the standing baseline offsets that demand. The remainder is the
extra calorie rate, never negative. At 75 kg with maximum modeled cold stress:

| Activity | Activity kcal/h | Additional cold kcal/h |
| --- | ---: | ---: |
| Sleeping | 75 | 300 |
| Standing | 98 | 300 |
| Walking | 285 | 150.4 |
| Running | 638 | 0 |

These are configured examples, not measured physiological rates. Cold demand scales
by current mass / 75. A warm player with no remaining cold burden incurs no extra cost.
A still-cold player may keep producing heat while recovering in a warm environment.

`CalorieExpenditure.json` exposes `ColdThermogenesis.MaximumExtraKcalPerHourAt75Kg`
(300), `FullColdDeficitCelsius` (30 below the native freezing threshold) and
`ExposureOnsetFraction` (0.25). Older files without this section use these defaults.
The mechanism follows [cold-induced thermogenesis and exercise heat substitution](https://pmc.ncbi.nlm.nih.gov/articles/PMC11486477/);
the cap, temperature mapping and curve are gameplay calibration. The game supplies
neither measured skin temperature nor core body temperature, so this is a cold-stress proxy.

With Body Thermoregulation enabled, this heat has its own retained, saved channel and
contributes to Body Warmth Modifier. Walking/effort warmth sliders do not amplify it.
With Body Thermoregulation off, the calorie cost still applies but custom retained
warmth is disabled. Switching Cold thermogenesis off clears its cost and retained heat.
Native cold burden is already saved by the game; retained cold heat is saved by the integrated persistence system.

## Travois expenditure

**Simulation: complemented**

Enabled by **Realistic calorie expenditure**. Adds pulling work to the selected activity
rate using the active travois's cargo, empty weight and observed travel distance:

`extra kcal = towed kg × 9.80665 × (resistance × horizontal metres + uphill metres) / (4184 × efficiency)`

| JSON property | Default | Effect |
| --- | ---: | --- |
| Towing.ResistanceCoefficient | 0.20 | Effective dragging resistance; a calibration estimate for the surface. |
| Towing.MuscleEfficiency | 0.25 | Fraction of metabolic energy converted into mechanical work. |

The empty frame uses native gear weight when available; otherwise it uses the standard
[1 kg game weight](https://thelongdark.fandom.com/wiki/Travois). External towing mass
is not scaled by body weight a second time. Stationary or blocked movement adds no work.
Uphill adds gravitational work; downhill keeps level resistance as a simple braking proxy
and never grants calorie credits. Pulling angle and snow compaction are not modeled.

One world unit is treated as one metre. Work is converted to kcal per **game** hour for
the native debit: pulling 50 kg for 3 km on level ground costs about 281 extra kcal.
The accelerated game clock means a real-time speed estimate gives a different hourly rate.
Loads, scene transitions, pauses and discontinuous movement reset position sampling.

The efficiency is informed by [human mechanical efficiency](https://pmc.ncbi.nlm.nih.gov/articles/PMC3922835/);
the resistance coefficient is an explicit assumption requiring gameplay calibration.

## Food energy

**Simulation: overridden**

| Setting | Default | Effect |
| --- | --- | --- |
| Realistic food calories | Yes | Replaces known food calorie values with the per-food JSON table. |

`FoodCalories.json` maps exact gear IDs to `KcalPer100g` or `KcalPerItem`.
Partial portions keep their physical remaining amount. Unknown/modded foods keep native
values. The 112 definitions cover the installed TLD 2.61 Survival/TFTFT food-prefab audit;
fictional servings, recipes and uncertain meats include estimates in their notes.

Usable energy is credited at consumption using
`portion kcal × max(0.10, condition / 100)`, capped at 100% credit.
For a 1,000-kcal portion, 100% condition gives 1,000 kcal, 50% gives 500 kcal,
and 0–10% gives 100 kcal. This deliberate gameplay rule also applies when
Realistic food calories is disabled; that switch selects the underlying food values.
Condition is captured when consumption begins. Interrupted meals credit only
the portion actually eaten. The credited energy determines fat-plus-water weight
gain; fullness still measures the undiscounted portion, including the overeating
ratio rule. Thirst and native food-poisoning risks remain unchanged.

Eating and inventory calorie labels use the adjusted values. Saving and native cooking
operate in native units before active definitions are reapplied. Cooking-menu prefab
previews may still show native calories; finished inventory items use configured values.
Those labels show food energy before the condition discount; for example, an item
listed as 1,000 kcal at 50% condition credits 500 usable kcal when fully consumed.
There is no separate menu switch for the condition rule.
Disabling Realistic food calories restores the underlying native food values;
the consumption-time condition discount still applies. Food mass, thirst effects, cooking,
food poisoning, vitamin C and ruined-food rules remain native.

The save fix guards both `GearItem.Serialize` and `FoodItem.Serialize` because
TLD 2.61 copies food fields directly inside the gear save operation. Guarding only
the component method allowed repeated conversion on reload. Existing affected
whole fish are repaired only when their calorie inflation matches a large,
near-exact repeated-conversion factor. Arbitrary large portions and ambiguous
partial corruption are left unchanged; this is not a general food-save repair.
The repair does not reset food condition or roll back energy already consumed.

Values are based on [Health Canada](https://www.canada.ca/en/health-canada/services/food-nutrition/healthy-eating/nutrient-data/nutrient-value-some-common-foods-2008.html),
[USDA FoodData Central](https://fdc.nal.usda.gov/), and game-meat reference tables linked
in the JSON. They are representative food values, not measurements of fictional brands.

## Body thermoregulation

**Simulation: complemented**

Adds a **Body Warmth Modifier** to the game's temperature calculation. It combines a
reserve-insulation proxy, gradual fuel strain and retained activity heat.

| Setting | Default | Effect |
| --- | --- | --- |
| Body Thermoregulation | Yes | Enables the custom warmth simulation. Disabling resets thermal history. |
| Walking warmth multiplier | 0.25x | Range 0.00–0.50, step 0.05; changes ordinary walking heat production only. |
| Effort warmth multiplier | 2.00x | Range 1.00–3.00, step 0.05; changes heat production from running, climbing, towing and other physical work. Climbing and towing take priority over the game's walking flag; ordinary walking uses its own multiplier. |

The warmth sliders remain the last two menu options. Both are disabled when
thermoregulation is off; their configured values are preserved.

Activity heat uses calorie expenditure above the standing baseline, including towing,
with cold thermogenesis excluded and handled in its own heat channel.
The base target is `5 × (1 − exp(−heat watts / 250)) °C`, with 80% of extra metabolic
energy treated as heat. Multipliers affect the target, not calories spent.

Heat builds with a five-game-minute time constant. Cooldown half-life ranges from
1.5 game minutes without effective clothing warmth to 15 minutes at +20°C clothing
warmth. The native effective clothing bonus supplies condition/wetness effects.
Native running warmth is reconciled with simulated activity warmth to avoid adding it twice.

Reserve warmth is neutral at 90,000–150,000 kcal, reaching −3°C at zero and +1°C at
240,000 kcal. Prolonged unmet energy demand can add up to −1.5°C fuel strain. These degree
bonuses and time constants are gameplay calibration, not predicted core temperatures.
Wind, ambient temperature and other native freezing mechanics remain in effect.

## Information displays

**Simulation: complemented**

| Setting | Default | Effect |
| --- | --- | --- |
| Show body information | Yes | Displays added body-information rows in the status panel. |
| Show stats on HUD | Yes | Copies body and temperature information to the gameplay HUD. |

Temperatures show one decimal in the selected units. Weight change is signed relative
to the saved starting mass. Recent weight trend is not displayed.
The gameplay HUD refreshes twice per second and follows native HUD visibility.
The debug row is hidden; its proposed settings switch remains commented out.

## Saved state and configuration

**Simulation: complemented**

The integrated persistence system stores each survival game's reserves, nourishment score, retained activity/cold heat,
fuel strain, body-mass reference and tissue composition;
older supported saves migrate without resetting reserves or introducing a weight jump.
Movement sampling restarts after loading and needs no persistent history.

Per-save files live in `<game>/Mods/SurvivalBody/Saves/<slot>.moddata`.
When a private file does not yet exist, only SurvivalBody's entry is imported from
the previous `<game>/Mods/ModData/<slot>.moddata` archive. The shared archive and
other mods' entries remain unchanged; keep those archives when upgrading.

The integrated settings system stores global menu choices in `<game>/Mods/SurvivalBody.json`. Editable simulation tables are exported on first
launch to:

- `<game>/Mods/SurvivalBody/FoodCalories.json`
- `<game>/Mods/SurvivalBody/CalorieExpenditure.json`

Restart after editing JSON. Missing files use exported defaults; invalid files are
preserved, logged and replaced in memory by bundled defaults. Saved activity menu values
take precedence over JSON MET defaults. Starting mass/composition edits affect new
baselines, not a baseline already recorded in a save. Older expenditure JSON files without
`Towing` use the default coefficients.

## Possible enhancements for the next version

Candidates from the engine review; implementation and final tuning remain open.

| Area | Current limitation | Possible enhancement |
| --- | --- | --- |
| Sleep and task previews | Predictions use the base activity rate and omit the extra cold-thermogenesis cost applied during gameplay. | Include cold-related expenditure in previews, accounting for likely changes in cold stress and warmth over the selected duration. |
| Walking heat and cold compensation | Cold thermogenesis credits estimated activity heat, while perceived walking warmth uses the separate 0.25x calibration. Their combined behavior has not been validated live. | Check and align heat credit, displayed warmth and shivering reduction so walking provides a consistent thermal benefit. |

Prioritize consistency and gameplay calibration before adding further physiological detail.

## Installation and build

The game/loader baseline is Windows x64, TLD 2.61 and MelonLoader 0.7.2. See [DEPENDENCIES.md](DEPENDENCIES.md)
for download links, player installation, SDK requirements and the complete map
of locally required external files. The standard 5 kg Well Fed benefit remains
controlled by the game.

Build with the .NET SDK from the repository root:

```powershell
dotnet build ./SurvivalBody.sln -c Release
```

The build outputs `src/SurvivalBody/bin/Release/net6.0/SurvivalBody.dll` and does not
automatically deploy. All 146 external build DLLs belong directly in the repository's
`.external/` root; no game-install path or `Local.Game.props` is required.
External binaries, cached installers and build output are Git-ignored and are not
included in source archives. Restore dependencies using the guide after cloning.

For diagnostic builds, create an empty `<game>/UserData/survivalbody.debug` file
before launching. Debug logs appear in `<game>/MelonLoader/Latest.log`, including
food condition and its energy factor when eating begins. A **Debug** compilation
also includes cooking diagnostics for duration, condition, mass, calories and
calorie mappings. Remove the marker and restart to disable debug logging.

Settings and save support are adapted from MIT-licensed ModSettings and ModData
source and compiled into SurvivalBody. Their separate DLLs are excluded from build
references and are not included in the release package. Keep them installed only
if another mod requires them. Source revisions and licenses are listed in
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Source architecture

Three separate classes handle the simulation, coordinated by the session:

- `FullnessSimulation`: the hunger/fullness indicator and its expenditure debit.
- `BodyEnergySimulation`: the usable energy deposit and its body-mass reference.
- `BodyWarmthSimulation`: retained heat, reserve warmth and cold-related warmth.

Save format v6 stores the energy deposit independently. Older supported saves migrate
their previous usable hunger calories into the deposit once, preserving total energy
and body weight. Fullness continues to use the native per-save hunger value.

One C# project in `src/SurvivalBody`, separated by namespace:

| Namespace | Responsibility |
| --- | --- |
| SurvivalBody | Loader entry point and identity. |
| SurvivalBody.Game | Game integration and hook mapping. |
| SurvivalBody.Game.Api | Native observations and operations. |
| SurvivalBody.Game.UI.Gameplay | HUD, body information and activity-preview adapters. |
| SurvivalBody.Game.UI.Settings | Integrated settings menu, controls and configuration persistence. |
| SurvivalBody.Game.Persistence | Integrated save-slot storage and save/load hooks. |
| SurvivalBody.Mod | Session, simulation and model state. |
| SurvivalBody.Mod.Options | Settings and default JSON tables. |
| SurvivalBody.Mod.Patches | Harmony behavior owned by the mod. |

Third-party license notices are retained in
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
