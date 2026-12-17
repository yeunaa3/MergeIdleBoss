# Copilot Instructions — Merge Idle Boss (Unity 2D C#)

> **LƯU Ý (2026-12-11):** Dự án đã chuyển sang cấu trúc theo **AOGremake** (1 scene, `Assets/Script/Core` + `Assets/Script/MergeBoss`, prefab UI trong `Resources/UI`, mở UI qua `WorldMessenger`/`UIScope`, Core tự viết không dùng ZBase). **`AGENTS.md` là nguồn đúng**; phần dưới đây (namespace `Runtime.*`, ZBase, `_Game`) là kế hoạch cũ.

## Project Overview
Unity 6.3 LTS (`6000.3.x`) **2D Portrait (`1080×1920`)** Merge Idle Boss game, built on the core infrastructure extracted from `../idle-zombie-outpost/Eatventure`.
Always read `AGENTS.md`, `docs/ARCHITECTURE.md`, and `docs/GAME_DESIGN_TBD.md` before implementing new features.

## Core Namespaces & Folder Structure
- Root namespace: `Runtime.*`
- `Assets/_Game/Scripts/Runtime/`:
  - `_Core/` — Adapters (Json, Hash), Helpers (Number/Time/UI extensions), `PoolManager`
  - `_Constant/` — Constants, Addressable keys, Enums
  - `_PubSub/` — `WorldMessenger` and scoped message structs
  - `_Manager/` — `GameManager`, `TimeManager`, `UIManager`, `AudioManager`
  - `DataConfig/` — `DataConfigManager` + `SerializedScriptableObject` configs
  - `DataPlayer/` — `SaveLoadManager`, `PlayerData`, `BasePlayerComponent`, `*Operation` classes
  - `Gameplay/` — `MergeGameplayManager`, `Stats`, `Board`, `Input`, `Combat`, `Boss`, `Upgrades`, `Offline`
  - `UI/` — `ZBase.UnityScreenNavigator` screens, modals, sheets

## Mandatory Patterns

### 1. Singletons (`ZBase.Foundation.Singletons`)
```csharp
var saveLoad = Singleton.Of<SaveLoadManager>();
var timeManager = SingleBehaviour.Of<TimeManager>();
```

### 2. Scoped PubSub (`WorldMessenger`)
```csharp
// Publish
WorldMessenger.Publisher.Scope<MergeBoardScope>(default)
    .Publish(new TowerMergedMessage(fromSlot, toSlot, newTier));

// Subscribe & Dispose
_subscriptions.Add(
    WorldMessenger.Subscriber.Scope<MergeBoardScope>(default)
        .Subscribe<TowerMergedMessage>(OnTowerMerged)
);
```

### 3. Config Loading (`DataConfigManager` + Addressables)
```csharp
public class TowerConfig : SerializedScriptableObject, IShouldConvertConfig
{
    public void Convert() { /* Parse BigInteger & build lookup tables */ }
}

await _dataConfigManager.Load<TowerConfig>();
var config = _dataConfigManager.GetData<TowerConfig>();
```

### 4. Async (`UniTask` only — No Coroutines)
```csharp
public async UniTaskVoid SpawnFlowAsync(CancellationToken ct)
{
    await UniTask.Delay(TimeSpan.FromSeconds(0.5f), cancellationToken: ct);
}
```

### 5. UI (`ZBase.UnityScreenNavigator`) & Buttons
- Inherit `BaseScreen`, `BaseModal<TData>`, `BaseSheet`.
- Always use `SetClickListener` instead of `onClick.AddListener` / `RemoveAllListeners`:
```csharp
_upgradeButton.SetClickListener(OnUpgradeClicked);
```

### 6. Timers & Updates
- Implement `IUpdateTime` and register with `TimeManager` for periodic gameplay ticks (auto-spawn, combat cooldowns, online heartbeat).

### 7. 2D Performance & Big Numbers
- Use `System.Numerics.BigInteger` for Gold, HP, Damage, Costs.
- Do NOT use `Rigidbody2D` physics for tower projectiles; animate with deterministic math/DOTween and pool via `PoolManager`.
- Use `ZString` for hot-path UI text formatting (damage popups, timers, gold counters).
