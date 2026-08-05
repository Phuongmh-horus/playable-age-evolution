# WaveDefense / SoldierBall / FireSoldier - analysis and playable migration plan

Date: 2026-08-03

## Scope

This note summarizes what was checked in:

- Original game project: `E:\AgeEvolution`
- Playable project: `E:\GitProjects\playable-mob-era`
- User reference creative: a WaveDefense-style lane where player/army faces incoming soldier balls, fire-rate gates, walls, enemies, and large row formations.

The main goal is to pull enough logic from the original game to reproduce the WaveDefense feel, while keeping the scripts compatible with Luna/playable.

## Original game: WaveDefense flow

WaveDefense in the original game is not just the normal runner flow. The key difference is that map content is registered into a dedicated movement system and moves toward the player.

Relevant original scripts:

- `Assets/_Game/Scripts/GamePlay/Manager/WaveDefenseChallengeManager.cs`
- `Assets/_Game/Scripts/GamePlay/Systems/WaveDefenseEntitySystem/WaveDefenseEntitySystem.cs`
- `Assets/_Game/Scripts/GamePlay/Systems/WaveDefenseEntitySystem/WaveDefenseMovementJob.cs`
- `Assets/_Game/Scripts/GamePlay/Systems/WaveDefenseEntitySystem/WaveDefenseMovementData.cs`
- `Assets/_Game/Scripts/Timelines/ChallengeMode/WaveDefense/WaveDefenseConfigSO.cs`
- `Assets/_Game/Scripts/Timelines/ChallengeMode/WaveDefense/WaveStageDataSO.cs`

Original runtime sequence:

1. `WaveDefenseChallengeManager.LoadWaveDefenseChallengeAsync(stage, level)` sets `GameplayStatic.CurrentGameplayStatic = GameplayMode.WaveDefense`.
2. It clears old map/content, loads `WaveStageDataSO`, generates map from `MapDataSO`, and generates content from the level `ContentDataSO`.
3. It spawns the wheel/turnable from `TurntableDataSO`, positions it near the player spawn, and configures it with WaveDefense wheel data.
4. `StartGame()` registers all generated objects into systems:
   - hitables into `CollisionSystem`
   - moving WaveDefense objects into `WaveDefenseEntitySystem`
   - obstacles with `SoldierBall.IsStopMove == true` are skipped from WaveDefense movement
   - finish tower is skipped from WaveDefense movement
   - enemies are registered as attractive/homing
5. `ManualUpdate()` updates systems in this order:
   - WaveDefense movement
   - oscillation
   - collision
   - combat
   - pet system
6. When all registered WaveDefense entities are gone, `WaveDefenseEntitySystem.OnWaveDefenseCompleted` fires and the challenge ends as win.

## Original game: WaveDefense movement logic

`WaveDefenseEntitySystem` keeps a list of active `ItemUnit`s and drives their transforms through `WaveDefenseMovementJob`.

Important settings:

- `_moveSpeed`: normal incoming object speed.
- `_fireGateMoveSpeed`: speed for WaveDefense speed-boost stat gates.
- `_rotationSpeed`: smooth rotation speed for homing objects.
- `_attractionThreshold`: distance where attractive enemies start chasing player.
- `_despawnZOffset`: object cleanup after passing player.
- height settings: allow certain gates to fall/drop from height after wall unlock.

Movement behavior:

- Normal entity: moves along negative Z.
- Attractive entity/enemy: when close enough, moves toward player position on X/Z and rotates toward target direction.
- Height-controlled gate: can start high and drop to road height based on Z distance.
- Cleanup removes inactive/destroyed/passed entities; if none remain, wave completes.

## Original game: SoldierBall / WallBreakable logic

Relevant scripts:

- `Assets/_Game/Scripts/GamePlay/Objects/Items/SoldierBall/SoldierBall.cs`
- `Assets/_Game/Scripts/GamePlay/Objects/Items/SoldierBall/SoldierBallData.cs`
- `Assets/_Game/Scripts/GamePlay/Objects/Items/WallBreakable/WallBreakable.cs`
- `Assets/_Game/Scripts/Timelines/CustomOverrides/SoldierBallOverride.cs`

`SoldierBallData` contains:

- `Type`: forced to `StatType.Character` in `OnValidate`.
- `Value`: amount of characters/card units affected.
- `Armor`: simple shield counter. If `Armor > 0`, incoming damage decreases armor instead of value.
- `ChangeType`:
  - `Increase`: breaking/eating this adds characters.
  - `Upgrade`: breaking/eating this upgrades existing cards/units.
- `Level`: character level or upgrade level.

`SoldierBall.Initialize()`:

