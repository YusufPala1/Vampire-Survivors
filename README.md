# VampireSurv

A 2D top-down **Roguelike Survival** prototype built in **Unity (C#)**,
engineered with a decoupled **Manager–Element architecture**,
**Single-Responsibility** entity components, and a **ScriptableObject-driven**
upgrade card system.

## Gameplay & Core Mechanics
* **Auto-Attack & Multi-Weapon Arsenal:** Continuous directional firing
  paired with unlockable weapons including orbital `Ninja Star` blades and
  periodic `Laser Gun` & `Bomb Thrower` beams.
* **Card-Based Level-Up & Rarity System:** Collecting XP gems triggers a
  level-up draft presenting randomized upgrade cards across rarity tiers
  (stat boosts, cooldown reduction, magnet range, movement speed, healing,
  and new weapons).
* **Live Hero Stats Tracking:** Real-time `HERO STATS` inspector displaying
  player level, max health, weapon damage/cooldown metrics, magnet range,
  speed, and kill count.
* **Waves, Bosses & Destructibles:** Escalating enemy waves (`CEnemy`,
  `TEnemy`, `TBoss`) alongside breakable crates (`Box` / `Chest`) that
  drop health pickups.

## Software Architecture
The codebase avoids monolithic scripts by combining **centralized system
managers**, **modular entity components**, and **polymorphic ScriptableObjects**:

* **Managers & Spawners (System Layer):**
  * `GetInfoManager` & `GarbageManager`: Centralizes cross-system state
    queries and manages runtime object/drop cleanup.
  * `XPManager`: Controls experience progression, magnetic gem attraction,
    and level-up triggers.
  * **Dedicated Spawners:** `EnemySpawner`, `BossSpawner`, `ChestSpawner`,
    `XpSpawner`, `HealthSpawner`, and `MagnetSpawner` isolate spawn timing
    and wave scaling.
  * **UI Controllers:** `LevelUpPanel`, `CardUI`, `CardScript`,
    `PlayerStats`, and `HealthBar` synchronize HUD and card drafts via
    event-driven updates.
* **Elements (Modular Entity Layer):**
  * **Player Composition:** Split into single-responsibility scripts
    (`PlayerMovement`, `PlayerDirection`, `Fire`, `PlayerHealth`,
    `PlayerXP`, `CollectXp`).
  * **Enemies, Projectiles & World Objects:** Self-contained prefab
    components for enemy AI/combat/health, `Bullet`, `NinjaStar`,
    `LaserGun` (`EffectController`), and destructible drops.
* **Data-Driven Design (ScriptableObjects):**
  * **Polymorphic Card Hierarchy:** `BaseCardData` extended by
    `BoostCardData` and `WeaponCardData` allows adding new upgrades,
    rarities, and weapons without modifying core UI or gameplay code.
  * **Entity Config Assets:** Separate ScriptableObject definitions for
    Enemies, Player stats, Destructibles, and XP tiers (`SmallXp`,
    `MediumXp`, `HugeXp`).

## Project Structure
```text
Assets/VampireSurv/
├── Prefabs/            # Modular Card, Enemy, Projectile, XP & Drop prefabs
├── Scriptable/         # ScriptableObject assets (Cards, Enemy, Player, XP)
└── Scripts/
    ├── Camera/         # Camera tracking and framing
    ├── Destroyable/    # Breakable boxes and collectible drop logic
    ├── Enemy/          # Modular enemy movement, combat & health
    ├── GameManagement/ # GetInfoManager, GarbageManager & Spawners/
    ├── Helpers/        # ClickDetector, SceneHelper
    ├── Player/         # Movement, Direction, Fire, Health, XP, CollectXp
    ├── Projectile/     # Bullet, NinjaStar, LaserGun/
    ├── Scriptable/     # BaseCardData, BoostCardData, WeaponCardData, XpData
    ├── UI/             # HealthBar, LevelUpPanel, CardUI, PlayerStats
    └── XP/             # XPManager, NStar
```
