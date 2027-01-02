# Deferred guilt-drop persistence contract

Status: **GO** for ticket #27 under parent spec #22. This document is the
go/no-go gate before implementation tickets add production deferral behavior.

This contract is written against the decompiled Blasphemous 1 `Assembly-CSharp`
used by this workspace (the source configured for `blasphemous-modding-helper`,
`full_source_code_path` / `lightweight_source_code_path`) and the referenced
`Blasphemous.ModdingAPI` `3.0.1` checkout. File paths and line numbers below
identify the inspected evidence. Runtime/manual verification of pending drops
is still required by the later implementation tickets; it is not claimed here.

## 1. Decision and mechanism

**Feasible (go).** A newly generated, unlinked guilt drop can stay pending
across saves, reloads, and target-scene loads without changing the game's save
schema, without deleting its record, and without changing reward or link rules.

The pending state is carried in the existing serialized `GuiltManager.GuiltDrop.id`
string as a reversible envelope:

```text
canonical id (generated once by AddDrop): <Guid.NewGuid().ToString()>
pending id: QOC-PENDING-<canonical id>
```

`QOC-PENDING-` contains letters that cannot occur in the hyphenated hexadecimal
GUID produced by `Guid.NewGuid().ToString()`, so a vanilla/pre-fix record can
never be mistaken for a pending record. The canonical GUID is retained verbatim
as the suffix. Recognizing a pending record means checking the prefix, stripping
it, and verifying that the suffix is the canonical 36-character D-format GUID.
A malformed or foreign value is not treated as pending. Resolving a pending
record restores `drop.id` to exactly the original canonical GUID before vanilla
instantiates it.

`id` is the only protected marker:

- No field is added to `GuiltManager.GuiltDrop` or `GuiltPersistenceData`; `id`
  is already a persisted public string (`GuiltManager.cs:439-458`).
- No game or mod save file other than the vanilla save is written; no sidecar,
  ModdingAPI persistence, config schema, or ordering contract between files is
  introduced.
- The marker lives inside the same record that owns the guilt state, so vanilla
  snapshots, autosaves, backups, copied saves, and save rollback cannot separate
  the pending classification from the record it describes.
- Only the record's own identifier is wrapped, and only for a newly generated
  unlinked drop. `linkedIds` and `isLinked` are never used as storage. Section 5
  proves that no existing link identifier or link rule is affected.

## 2. Runtime lifecycle that matters

All paths below are relative to `Assembly-CSharp/`.

### Generation and linking

- `GuiltManager.OnPenitentDead()` (`Framework/Managers/GuiltManager.cs:59-76`)
  calls `AddDrop()` when the level's guilt configuration permits generation and
  the Penitent has guilt (`:61-63`). Tears are moved out of the Penitent only
  after `AddDrop()` (`:64-68`).
- `GuiltManager.AddDrop()` (`Framework/Managers/GuiltManager.cs:241-308`):
  - Returns `null` at the maximum drop count (`:243-246`).
  - With `DropSingleGuilt`, resets existing guilt before adding the next record
    (`:247-250`).
  - Allocates `drop.id = Guid.NewGuid().ToString()`, checking only existing
    record ids for uniqueness (`:251-256`).
  - Chooses the intended position: explicit level override in the current scene
    (`:257-261`), stored `LastSafeGuiltPosition`/level/cell (`:262-273`), or the
    global fallback `(-513, 11)` in `D01Z02S01` (`:262-267`).
  - Ensures `drop.cellKey` from the target scene or the player's current cell
    (`:274-292`).
  - Links the new drop to the first older unlinked drop in the same scene whose
    distance is within `MaxDistanceToLink`: the **new** drop gets
    `isLinked = true`, and the new drop's plain canonical `id` is appended to
    the older drop's `linkedIds` (`:293-305`). The older drop's id is not copied
    anywhere.
  - Appends the new record to `guiltDrops` (`:306`) and returns it (`:307`).