- Clears any spawned preview soldiers.
- If `ChangeType == Increase`:
  - hides `upgradeShowObject`
  - resolves a `CharacterUnit` prefab from the WaveDefense stage character list, or current era character list if `UseNoneCharacterList`
  - spawns `Data.Value` preview soldiers under `slot`
- If `ChangeType == Upgrade`:
  - shows `upgradeShowObject`
- Initializes base item components.
- Updates health text.
- Waits for gameplay state start to rotate wheel and play soldier move animations.

Important original behavior:

- `HandleWheelCollision()` is intentionally empty for `SoldierBall`, so the wheel collision alone does not apply/despawn it.
- `HandleHealthChange()` only applies when `current <= 0`.
- On death in WaveDefense, it changes stat data through `ChallengeGameplayManager.Instance.ChangeStatModifierData(Data)`.
- It then despawns and calls `OnBreak()`.

`WallBreakable` inherits `SoldierBall` and changes the death flow:

- On HP <= 0, it calls `HandleBreakableDestroyed()`.
- In WaveDefense it applies the same character-stat data.
- Then `OnBreak()` plays break animation if an animator exists.
- On complete it:
  - sets `isBreaked = true`
  - applies `breakableConfig.ApplyBonus()`
  - optionally enables/disables configured child objects
  - despawns after `delayInterval` if `isUserBreakObject`

## Original game: Item_SoldierBall_1 1 prefab setup

Original prefab inspected:

- `Assets/_Game/Resource_Remote/SpawnableObject/Items/Item_SoldierBall_1 1.prefab`

Main root component:

- Script: `WallBreakable`
- `EntityType: 18`
- `_components` references:
  - hit component
  - effect component
  - health component
- Default `Data`:
  - `Type: Character`
  - `Value: 0`
  - `Armor: 0`
  - `ChangeType: Increase`
  - `Level: 0`

Important inspector fields:

- `slot`: child `Slot`
- `soldierScale: 0.8`
- `unitHorizontalSpace: 1.2`
- `upgradeShowObject`: child `ShowUpgrade`
- `healthText`: child `HealthText_1`
- `wheelRotate: null` in this inspected prefab
- `IsStopMove: true`
- `breakableConfig`: `CanAttackRangeModifier`
- `breakAnimationWaitTime: 0.3`
- `isUserBreakObject: true`
- `gameObjectToEnable`: configured child object
- `gameObjectToDisable`: configured child object
- `delayInterval: 0.5`

Its hit component has:

- `shapeType: Box`
- `colliderSize: {x: 2, y: 4.5, z: 2}`

Its effect component includes hit/death scale effects.

Content override example from playable `WaveDefense_S1 L5.asset`:

- `SoldierBallOverride`
  - `ChangeType: 1` (`Upgrade`)
  - `Value: 100`
  - `Level: 6`
  - offsets `0, 0`
- `HealthComponentOverride`
  - `maxHp: 10`

This means the prefab default data is not the final level data. The `ContentDataSO` property overrides are required.

## Original game: Item_FireSoldier_1 prefab setup

Original prefab inspected:

- `Assets/_Game/Resource_Remote/SpawnableObject/Items/FireSoldier/Item_FireSoldier_1.prefab`

There is no separate `FireSoldier.cs` class found. The prefab is a stat/gate style prefab assembled from existing components.

Observed root/component references include:

- `EffectComponent`
- `HealthComponent`
  - `maxHp: 100`
  - `IsImmortal: true`
- `HitTextFlyEffect`
- `AnimatorParameterRaiser`
  - `parameterName: Drop`
  - `waitTime: 0.35`
  - `waitDropTime: 0.35`
- UI/visual children:
  - `ProgressSprite`
  - `Progress`
  - `ValueText`
  - `Background`
  - `IconSprite`

This prefab appears to be driven by stat gate logic plus content overrides, not by a dedicated FireSoldier script.

## Original game: property override flow

Relevant scripts:

- `Assets/_Game/Scripts/Timelines/SpawnableObject.cs`
- `Assets/_Game/Scripts/GamePlay/Map/MapContentGenerator.cs`
- `Assets/_Game/Scripts/Timelines/CustomOverrides/SoldierBallOverride.cs`
- `Assets/_Game/Scripts/Timelines/CustomOverrides/FireGateOverride.cs`
- `Assets/_Game/Scripts/Timelines/CustomOverrides/HealthComponentOverride.cs`

Important behavior:

- `ContentDataSO` contains `SpawnableObject` entries.
- Each entry contains:
  - `Prefab`
  - `PositionOnMap`
  - `PositionOffset`
  - `Rotation`
  - `Scale`
  - `propertyOverrides`
  - health override fields
