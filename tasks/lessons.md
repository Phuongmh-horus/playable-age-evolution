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