- Other production-equivalent entry points are `AddGuilt()`
  (`GuiltManager.cs:214-219`), which calls `AddDrop()` and then immediately
  `InstanciateDrop(drop)` and `UpdateGuilt(true)`, and `DEBUG_AddAllGuilts()`
  (`:222-228`), which only calls `AddDrop()` repeatedly. Every new record passes
  through `AddDrop()`.

### Persistence snapshot and save

- `GuiltManager.GetCurrentPersistentState()` (`GuiltManager.cs:342-351`) returns
  a `GuiltPersistenceData` holding
  `new List<GuiltDrop>(this.guiltDrops)` plus the three global guilt flags. The
  record objects, including their `id` strings, are serialized unchanged.
- `PersistentManager.SaveSnapShot()` (invoked by `SaveGame(int, bool)` at
  `Framework/Managers/PersistentManager.cs:137-150`) collects manager state
  through that method, and `SaveGame_Internal(int)` (`PersistentManager.cs:514-536`)
  serializes the snapshot with `fsSerializer` to the slot's vanilla `.save`
  file. The marker is an ordinary string value inside the native `GuiltDrop`
  record; no save-format change is needed.
- `PersistentManager.OnBeforeLevelLoad()` (`PersistentManager.cs:318-335`) also
  takes a snapshot before a level change, so a pending marker survives that
  automatic save in the same way.
- `BackupSlot()` and `RestoreBackup()` (`PersistentManager.cs:402-441`) copy or
  restore the complete vanilla `.save` (and its internal save directory). A
  marker saved while pending is restored with its record; a marker that was
  already resolved was restored to its canonical GUID before save, so a backup
  restores the state that is actually in the vanilla file with no companion
  file to desynchronize.

### Reload, restoration, and target-scene loading

- `PersistentManager.LoadGame(int)` (`PersistentManager.cs:176-187`) calls
  `LoadGameWithOutRespawn(slot)` and, on success, resets the enemy spawner and
  calls `SpawnManager.Respawn()`.
- `LoadGameWithOutRespawn(int)` (`PersistentManager.cs:190-208`) calls
  `Core.Logic.ResetAllData()` (clearing old guilt state through
  `GuiltManager.ResetPersistence()`), loads the vanilla snapshot into
  `currentSnapshot`, applies the backup fallback if needed, and calls
  `LoadSnapShot(currentSnapshot, string.Empty, true, ...)`.
- `GuiltManager.SetCurrentPersistentState()` (`GuiltManager.cs:354-368`) copies
  the restored `guiltDrops` list, filling a missing `cellKey` from the position
  (`:358-364`), and restores the global guilt flags. It does not alter `id`;
  pending markers survive restoration as-is. Restored records never call
  `AddDrop()`.
- On level activation, `LevelManager` first calls
  `Core.Persistence.OnLevelLoaded(...)` (`Framework/Managers/LevelManager.cs:399`),
  which applies the snapshot, and only then raises `LevelManager.OnLevelLoaded`
  (`:400-403`). `GuiltManager.OnLevelLoaded()` (`GuiltManager.cs:79-85`) loops
  over every `guiltDrops` entry and calls `InstanciateDrop(drop)`.
- `GuiltManager.InstanciateDrop(GuiltManager.GuiltDrop)` (`GuiltManager.cs:311-318`) is the
  single materialization boundary for fragment objects. It instantiates
  `guiltConfig.dropPrefab` at `drop.position` and binds `InteractableGuiltDrop`
  with `drop.id` only when `drop != null && !drop.isLinked &&
  drop.scene == Core.LevelManager.currentLevel.LevelName`. A pending record
  whose target scene is not active is not materialized. The next time its target
  scene becomes active, the same loop offers it again for evaluation.

### Later collection and removal