- When `MapContentGenerator` spawns each item, it calls `spawnable.ApplyPropertyOverrides(itemUnit)`.
- For `SoldierBall`, this is how `ChangeType`, `Value`, `Level`, and offsets are set per level.

## Playable project: current flow

Relevant playable scripts:

- `Assets/_Game/Scripts/Manager/GameplayManager.cs`
- `Assets/_Game/Scripts/GamePlay/Map/MapContentGenerator.cs`
- `Assets/_Game/Scripts/GamePlay/Objects/Items/ItemUnit.cs`
- `Assets/_Game/Scripts/GamePlay/Objects/Items/StatModifierItem.cs`
- `Assets/_Game/Scripts/GamePlay/Objects/Items/SoldierBall/SoldierBall.cs`
- `Assets/_Game/Scripts/GamePlay/Objects/Items/WallBreakable/WallBreakable.cs`
- `Assets/_Game/Scripts/Timelines/ContentDataSO.cs`
- `Assets/_Game/Scripts/Timelines/ItemUnitPropertyOverride.cs`
- `Assets/_Game/Scripts/Timelines/Overrides/FireGateOverride.cs`

Playable flow is simplified:

1. `GameplayManager.Start()` boots directly.
2. `CoBootAndIntroSequence()` resets runtime data.
3. `CoPhase1_MapContentAndArmy()` generates map/content from inspector-assigned `playableEra`, `playableContent`, and `playableTowerZoneContent`.
4. It uses `PlayerArmySystem` when assigned, not the original wheel challenge manager.
5. `MapContentGenerator` is already Luna-aware:
   - tries pool spawn
   - falls back to `Instantiate`
   - can spawn content in batches
   - applies property overrides
6. Items are initialized after content generation.
7. Player waits for tap/tutorial, then `GameplayManager.StartGame()` activates army/wheel.

So the playable already has a useful direct content flow. It should not import the original `WaveDefenseChallengeManager` as-is because that script depends on too much full-game infrastructure.

## Playable build result

I ran:

```text
dotnet msbuild E:\GitProjects\playable-mob-era\Assembly-CSharp.csproj /restore /t:Build /v:minimal
```

The first sandboxed build failed because `Temp/obj` could not be written. Running outside sandbox reached real C# errors.

Current compile errors related to this WaveDefense pull:

- `CanAttackRangeModifier.cs`
  - `WheelVariable` does not contain `RangeCanAttack`.
- `SoldierBall.cs`
  - references missing `GameplayStatic`
  - subscribes to commented-out `GameplayStatic_OnChangeGameplayState`
  - references missing `ConfigHolder.ChallengeConfigSO`
  - references missing `WaveDefenseConfigSO`
  - references missing `ChallengeMode`
  - references missing `PlayerData.WaveDefenseData`
  - references missing `WaveStageDataSO`
  - uses old `CharacterListDataSO.CharacterData`
  - uses missing `GetCharacterByIdOrLevel`
- `WallBreakable.cs`
  - calls `PlayAnimation`, but playable `ItemUnit` does not expose that wrapper
  - references missing `GameplayStatic`
  - references missing `GameplayMode`
  - references missing `ChallengeGameplayManager`

Current runtime/logic bugs even before compile is fixed:

- Playable `SoldierBall.HandleHealthChange()` currently despawns and breaks on every health change, not only when `current <= 0`.
- Playable has no `SoldierBallOverride`, but the content asset contains serialized `SoldierBallOverride` references. Those overrides will not apply correctly until a compatible class exists with the same name and fields.
- Playable `GameplayManager.ChangeStatModifierData()` handles `CapacityIncreaseGateData` for `StatType.Character`, but does not handle `SoldierBallData`.
- `SoldierBall.GetCharacterUnitPrefab()` still uses original Challenge/WaveDefense config. In playable it should resolve from `GameplayManager.Instance.PlayableEra.CharacterList`.
- Original WaveDefense movement system uses Burst/Jobs/NativeList/TransformAccessArray. For Luna/playable, a simple managed list update is safer and easier to control.

## Migration plan for playable

### Phase 1 - Make playable compile

1. Fix `CanAttackRangeModifier.ApplyBonus()`.
   - Either no-op it for playable or map its bonus into existing playable fire range/attack range APIs.
   - Do not keep `wheelVariable.RangeCanAttack` unless that field is restored.

2. Rewrite `SoldierBall.cs` to remove full-game-only dependencies.
   - Remove `GameplayStatic` subscription.
   - Resolve character prefab from `GameplayManager.Instance.PlayableEra.CharacterList`.
   - Use playable `CharacterListDataSO.CharacterEntry` and `GetCharacterByLevel`.
   - Guard null fields like `upgradeShowObject`, `slot`, `Pack.Healable`.
   - Only break/despawn when `current <= 0`.

