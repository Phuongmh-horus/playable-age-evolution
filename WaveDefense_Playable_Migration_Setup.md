# WaveDefense Playable Migration Setup

## Muc tieu

Playable can reuse selected WaveDefense / Challenge Mode objects from the source game while staying compatible with Luna/Web playable constraints. The current playable flow uses `PlayerArmySystem` as the only character manager. Imported wheel-facing code is kept only as legacy compatibility for old assets; gameplay should bind, move, upgrade, and damage the `ActiveArmy`.

## Code da sua

### `Assets/_Game/Scripts/GamePlay/Objects/Items/SoldierBall/SoldierBall.cs`

- Removed source-game dependencies on `GameplayStatic`, `ChallengeGameplayManager`, `WaveDefenseConfigSO`, `WaveStageDataSO`, and `WaveDefenseData`.
- SoldierBall now reads character config from playable data:
  - `GameplayManager.Instance.PlayableEra.CharacterList`
  - fallback: `ConfigHolder.Instance.GetCurrentEraConfig().CharacterList`
- Keeps the source flow:
  - collision with wheel does not instantly apply the item;
  - health/damage drives the item;
  - when HP reaches 0, it applies `SoldierBallData`, despawns, and triggers break behavior.
- Adds null guards for playable safety.
- Runtime/Validate fixes keep imported SoldierBall compatible with playable enum values. For the current creative flow, inspect and set SoldierBall to `FinishTower` manually.

### `Assets/_Game/Scripts/GamePlay/Objects/Items/WallBreakable/WallBreakable.cs`

- Removed source-game mode checks and Challenge manager calls.
- Breakable objects now apply their `StatModifierData` through `GameplayManager.Instance.ChangeStatModifierData(Data)`.
- Break animation and enable/disable child-object behavior are kept.
- Animator call now uses the playable wrapper path: `Pack.Animator.PlayAnimation(...)`.

### `Assets/_Game/Scripts/Manager/GameplayManager.cs`

- Starts the playable WaveDefense runtime after generated content is registered.
- Calls these systems every playable frame after the game starts:
  - `PlayableWaveDefenseEntitySystem`
  - `OscillationSystem`
  - `CollisionSystem`
  - `CombatSystem`
- `ChangeStatModifierData` now supports `SoldierBallData`.
- `SoldierBallData.ChangeType = Increase` adds character cards to `ActiveArmy`.
- `SoldierBallData.ChangeType = Upgrade` calls `ActiveArmy.UpgradeAllUnitsToLevel(Level)`.
- Generic `StatModifierData.Type = Character` now adds characters to `ActiveArmy`, so FireSoldier can use a simple stat data asset without a dedicated source-game script.
- Runtime content generation now binds the selected `ContentDataSO` before using prebaked scene objects, so inspector overrides can be applied consistently in Editor play mode and generated mode.
- Bootstrap now places and binds `ActiveArmy` directly. It no longer moves the player object forward on Z during intro; the wave objects move toward the army instead.

### `Assets/_Game/Scripts/GamePlay/Map/MapContentGenerator.cs`

- Milestone / finish-tower checks now ignore SoldierBall objects.
- This prevents imported SoldierBall prefabs with old source enum values from being treated as finish milestones before `SoldierBall.Initialize()` corrects the entity type.
- Prebaked scene content now receives `SpawnableObject` property overrides by index before item initialization. Keep the scene item order sorted by Z the same as the ContentDataSO order.
- Added `BindContentData(...)` so `GameplayManager` can pass runtime content assets into the generator before either generated or prebaked content is used.

### `Assets/_Game/Scripts/GamePlay/Objects/Wheels/CanAttackRangeModifier.cs`

- Replaced missing source property `wheelVariable.RangeCanAttack`.
- The modifier now maps to playable fire range through:
  - `GameplayManager.Instance.gamePlayVariable.ChangeFireRangeVariable(...)`
  - `GameplayManager.Instance.ActiveArmy.ApplyFireRangeModifier(...)`

### `Assets/_FrameWork/Resources/Scripts/PlayerArmy/PlayerArmySystem.cs`

- `PlayerArmySystem` is now the fixed runtime character manager.
- `EntityType` is `Character`, not `Wheel`.
- Army movement no longer advances on world Z. It only shifts the army root left/right on X.
- Unit animation uses `AnimationType.Strafe` for active lateral movement and setup states; `Move` / `Walk` should not be required for this playable flow.
- Attack target mask is separated from collision target mask:
  - attack: Enemy, Boss, breakable/stat towers;
  - collision pickup/contact: includes MovingGate.