- A materialized fragment is an `InteractableGuiltDrop` bound to its owning
  record's final canonical `id` (`InstanciateDrop`, `GuiltManager.cs:315-316`).
  On use, `InteractableGuiltDrop.OnUsePost()`
  (`Tools/Level/Interactables/InteractableGuiltDrop.cs:67-81`) calls
  `Core.GuiltManager.OnDropTaken(this.dropId)` (`:73`) and triggers the normal
  recovery effect. `GuiltDropRecover.TriggerEffect()` / `GiveGuiltBonus()`
  (`Gameplay/GameControllers/Penitent/Effects/GuiltDropRecover.cs:23-50`) is
  untouched.
- `GuiltManager.OnDropTaken(string ID)` (`GuiltManager.cs:88-134`) finds the
  record by exact `id` and current scene (`:90`), removes every linked record
  named by its `linkedIds` (`:93-117`), removes the parent record (`:119`), and
  calls `UpdateGuilt(false)` (`:120`). Because the pending marker is removed
  before the GameObject receives `drop.id`, this lookup matches the canonical
  record id exactly as vanilla does.
- A pending record has no `InteractableGuiltDrop`, so it cannot be collected or
  removed by collection. The game's own `ResetGuilt()` (`GuiltManager.cs:197-211`)
  clears `guiltDrops` and destroys live interactables; a pending marker then
  disappears with its record. `ResetPersistence()` (`:333-339`) and restoration
  replace or clear the list through vanilla paths. No adapter-owned collection
  or deletion is needed.

## 3. Adapter contract

The adapter is a thin runtime hook pair in the mod assembly. `BlasMod`'s
constructor applies all Harmony patches in the mod assembly with
`new Harmony(id).PatchAll(GetType().Assembly)` (`BlasMod.cs:156-161` in the
ModdingAPI 3.0.1 checkout); ModdingAPI itself patches private game methods by
name (for example `PersistencePatches.cs:12-16`), so the private
`GuiltManager.AddDrop` and `GuiltManager.InstanciateDrop` methods are reachable
without changing ModdingAPI. The deterministic resolver and scene gathering
described by the parent spec remain the only place placement rules live.

### 3.1 Marking at the new-generation boundary

Use a postfix on `GuiltManager.AddDrop()` reading its returned record:

1. If the result is `null`, do nothing.
2. If `PreventUnreachableGuiltDrops` is `false`, do nothing (vanilla path).
3. If `result.isLinked` is `true`, do nothing. A newly generated linked drop
   has no independently instantiated fragment and its id, link data, and
   position are left exactly as vanilla produced them.
4. Otherwise (an unlinked record created while the setting is enabled), replace
   `result.id` once with `QOC-PENDING-` followed by the existing canonical GUID.
   Do not change `scene`, `position`, `cellKey`, `linkedIds`, `isLinked`, the
   drop list, the global guilt flags, or `DroppedTears`.

The postfix only classifies the record as protected-pending; it does not run
the resolver and does not guess geometry. If the target scene is already active,
the normal materialization call follows (immediately for `AddGuilt()`, at the
next level activation for a death-generated drop). If the target scene is not
active, the marked record remains pending in memory and in every save until a
later placement attempt for that scene.

### 3.2 Recognizing, validating, and materializing at `InstanciateDrop`

Use a Harmony prefix on the private `GuiltManager.InstanciateDrop(GuiltDrop drop)`
that returns `false` to skip the original method and `true` to let vanilla
materialize once. The prefix runs before the original body and has the final say
over whether that body executes.

1. If `PreventUnreachableGuiltDrops` is `false`, return `true` immediately.
   No recognition, validation, relocation, suppression, or marker rewrite occurs.
2. If `drop` is `null`, or its `id` does not carry the well-formed pending
   envelope, return `true` untouched. This is the entire path for pre-fix
   persisted records and for protected records that were already resolved and
   saved under their canonical id. They never enter the resolver or any rewrite.
