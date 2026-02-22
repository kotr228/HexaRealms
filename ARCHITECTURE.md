# HexaRealms — Architecture Overview (v2.0)

**Engine:** Unity 6 / C#
**Genre:** Turn-Based Strategy + RPG
**Grid:** Hexagonal (flat-top, cube coordinates)
**Platforms:** Windows, Android, iOS

---

## Folder Structure

```
Assets/
├── Scripts/
│   ├── Core/          — GameManager, EventBus, StateMachine, SaveSystem
│   ├── Grid/          — HexCoordinates, HexCell, HexGrid, HexPathfinding
│   ├── Units/
│   │   ├── Races/     — RaceDefinitions (enums: RaceType, UnitTier, DamageType …)
│   │   ├── AI/        — BattleAI (greedy turn logic for enemy units)
│   │   ├── UnitBase.cs
│   │   ├── UnitStats.cs
│   │   └── UnitFactory.cs
│   ├── Combat/        — BattleManager, TurnManager, CombatAbility, StatusEffect
│   ├── Heroes/        — Hero, HeroStats, HeroSkill, HeroInventory, Artifact
│   ├── Cities/        — City, Building
│   ├── WorldMap/      — WorldMapManager, ResourceNode
│   ├── Economy/       — ResourceType, ResourceManager
│   ├── UI/
│   │   ├── UIManager.cs
│   │   └── Panels/    — BattleHUD, WorldMapHUD, CityHUD
│   └── Data/
│       └── ScriptableObjects/ — UnitData, UnitAbilityData, HeroData,
│                                HeroSkillData, ArtifactData, BuildingData,
│                                RaceRegistry
├── Prefabs/
├── Scenes/            — MainMenu, WorldMap, Battle, City
├── Resources/         — Runtime-loaded SOs (Units/, Races/, Heroes/)
├── Art/
├── Audio/
├── Animations/
├── Materials/
└── Shaders/
```

---

## System Architecture

### 1. Core
| Class | Role |
|---|---|
| `GameManager` | Singleton. Holds refs to all subsystems. Entry-point for state changes. |
| `EventBus` | Generic pub/sub. Decouples systems (no direct references). |
| `GameStateMachine` | Manages: MainMenu → WorldMap ↔ Battle / City. |
| `SaveSystem` | JSON serialize/deserialize via `GameSaveData`. |

### 2. Grid
| Class | Role |
|---|---|
| `HexCoordinates` | Cube-coordinate struct. Distance, ring, line-of-sight, world↔hex conversion. |
| `HexCell` | MonoBehaviour on each tile. Terrain type, passability, unit occupancy. |
| `HexGrid` | Grid instantiation, cell lookup, neighbour queries, highlight helpers. |
| `HexPathfinding` | Static A\* path-find + reachable-cell flood-fill. |

### 3. Units
| Class | Role |
|---|---|
| `UnitBase` | Runtime stack. Damage model (stacked HP), status effects, turn lifecycle. |
| `UnitStats` | All numeric attributes. Derived: TotalCurrentHp, TotalMaxHp. |
| `UnitFactory` | Spawns unit GameObjects from `UnitData` SO. |
| `RaceDefinitions` | Enums: `RaceType`, `UnitTier`, `UnitGrade`, `DamageType`, `MovementType`, `AttackType`. |
| `BattleAI` | Simple greedy AI: attack weakest reachable enemy, move toward nearest. |

### 4. Combat
| Class | Role |
|---|---|
| `BattleManager` | Orchestrates a fight: spawn → turn loop → win check. HoMM-style damage formula. |
| `TurnManager` | Initiative-based queue. Supports Wait, morale double-turns. |
| `CombatAbility` | Executes ability data at runtime (proc chance, status application, lifesteal). |
| `StatusEffect` | Ticks per turn: Poison, Burn, Stun, Fear, Root, Curse, Regen, etc. |

### 5. Heroes
| Class | Role |
|---|---|
| `Hero` | World-map mover + battle commander. XP, level-up, skills, army. |
| `HeroStats` | Attack / Defence / SpellPower / Knowledge / MovementBonus / Morale / Luck. |
| `HeroSkill` | Learned skill with level (Basic/Advanced/Expert). Applies stat deltas. |
| `HeroInventory` | Equipped artifact per slot + backpack. |
| `Artifact` | Equip/unequip applies stat bonuses from `ArtifactData`. |

### 6. Cities & Buildings
| Class | Role |
|---|---|
| `City` | Owns building tree, garrison, weekly cycle (unit growth + income). |
| `Building` | Checks prerequisites + costs, publishes `OnBuildingBuilt` event. |

### 7. World Map
| Class | Role |
|---|---|
| `WorldMapManager` | Day/week timer, hero movement routing, weekly income trigger. |
| `ResourceNode` | Capturable mine/sawmill/quarry/cavern. Yields resource each week. |

### 8. Economy
| Class | Role |
|---|---|
| `ResourceManager` | Tracks Gold / Wood / Stone / Crystal. CanAfford / Spend / Add. |
| `ResourceType` | Enum + `ResourceAmount` struct + `ResourceSnapshot` (save). |

### 9. UI
| Class | Role |
|---|---|
| `UIManager` | Show/hide panels by `PanelType`. Stack-based navigation. |
| `BattleHUD` | Round counter, active unit portrait, Defend / Wait / Surrender buttons. |
| `WorldMapHUD` | Resource bars, Day/Week label, End Day button. |
| `CityHUD` | Building list (build buttons), unit hire list. |

### 10. Data (ScriptableObjects)
| SO | Purpose |
|---|---|
| `UnitData` | Static unit definition: stats, cost, abilities, prefab. |
| `UnitAbilityData` | Ability definition: trigger, effect value, proc chance, flags. |
| `HeroData` | Hero identity, base stats, growth, starting army/skills. |
| `HeroSkillData` | Skill identity + per-level stat bonuses. |
| `ArtifactData` | Artifact slot, rarity, stat bonuses, cost. |
| `BuildingData` | Build cost, prerequisites, weekly income, unit dwelling link. |
| `RaceRegistry` | Groups 9 UnitData + heroes + buildings for one subrace. |

---

## Races & Subraces

| # | Race | Subrace A | Subrace B |
|---|---|---|---|
| 1 | Імперія Сонця (Люди) | Орден Світла | Вільні Барони |
| 2 | Смарагдове Братство (Ельфи) | Лісові Ельфи | Темні Сородичі |
| 3 | Легіон Хаосу (Демони) | Пекельні Споріднені | Пожирачі Душ |
| 4 | Гірські Книжники (Дворфи) | Майстри Сталі | Техноманти |

Each subrace has **9 unit tiers**, each with a **base** and **upgraded** variant (18 unit assets per subrace, 144 total).
Unit abilities are defined in `UnitAbilityData` SOs and referenced by `UnitData.Abilities[]`.

---

## Key Design Decisions

- **EventBus over direct references** — `BattleManager`, `ResourceManager`, `UIManager` never reference each other directly; they communicate through typed events.
- **ScriptableObject-driven data** — all game balance lives in SOs editable in the Unity Inspector without touching code.
- **HoMM-style stack damage** — a stack's HP depletes from the top creature down; the stack count decreases as creatures die.
- **Initiative-based turns** — `TurnManager` sorts all stacks by `Initiative` at round start; higher initiative acts first.
- **Flat-top hex cube coordinates** — `HexCoordinates` uses the standard cube system; offset coordinates for display only.
- **A\* pathfinding** — reuses `HexCell.GCost/HCost/Parent` fields; cleared before each query (no per-frame allocation).