- FireSoldier / MovingGate cannot be selected as an attack target, so characters do not throw weapons at it.
- Enemy and boss contact is handled as melee collision. The enemy/boss plays attack and removes army units according to its inspector settings.
- SoldierBall upgrade now replaces existing army units with the target character prefab from `CharacterListDataSO` and reapplies weapon/damage profile.
- Added army-safe kill helpers used by enemy/boss melee:
  - `KillCurrentUnitsByPercentage(float percent)`
  - `KillCurrentUnitsToRemainingCount(int remainingCount)`

### `Assets/_Game/Scripts/GamePlay/Objects/Items/StatModifierPortals/StatModifierGate.cs`

- `EntityType.MovingGate` with `StatModifierData.Type = Character` is treated as a pickup gate.
- When `ActiveArmy` collides with the gate, it applies `GameplayManager.ChangeStatModifierData(Data)` and despawns.
- MovingGate collection does not require HP damage and does not receive projectile attacks from the army.

### `Assets/_Game/Scripts/GamePlay/Objects/Enemies/EnemyManager.cs`

- Added `enableRangedWeaponAttacks`, default `false`.
- Enemy and boss behavior for this playable should be melee-only. Keep this disabled unless a specific creative intentionally needs enemy projectile attacks.

### `Assembly-CSharp.csproj`

- Added the newly created scripts to the project file so command-line build verification can see them.
- Unity may regenerate this file later; the real source of truth remains the `.cs` files under `Assets`.

## File moi da tao

### `Assets/_Game/Scripts/GamePlay/Systems/WaveDefensePlayable/PlayableWaveDefenseEntitySystem.cs`

Playable-safe movement controller for generated WaveDefense objects.

It replaces the source game's ECS/Jobs-style WaveDefense entity runtime with a simple managed `MonoBehaviour` system that is compatible with playable builds.

Responsibilities:

- auto-create itself at runtime through `PlayableWaveDefenseEntitySystem.EnsureInstance()`;
- register generated `ItemUnit` objects from `MapContentGenerator`;
- move active wave objects toward the player on `-Z`;
- optionally make enemy objects home toward the player when close enough;
- skip static SoldierBall objects when `IsStopMove = true`;
- skip real finish/milestone tower objects;
- clean up inactive or passed objects.

Main inspector fields:

- `moveSpeed`: default movement speed for regular moving wave objects.
- `gateMoveSpeed`: movement speed for stat gates / power gates.
- `rotationSpeed`: smoothing speed for enemy homing rotation.
- `attractionThreshold`: distance at which enemy objects start homing toward player X.
- `despawnZOffset`: how far behind the player an object can pass before being removed from the runtime list.
- `endGameWhenAllMovingEntitiesCleared`: keep `false` for normal playable creative unless the ad must end when all moving wave objects are cleared.

### `Assets/_Game/Scripts/Timelines/Overrides/SoldierBallOverride.cs`

Playable-compatible content override for SoldierBall entries.

Fields:

- `overrideValue`
- `ChangeType`
- `Value`
- `Level`
- `LeftOffset`
- `RightOffset`

This is needed because source Challenge content can reference a SoldierBall override, but playable did not have a compatible implementation.

### `Assets/_Game/Scripts/GamePlay/Map/ContentDataSceneTracker.cs`

Editor-only tracker for saving scene placement and WaveDefense override data back into content assets.

Use it when objects are adjusted directly in the scene and those values must be copied back to `ContentDataSO`.

Context menu actions:

- `Capture Scene To Target ContentDataSO`: write scene object data into the selected content asset.
- `Create New ContentDataSO From Scene`: create a new content asset at `newAssetPath` and capture the scene into it.
- `Refresh Linkers From Target ContentDataSO`: add/update `ContentDataLinker` on scene objects so later captures update the correct SO index.

Capture modes:

- `ReplaceContentFromScene`: rebuild `SpawnableObjects` from scene objects only. Use this to clean large SO files with hundreds of unused prefab entries.
- `UpdateLinkedEntries`: update entries linked by `ContentDataLinker`; if no link exists, the tracker falls back to matching by prefab and nearby position, then appends if no match is found.

Captured fields:

- prefab reference, resolved from the prefab instance;
- `PositionOnMap` from Z offset relative to `contentRoot`;
- `PositionOffset.x/y`; `PositionOffset.z` stays `0` because this project already stores forward distance in `PositionOnMap`;
- `Rotation`;
- `Scale`.
- fallback health fields: `overrideMaxHp`, `maxHp`;
- known property overrides:
  - `HealthComponentOverride`;
  - `FireGateOverride`;
  - `SoldierBallOverride`.

Optional:

- enable `keepExistingOverridesWhenMatched` to preserve unknown/custom overrides on existing entries.
- enable `captureKnownOverridesFromScene` to regenerate FireSoldier/SoldierBall/Health overrides from scene component values.
- enable `applyPrefabInstanceOverrides` if mesh, sprite, child reference, added/removed component, script field, or visual edits made on scene prefab instances should be applied back to the prefab asset before the SO is captured.
- If an object has been replaced by another prefab in the scene, the tracker captures that new prefab reference into the `SpawnableObject.Prefab` field.

## Scene setup can thiet

### Core scene objects

The playable scene should contain or resolve these references:

- `GameplayManager`
- `MapContentGenerator`
- `CollisionSystem`
- `CombatSystem`
- `OscillationSystem`
- `PlayerArmySystem` prefab/reference through `GameplayManager.playerArmyPrefab`
- `GamePlayVariable`
- playable era config through `GameplayManager.playableEra`
- playable content through `GameplayManager.playableContent`

`PlayableWaveDefenseEntitySystem` does not have to be placed manually. It is auto-created at runtime. Add it manually only if you want inspector control over movement values.

### GameplayManager inspector

Required references:

- `playableEra`: era config containing the playable `CharacterList`.
- `playableContent`: ContentDataSO for this creative/wave.
- `mapGenerator`: scene `MapContentGenerator`.
- `contentGenerator`: scene `MapContentGenerator` / content generator reference used by the playable.
- `playerArmyPrefab`: playable army prefab.
- `gamePlayVariable`: playable stat variable asset.

Optional but recommended:

- `playableTowerZoneContent` if the creative uses tower-zone placement.
- `endGameConfig`, `soundManager`, UI and VFX references as already used by the existing playable scene.

## Player / Army setup

Use only `PlayerArmySystem` for playable character management.

Required setup:

- `GameplayManager.playerArmyPrefab`: assign the scene/prefab `PlayerArmySystem`.
- `GameplayManager.Turnable`: leave unused unless old scene tools still need the reference.
- `MapGenerator.BindWheelTransform(...)` and camera follow should receive `ActiveArmy.BodyTransform`.
- Character prefabs in `CharacterListDataSO` must use the new visual/weapon prefab set for this creative.
- Character `AnimationComponent` must map `AnimationType.Strafe` to the strafe animation state/clip. If the prefab relies on raw animator state names, add a state named `Strafe`.
- Keep attack animation assigned because characters still attack SoldierBall, enemy, and boss.

Expected runtime behavior:

- Army root stays at the player Z position.
- Only `bodyRoot.localPosition.x` changes while dragging/steering.
- Characters use strafe while active.
- Characters attack valid combat targets, but ignore FireSoldier MovingGate as an attack target.

## SoldierBall prefab setup

Target prefab example:

- `Item_soldierball`
- `Item_SoldierBall_1 1`

Required components:

- `SoldierBall`
- `WallBreakable` behavior through SoldierBall inheritance
- `HealthComponent`
- collider component compatible with `CollisionSystem`
- animator / visual references if break animation is needed

Inspector setup:

- `EntityType`: set to `FinishTower`.
- `IsStopMove`: set `true`.
- `Data.Type`: `CharacterLevel`.
- `Data.ChangeType`: `Upgrade`.
- `Data.Level`: target character level / tier to upgrade into.
- `Data.Value`: optional extra value if a specific creative still uses increase-style logic.
- `slot`: set if the prefab uses source-style display slot.
- `Object Slot`: assign the preview/new character prefab shown by the SoldierBall object.
- `upgradeShowObject`: set if upgrade preview visual is used.
- `healthText`: text object showing the current HP/value.
- `breakableConfig`: required if this object should apply source-style break bonus/visual behavior.
- `gameObjectToEnable` / `gameObjectToDisable`: assign child visuals that should switch after break.
- `delayInterval`: delay before despawn after break.

Content setup:

- Add `SoldierBallOverride` to the ContentDataSO entry if this wave needs per-entry data.
- Add `HealthComponentOverride` if the entry needs custom HP.
- Use `LeftOffset` / `RightOffset` in the SoldierBall override for lane/side placement tuning.