3. For a well-formed pending record:
   - If `drop.isLinked` is unexpectedly `true`, do not validate or rewrite it;
     return `true` (vanilla itself does nothing for linked drops).
   - If `drop.scene != Core.LevelManager.currentLevel.LevelName`, the target
     scene is not active. Leave the marker and all fields unchanged and return
     `false`.
   - Otherwise the target scene is active and this is a legitimate placement
     opportunity. Inside a `try` block, gather fresh runtime facts for the
     active target scene (actual prefab pickup trigger and base anchor, actual
     Penitent standing footprint, hazards over their full cycles, moving-support
     sweeps, level/camera bounds, separately recorded player-reached anchors,
     and eligible doors, per parent spec #22) and call the deterministic
     resolver with the active setting, the record's intended candidate
     (`drop.position`), and a newly captured scene snapshot.

   Apply exactly one resolver decision:

   - **Keep**: change nothing except restoring `drop.id` to its canonical GUID;
     return `true`. Vanilla creates the fragment at the unchanged intended
     position with the original canonical id.
   - **Relocate**: set `drop.position` to the resolver's final valid position and
     set `drop.cellKey` to the matching non-null map cell for that target scene
     and final position; then restore `drop.id` to its canonical GUID and return
     `true`. Vanilla creates the fragment at the corrected canonical position
     and binds the canonical id. Future saves, map marks, map icons, and future
     `AddDrop` link-distance checks read those updated fields.
   - **Defer**: leave the pending envelope and every record field
     (`scene`, `position`, `cellKey`, `linkedIds`, `isLinked`) unchanged, emit
     the deterministic diagnostic reason, and return `false`. No prefab,
     collider, trigger, or `InteractableGuiltDrop` is created, and the record
     stays in `guiltDrops`.

   Perform marker restoration last, after all coordinate updates, so an
   exception cannot leave a half-applied record. On any adapter/resolver error,
   emit a diagnostic and return `false` while the record still carries its
   pending marker; never crash the vanilla death flow and never fall through to
   an unvalidated instantiation. Missing or indeterminate geometry is handled
   by the resolver as unsafe/Defer, not as acceptance.

This prefix is the only place production deferral is enforced. Because it wraps
`InstanciateDrop`, it also covers `AddGuilt()`'s direct call
(`GuiltManager.cs:217`) and the per-level loop (`:79-85`) without patching
collection, persistence, reward, map, or trap code.

### 3.3 Evaluation opportunities and indefinite pending state

A pending record is evaluated when its target scene is active and the game
offers a new materialization attempt through `InstanciateDrop`: the first such
attempt after generation when the target scene is active, and every later
`OnLevelLoaded` pass while it remains in `guiltDrops`. If the target scene is
not active it stays pending; if the resolver returns Defer it stays pending
indefinitely. No polling, timer, forced teleport, or secondary fallback is part
of this contract. A later legitimate attempt may succeed, or the game's own
guilt reset/collection of a materialized parent may remove the record.

### 3.4 Disabled setting

When `PreventUnreachableGuiltDrops` is `false`:

- `AddDrop` postfix does nothing, so newly generated drops follow the vanilla
  path exactly (including linked drops and invalid placements).
- `InstanciateDrop` prefix returns `true` before recognition, so any record
  still carrying a marker from an earlier enabled session is treated as an
  opaque string by vanilla: it materializes at its stored position and, if
  collected, `OnDropTaken` matches the same wrapped id on both the record and
  the bound interactable. The setting therefore bypasses the resolver and all
  adapter behavior completely.
- Coordinates already corrected while enabled were written to `drop.position`
  and `drop.cellKey` and had their marker removed before save. Disabling never
  rolls them back or rewrites them.
- If protection is later re-enabled while a still-pending record exists, its
  marker is still part of the record and the prefix protects it at its next
  materialization attempt. This follows from keeping the switch a pure bypass.

## 4. Pre-fix records and resolved records are never touched

- A pre-fix record is any record whose `id` is a plain canonical GUID without
  the envelope. It fails recognition at step 3.2.2. Its fields are never
  validated, relocated, normalized, repaired, or rewritten; `InstanciateDrop`
  runs vanilla in full. This includes pre-fix invalid drops, whose existing
  unusable behavior is intentionally preserved.
- A record restored from a save does not pass through `AddDrop()`, so the
  postfix cannot mark old records. Only records observed at generation while
  the setting is enabled can gain the marker.
- A protected record that resolves Keep or Relocate has its marker removed
  before vanilla instantiates it, so its subsequent saved form is an ordinary
  canonical record with already-validated coordinates. On a later reload it is
  treated like any other persisted fragment: never revalidated, relocated, or
  rewritten.
- The marker is part of the record in vanilla saves and their backups, so there
  is no auxiliary ledger that could be missing, stale, restored out of step,
  or left orphaned by deleting a save. A backup rollback to a pending snapshot
  restores the envelope and protection; rollback to a resolved snapshot
  restores its canonical id.

## 5. Reward and link invariants

- **Count and rewards:** the record remains in `guiltDrops` from generation
  onward. `GetDropsCount()` (`GuiltManager.cs:186-194`), the fervour/purge factors
  (`:137-171`), `GetAllDrops()` (`:174-177`), `GetAllCurrentMapDrops()`
  (`:180-183`), drop limits (`:243-246`), and `DropSingleGuilt`
  (`:247-250`) all read the same list and fields with only the record's own id
  wrapped. Deferral adds or removes no record and never changes `DroppedTears`,
  `DropTearsAlongWithGuilt`, `DropSingleGuilt`, or reward values.
- **New linked drops:** the postfix skips every newly generated record with
  `isLinked == true`. Their id, `linkedIds`, and positions are exactly vanilla.
- **Existing links and link ids:** during `AddDrop`, only a linked new drop's
  plain canonical id is inserted into an older parent's `linkedIds`
  (`GuiltManager.cs:300-302`). An unlinked new drop is never inserted into any
  `linkedIds`; its id is referenced nowhere else at return (`:306-307`). When a
  later drop links to a still-pending parent, the later drop's own plain id is
  appended to the pending parent's `linkedIds`; the pending parent's wrapped id
  is never copied into `linkedIds`. Restoring the parent's canonical id and
  relocating its position therefore modifies no `linkedIds` entry, no
  `isLinked` flag, and no existing link relationship. No ID is recomputed: the
  suffix is the original GUID, restored verbatim.
- **Future link distance:** pending records keep their original intended
  `position`, so future `AddDrop` distance checks behave as vanilla would for
  that stored coordinate. After relocation, the corrected `drop.position` is
  the canonical value naturally consumed by later `AddDrop` calls; existing
  links are not recalculated.
- **Collection matching:** `InstanciateDrop` binds `drop.id` after restoration
  to the canonical GUID. `InteractableGuiltDrop.OnUsePost()` passes that same
  value to `OnDropTaken`, which matches `x.id == ID` and removes linked children
  by their unchanged plain ids (`GuiltManager.cs:88-120`).
- **Map consumers:** `NewMapManager.GetAllMarks()` reads each record's
  `cellKey` (`Framework/Managers/NewMapManager.cs:491-507`). A pending record
  retains the non-null `cellKey` computed at generation so it never triggers
  the null-cell `ResetGuilt(true)` branch (`:498-506`); relocation sets the
  corrected non-null cell before vanilla materializes. `MapMenuWidget` builds
  marker icons from `drop.position` and uses `drop.id` only as a new
  `GameObject` name (`Gameplay/UI/Others/MenuLogic/MapMenuWidget.cs:1328-1345`).
  The prefix contains only letters and hyphens, remains a valid object name,
  and no code looks up a guilt object by that name. Pending records keep the
  original vanilla marker position until relocation succeeds; no UI behavior
  is added or changed.
- **Other consumers:** a repository-wide source search shows guilt-drop `id`
  is consumed only by `GuiltManager` and that map display name; `linkedIds`,
  `isLinked`, `GetAllDrops`, and `GetAllCurrentMapDrops` have no other
  behavior-bearing consumers.

## 6. Why alternatives were rejected

- Adding a pending field/type to `GuiltDrop` or `GuiltPersistenceData` changes
  the game's serialized save schema and is forbidden.
- Setting `isLinked = true` to suppress instantiation changes link semantics
  and is forbidden; the record would also stop participating as an unlinked
  parent exactly as vanilla expects.
- Adding a sentinel to `linkedIds` changes link data: `OnDropTaken` walks every
  entry looking for a matching record and logs/mismatches for a non-record id.
- Deleting the record or moving it out of `guiltDrops` changes guilt counts,
  factors, drop limits, and rewards.
- Storing pending ids in an external ModdingAPI slot-persistence companion
  would introduce a second persisted schema and split-brain failure mode. The
  vanilla `BackupSlot`/`RestoreBackup` logic copies only the `.save` file and its
  internal save directory (`PersistentManager.cs:402-441`), while ModdingAPI's
  slot data is a separate `savegame_<slot>_modded.save` file
  (`SlotSaveData.cs:186-189`). A corrupted-save rollback could therefore restore
  a pending record without its marker or a marker without its record. Keeping
  the reversible envelope in the record avoids that class of failure entirely.

## 7. Follow-up implementation tickets

This ticket delivers only this contract; it implements no production deferral.
Downstream tickets consume it as follows:

- #28 adds the independent `PreventUnreachableGuiltDrops` configuration and the
  static-placement slice: marking in the `AddDrop` postfix, recognition and
  Keep/Relocate/Defer handling in the `InstanciateDrop` prefix, diagnostic
  reasons, and static resolver checks. Until #29-#32 add their checks and
  fallback tiers, an unproven candidate must resolve to Defer per the parent
  spec's fail-safe rule rather than being accepted.
- #29 supplies full trap-cycle and moving-support sweep facts to the resolver.
- #30 implements bounded same-surface relocation and authoritative
  position/cellKey updates.
- #31 supplies separately collected, revalidated player-reached anchors.
- #32 supplies revalidated door arrival anchors.
- #33 verifies this contract's persistence behavior end to end: save, reload,
  and target-scene activation keep a pending record marked and uninstantiated at
  its rejected coordinate; later valid geometry materializes it once at its
  canonical id and position for normal reward/link behavior; pre-existing
  invalid records remain untouched; disabled setting is vanilla; reset/delete
  paths leave no orphaned state.

## 8. Verification carried out for this gate

- Static evidence: complete trace of
  `GuiltManager.cs:46-405, 439-480` (generation, linking, persistence, restore,
  instantiation, collection, resets, map consumers), `PersistentManager.cs:137-208,
  318-368, 402-441, 514-536` (save/load/backup ordering),
  `LevelManager.cs:399-403` (restore before OnLevelLoaded),
  `InteractableGuiltDrop.cs:67-81` (collection binding),
  `GuiltDropRecover.cs:23-50` (reward effect), `NewMapManager.cs:491-507`
  (map marks), `MapMenuWidget.cs:1328-1345` (icon/name use), and
  ModdingAPI `3.0.1` `BlasMod.cs:156-161`, `PersistencePatches.cs:6-28`,
  `SlotSaveData.cs:40-190` (Harmony patch application and why sidecar data was
  rejected).
- Repository-wide search confirmed all references to `GuiltDrop`, `linkedIds`,
  `isLinked`, `GetAllDrops`, `GetAllCurrentMapDrops`, `OnDropTaken`,
  `InstanciateDrop`, and `AddDrop` in the decompiled source.
- No runtime game execution, save/reload play-through, or new automated test is
  claimed by #27; there is no existing automated gameplay harness for Unity
  scenes. The contract tests and manual verification scenarios required by the
  parent spec are delivered and evidenced by #28-#33, including the explicit
  pending-record verification in #33.
