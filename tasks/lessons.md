# Lessons Learned

## 2026-07-17: Resources.Load is unreliable on Luna/WebGL
**Pattern**: Never use `Resources.Load<T>(path)` in code that must work on Luna/WebGL playable ad builds. Luna strips assets that aren't hard-referenced in serialized fields (ScriptableObject, MonoBehaviour). String-based dynamic loading will silently fail or return wrong assets.
**Rule**: Always use hard-reference `[SerializeField]` fields for assets needed on Luna. If a previous fix introduces `Resources.Load` as a "Luna compatibility fix", it is WRONG — remove it immediately.

## 2026-07-17: Pool systems must cache prefab references per key
**Pattern**: When implementing a local object pool keyed by tier/type, always cache the original prefab reference alongside the pool. When the pool is empty and needs to Instantiate, the cached prefab ensures the correct asset is used regardless of the caller's context.
**Rule**: `_cachedPrefabs[tier] = resolvedPrefab` during prewarm. `SpawnWeapon` checks `_cachedPrefabs[tier]` first before using the `fallbackPrefab` parameter.

## 2026-07-16: Always track lastFrameX for input even before game starts
**Pattern**: Input delta calculations must continuously update their baseline (`_lastFrameX`) even when the game hasn't started. Otherwise the first frame after start sees a massive delta jump.

## 2026-07-16: autoAddHitTextFlyEffectAtRuntime causes double effects
**Pattern**: When a prefab already has a `HitTextFlyEffect` component on a child, the parent's `autoAddHitTextFlyEffectAtRuntime = true` will add a SECOND one at runtime, causing duplicate damage text.
**Rule**: Set `autoAddHitTextFlyEffectAtRuntime = false` in Awake for any item that already has the component in its prefab hierarchy.

## 2026-07-20: Wheel-collision visuals must finish before despawn
**Pattern**: Visual effects such as `EffectType.Land` or a scale pulse need to run before the object is despawned/disposed; otherwise the effect is skipped or cut short.
**Rule**: Trigger the visual effect first, then delay the despawn call long enough for the animation to complete.

## 2026-07-27: Preview state and committed state must never both advance progression
**Pattern**: In coupled gameplay/UI flows like upgrade gates, craft queues, or card systems, a preview animation may temporarily advance visible level/progress, but the final commit step must only apply gameplay data once. If both preview and commit mutate the same progression state, levels, visuals, and rewards drift out of sync.
**Rule**: Trace the full end-to-end flow before patching. Decide which method owns preview state, which method owns committed state, and never increment the same level twice across those phases.

## 2026-07-27: Keep milestone granularity aligned with the original system contract
**Pattern**: When a system intentionally emits coarse milestones (for example, only when equipped/top-tier changes), do not silently increase milestone granularity inside core state code just to satisfy a visual bug. That couples data flow to presentation and makes later tuning harder.
**Rule**: Preserve the original milestone contract in gameplay logic. Fix visual ordering bugs inside the visual diff/animation layer unless the gameplay contract itself is proven wrong.

## 2026-07-27: For gate-upgrade flows, compute the spend plan first and drive visuals from that plan
**Pattern**: When road stretch, card reveals, and upgrade timing all depend on the same gold spend, resolving them live frame-by-frame causes drift and hard-to-reason bugs.
**Rule**: Simulate the full spend outcome first, then reuse that single plan to drive road length, progress bars, and upgrade reveal timing.

## 2026-07-27: Respect presentation ownership boundaries in UI-driven gameplay flows
**Pattern**: Some UI elements have exclusive ownership rules, like an equipped slot that should only be fed by merge transitions, or a gate canvas that should only be visible inside a trigger window. If generic fill logic touches those elements, the presentation breaks even when gameplay data is correct.
**Rule**: Treat special UI owners explicitly in code. Do not let bulk fill/refresh logic write to presentation targets that are meant to be driven by a narrower transition source.