Runtime behavior:

- SoldierBall does not apply reward on simple collision.
- It applies reward only when HP reaches 0.
- `Upgrade` calls `ActiveArmy.UpgradeAllUnitsToLevel(Level)`.
- The army replaces all current character units with the target prefab from `CharacterListDataSO`.
- Future FireSoldier pickups add one character at the latest upgraded tier.

## WallBreakable blocker setup

Use this for the orange wall/barrier that holds the FireSoldier row in place.

Required components:

- `WallBreakable`
- `HealthComponent`
- collider / hit setup compatible with `CollisionSystem`
- optional animator with `AnimationType.Break`

Inspector setup:

- `EntityType`: `Obstacle`.
- `blocksMovingGates`: enabled.
- `movingGateBlockHalfWidth`: lane width covered by the wall. Increase it if a wide row of FireSoldiers should all stop behind the wall.
- `movingGateStopDistance`: distance in front of the wall where FireSoldier stops.
- `isUserBreakObject`: enable only if the wall should switch child visuals before despawn.
- `gameObjectToEnable` / `gameObjectToDisable`: optional visuals after break.
- `delayInterval`: delay before despawn when using user-break visual flow.

Runtime behavior:

- `PlayableWaveDefenseEntitySystem` registers WallBreakable as a MovingGate blocker.
- WallBreakable itself does not move forward/backward in the wave runtime.
- FireSoldier / `EntityType.MovingGate` stops behind the nearest active blocker in the same lane.
- When the wall HP reaches 0, `BlocksMovingGates` becomes false and blocked FireSoldiers resume moving toward the army.

## Fire Soldier setup

There is no standalone `FireSoldier` gameplay script in the playable project. The imported fire soldier item is represented by the simple MovingGate stat flow.

Target prefab example:

- `item_firesoldier`
- fire-rate / fire soldier gate prefab pulled from the source game

Required components:

- `StatModifierGate`
- collider component compatible with `CollisionSystem`
- `AnimatorParameterRaiser` if the prefab uses animated state changes
- visual/text references used by the gate

Inspector setup:

- `EntityType`: set to `MovingGate`.
- `Data.Type`: set to `Character`.
- `Data.Value`: `1`.
- `Data.ChangeType`: use the existing stat modifier change type; it is ignored for simple character add.
- `Data.Armor`: `0` or unused.
- assign text/visual slots so the gate displays the stat label and value.

Content setup:

- Use `FireGateOverride` on the ContentDataSO entry.
- Set `Value = 1`, `Armor = 0`, `LeftOffset`, and `RightOffset` in the override as needed.
- Do not add `HealthComponentOverride` for FireSoldier pickup behavior.

Runtime behavior:

- The gate is moved by `PlayableWaveDefenseEntitySystem`.
- The gate applies `GameplayManager.ChangeStatModifierData(...)` only when the army collides with it.
- The army does not attack or throw weapons at this gate.
- The pickup adds one character using the current army tier, so after SoldierBall upgrade it spawns the upgraded character prefab.

## Boss / Big Enemy setup

Imported boss assets found in the playable project:

- `Assets/_Game/Resource_Remote/SpawnableObject/Enemies/Bosses/Boss_1.prefab`
- `Assets/_Game/Resource_Remote/SpawnableObject/Enemies/Bosses/Boss_Arena_1.prefab`
- `Assets/_Game/Resource_Remote/SpawnableObject/Enemies/Bosses/BossWeapon_1.prefab`
- `Assets/_Game/Scripts/GamePlay/Objects/Enemies/Boss/BossUnit.cs`

Code support added:

- `EntityType.Boss = 26` was restored to match source prefab serialization.
- `BossUnit` no longer depends on source-only `GameplayStatic`, `WaveDefenseEntitySystem`, `TowerAttackEntitySystem`, or `UniTask`.
- Boss army collision now unregisters from `PlayableWaveDefenseEntitySystem`, plays melee attack animation, optionally kills/removes player cards, then despawns after `despawnDelayAfterWheelCollision`.
- `PoolEntity` maps old source serialized fields `Transform` and `EntityType` into playable fields `_transform` and `_entityType`.
- `WeaponUnit` forces `EnemyWeapon` at runtime if imported weapon prefabs lose their serialized entity type.
- `PlayableWaveDefenseEntitySystem` treats `Boss` like an attractive enemy and can unregister a boss directly.
- Army target masks now include `Boss` for combat/collision handling.
- Character/projectile attack masks now include `Boss`.
- Character target filtering now treats `Boss` as a combat enemy, not an environment object.
- `EnemyUnit` now restores source-compatible inspector fields used by boss prefabs:
  - `waitAttackAnimation`
  - `isHandleKillHero`
  - `isKillHeroAsPercent`
  - `heroToRemain`
  - `healthText`