3. Rewrite `WallBreakable.cs` to use playable flow.
   - Replace `ChallengeGameplayManager.Instance.ChangeStatModifierData(Data)` with `GameplayManager.Instance.ChangeStatModifierData(Data)`.
   - Remove `GameplayStatic/GameplayMode` checks.
   - Add a playable-safe animation wrapper or call `Pack.Animator.PlayAnimation(...)` directly.

4. Add `SoldierBallOverride` in playable under `Assets/_Game/Scripts/Timelines/Overrides/`.
   - Fields must match serialized asset:
     - `overrideValue`
     - `ChangeType`
     - `Value`
     - `Level`
     - `LeftOffset`
     - `RightOffset`
   - Apply them to `SoldierBall.Data`.

5. Extend playable `GameplayManager.ChangeStatModifierData()`.
   - If data is `SoldierBallData`:
     - `Increase`: add `Value` units/cards to `ActiveArmy` using current/highest level where possible.
     - `Upgrade`: upgrade all units/cards to `Level` or apply level bonus depending on intended creative.
   - Keep this branch separate from `CapacityIncreaseGateData`.

### Phase 2 - Recreate WaveDefense motion safely

Add a playable-specific movement controller instead of pulling original job system directly.

Suggested script:

- `PlayableWaveDefenseEntitySystem`

Responsibilities:

- Keep `List<ItemUnit>` active entities.
- Register generated content after initialization.
- Skip:
  - `SoldierBall` / `WallBreakable` with `IsStopMove == true`
  - finish tower
  - static/breakable wall if creative needs it fixed
- Move normal registered items toward player along negative Z.
- Let enemy rows optionally home toward `GameplayManager.Instance.PlayerTransform` inside attraction range.
- Clean up passed/inactive objects.
- Signal win/CTA when all wave entities are resolved, or when a finish/cash tower condition says so.

Why not use original `WaveDefenseEntitySystem` directly:

- It uses Unity Jobs/Burst/Native collections and `TransformAccessArray`.
- It assumes original singleton flow and `ChallengeGameplayManager`.
- Luna builds are usually safer with simple MonoBehaviour updates and explicit lists.

### Phase 3 - Align creative gameplay

1. Decide which objects move and which stay fixed:
   - `Item_SoldierBall_1 1` currently has `IsStopMove = true`, so original manager skips moving it.
   - For the creative screenshot, the large left-lane balls can be fixed obstacles while fire gates/enemies stream forward.

2. Use content data as the main layout source.
   - Keep `WaveDefense_S1 L5.asset` style content.
   - Make sure every copied prefab has a compatible override class in playable.

3. Tune PlayerArmy interaction.
   - `Increase` should add soldiers visually and mechanically.
   - `Upgrade` should upgrade existing soldier/army level and play a clear upgrade effect.
   - Health text must decrease only when hit by player attacks/projectiles.

4. Gate behavior:
   - Fire rate gates should use current playable `StatModifierGate` + `FireGateOverride`.
   - If `AffectWaveDefenseSpeedBoost` is copied later, implement the effect in the playable movement controller, not through original `WaveDefenseEntitySystem`.

### Phase 4 - Verification

After script changes:

1. Run `dotnet msbuild Assembly-CSharp.csproj /restore /t:Build /v:minimal`.
2. Open the scene in Unity and confirm no missing scripts on:
   - `Item_SoldierBall_1 1`
   - `Item_FireSoldier_1`
   - content asset `WaveDefense_S1 L5.asset`
3. Play in Editor:
   - content spawns
   - soldier ball previews appear for `Increase`
   - upgrade visual appears for `Upgrade`
   - hitting SoldierBall reduces HP text and only breaks at zero
   - breaking SoldierBall applies add/upgrade to `ActiveArmy`
   - FireSoldier/fire gates apply stat changes
4. Export/test Luna build:
   - no Burst/Jobs dependency added
   - no Addressables/DataManager challenge dependency needed
   - CTA/endgame still fires through `LunaUIManager`

## Recommended first code changes

The smallest useful first patch should be:

1. Add playable `SoldierBallOverride`.
2. Fix `SoldierBall` compile and death condition.
3. Fix `WallBreakable` compile and stat apply target.
4. Add `SoldierBallData` handling in `GameplayManager.ChangeStatModifierData`.
5. Make `CanAttackRangeModifier` compile, either no-op or map to playable range.

Only after those pass build should we add a playable WaveDefense movement controller.