- `PlayerArmySystem` now exposes source-compatible methods:
  - `KillCurrentUnitsByPercentage(float percent)`
  - `KillCurrentUnitsToRemainingCount(int remainingCount)`
- `ContentDataSO` now has `HasBoss` and `GetBossObject()` again for source-compatible content setup.

Recommended boss prefab:

- Use `Boss_Arena_1.prefab` first for WaveDefense-style creative because it already has stronger source-like setup:
  - `EntityType: Boss`
  - `HealthComponent.maxHp: 20`
  - larger hit collider: `2.5 x 4.5`
  - `isHandleKillHero: true`
  - `isKillHeroAsPercent: true`
  - `heroToRemain: 70`
  - `healthText` assigned
  - `despawnDelayAfterWheelCollision: 1`

`Boss_1.prefab` is still usable, but inspect it carefully:

- `isHandleKillHero` is false by default.
- no `healthText` assignment was found in the YAML scan.
- hit collider is smaller: `1.5 x 1.5`.
- set these manually if this is the prefab used in the creative.

Required boss prefab components:

- `BossUnit`
- `Animator`
- `AnimationComponent`
- `HitComponent`
- `HealthComponent`
- `EffectComponent`
- optional `DropCurrencyEffect`
- optional `BossWeapon_1` through `WeaponPrefab`
- `HandTransform` assigned if the boss uses a weapon visual
- `hpBarRenderer` assigned
- `healthText` assigned if numeric HP text is needed

BossUnit inspector setup:

- `EntityType`: `Boss`
- `waitAttackAnimation`: match the attack clip timing, usually `0.5` to `1`
- `isHandleKillHero`: enable if boss collision should remove player cards
- `isKillHeroAsPercent`: enable for percentage-based removal
- `heroToRemain`: if percentage mode is on, use percent value such as `70`; otherwise use remaining card count
- `despawnDelayAfterWheelCollision`: delay after boss reaches/attacks player before despawn
- `WeaponPrefab`: optional visual only for this melee playable unless `EnemyManager.enableRangedWeaponAttacks` is intentionally enabled
- `HandTransform`: boss hand/weapon holder child
- `hpBarRenderer`: HP bar foreground/progress sprite
- `healthText`: TMP text above boss, optional but recommended

HealthComponent setup:

- `maxHealth`: boss HP for this creative.
- `currentHealth`: should match `maxHealth` on prefab, or use a content override.
- `IsImmortal`: keep false unless the boss is only an unkillable collision threat.
- `OnTakeDamage`: optional drop/effect per hit.
- `OnDie`: optional reward/drop effect on death.

HitComponent setup:

- `shapeType`: use box/capsule style matching the boss body.
- `colliderSize`: large enough to cover the visible boss.
- `isCustomCaster`: usually false unless using a separate hit transform.
- Keep root transform as the registered hit transform unless there is a specific gameplay reason.

BossWeapon setup:

- `EntityType`: `EnemyWeapon`
- `damage`: amount dealt to player/characters.
- `targetMask`: must include player-facing targets used by the current playable.
- `removeOnHit`: true for single-hit thrown/projectile behavior.
- For the requested melee-only flow, leave enemy ranged attacks disabled on `EnemyManager`.

ContentDataSO setup for boss:

- Add a `SpawnableObject` entry using `Boss_Arena_1.prefab` or `Boss_1.prefab`.
- Position it near the end of the wave path.
- Set `PositionOffset.x` for lane placement.
- Set `Scale` to match the creative framing.
- Add `HealthComponentOverride` or use fallback fields:
  - `overrideMaxHp = true`
  - `maxHp = desired boss HP`
- After Unity validates the asset, `HasBoss` should become true.
- `GetBossObject()` should return the boss entry.

Scene setup for boss:

- Keep `PlayableWaveDefenseEntitySystem` enabled or allow it to auto-create.
- Ensure `GameplayManager.StartGame()` runs after content generation so boss is registered with the wave runtime.
- Ensure `CollisionSystem`, `CombatSystem`, and player attack/projectile systems are active.
- Ensure the player/wheel has enough initial cards if `isHandleKillHero` removes units by percent.
- If a boss HP UI is desired outside the prefab bar, subscribe to `BossUnit.OnHealthChanged`.

Manual boss test checklist:

- Boss spawns from the content asset.
- Boss moves toward the player like a large enemy.
- Boss homes toward the player when inside `PlayableWaveDefenseEntitySystem.attractionThreshold`.
- Player attacks/projectiles damage boss.
- Boss HP bar and optional HP text update on damage.
- Boss death despawns once and optionally drops reward.
- Boss reaching the army plays melee attack animation.
- If `isHandleKillHero` is enabled, player cards are removed according to `heroToRemain`.
- Boss unregisters from movement after army melee collision and does not keep sliding through the player.
- Luna/Web build has no missing script or source manager errors.

## ContentDataSO setup

For a playable WaveDefense creative, content entries should be configured like this:

- static SoldierBall tower: SoldierBall prefab, `IsStopMove = true`, `SoldierBallOverride`, optional `HealthComponentOverride`;
- moving fire soldier pickup: `StatModifierGate` prefab, `EntityType = MovingGate`, `Data.Type = Character`, `Value = 1`, `FireGateOverride`;
- enemy object that should home toward player: `EntityType = Enemy`;
- boss / big enemy: `EntityType = Boss`, `BossUnit`, `HealthComponentOverride` or fallback max HP override;
- finish/milestone object: keep `EntityType = FinishTower`; SoldierBall also uses `FinishTower` now, and `MapContentGenerator` skips SoldierBall when detecting the real final milestone.

## ContentData scene tracker setup

Add `ContentDataSceneTracker` to either the content root object or the same object as `MapContentGenerator`.

Inspector setup:

- `targetContentData`: the SO to overwrite.
- `contentRoot`: parent containing generated/prebaked `ItemUnit` children.
- `includeInactive`: enable if hidden lane objects should be captured too.
- `applyPrefabInstanceOverrides`: enable only when scene prefab edits should be pushed back to prefab assets.
- `newAssetPath`: target path when creating a new SO from the scene.

Workflow:

- Place and tune objects in the scene.
- Right-click the tracker component menu and run `Capture Scene To Target ContentDataSO`.
- Inspect the SO order after capture; objects are sorted by Z.
- Enter play mode; prebaked objects should receive matching overrides from the SO before initialization.

Recommended content asset to inspect first:

- `Assets/_Game/Playables/Era 1_T2/WaveDefense_S1 L5.asset`

## Manual scene checklist

- Open the playable scene.
- Ensure `GameplayManager.playableContent` points to the intended WaveDefense content asset.
- Ensure all imported prefabs have no missing scripts.
- Correct imported SoldierBall `EntityType` to `FinishTower`.
- Correct fire soldier `EntityType` to `MovingGate`.
- Assign `SoldierBallOverride` and `FireGateOverride` entries in the content asset.
- Enter Play Mode and start the playable.
- Confirm generated wave objects move toward the player.
- Confirm static SoldierBall stays still when `IsStopMove = true`.
- Confirm SoldierBall HP text updates when damaged.
- Confirm SoldierBall reward applies only when HP reaches 0.
- Confirm FireSoldier adds exactly one current-tier character on collision.
- Confirm characters do not attack or throw at FireSoldier.
- Confirm enemy and boss only attack by melee contact.
- Confirm no Challenge manager, WaveDefense config, or source-only singleton errors appear in Console.
- Build Luna/Web and verify the same flow there.

## Verification da chay

Command-line build of the playable project completed successfully:

- Project: `E:\GitProjects\playable-mob-era\Assembly-CSharp.csproj`
- Result: success
- Remaining output: warnings only, mostly pre-existing unused fields or inherited member hiding warnings.
- Re-run after Boss / Big Enemy migration: success, warnings only.
- Re-run after Army-only / FireSoldier / SoldierBall logic migration: success, warnings only.
- Editor assembly build after adding `ContentDataSceneTracker`: success.
- Re-run after WallBreakable MovingGate blocker and tracker improvements: runtime success, editor assembly success.

## Riem ro con lai

- Imported prefabs may still carry source enum values. Correct inspector values manually even though SoldierBall has a runtime guard.
- Luna/Web should be checked after Unity regenerates `.csproj` and `.meta` files for newly added scripts.
- `ContentDataSceneTracker.applyPrefabInstanceOverrides` can modify prefab assets. Use it deliberately; for placement-only capture, keep it disabled.
