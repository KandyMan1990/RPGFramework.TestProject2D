# Starter

What a game on the RPG Framework needs before its first module runs: an entry point, the game's global installer, the
databases naming each module and its scene, the module router, a variable map, input actions, the transitions, the
dialogue window and the audio players. Begin your game from it and change anything in it: once imported, it is yours.

It also shows how a game adds a module of its own. The **splash screen** is one: the framework has no splash module,
so the Starter writes it the way every framework module is written.

---

## Before you press Play

As with a new project from a template, a few steps come first:

1. **Import the samples it is built from**: in the Package Manager, RPG Framework Menu's **Menu Sample** and RPG
   Framework Field's **2D Field Sample**. The title screen is the Menu Sample's `MenuModule` scene and the field the 2D
   Field Sample's `FieldModule`; both scenes' input adapters already use the Starter's actions.
2. **Install the menu's text**: RPG Framework > Menu > Install Sample Text. The game reads its text from
   `StreamingAssets` as it starts, and a sample cannot put files there itself.
3. **Export the game's data**: RPG Framework > Game Data, its Fields tab, **Create Field Designer Data**, then **Add New Field Entry** for each of the 2D Field
   Sample's fields, its **Field Prefab** `SampleField` and then `SampleTileField`; then **Export All** on the window's
   toolbar. Press **Sort By Height** too where the tab shows it, so that whoever is lower on the screen is drawn in front. It writes the fields' bundles and their list, `Fields.bin`, and a file for each database — the characters, the
   items, the spells and the rest — into `StreamingAssets`, where the game reads them. Until
   you have a spreadsheet of your own, the text step 2 installed is what every key is checked against.
4. **Make the Starter's actions the project's**: Edit > Project Settings > Input System Package, **Project-wide
   Actions**: `Starter Input Actions`. The menus move between their buttons with its **UI** map.
5. **List the scenes in the build**: File > Build Profiles, **Scene List**: `Entry Point` first, then
   `SplashScreenModule`, `MenuModule` and `FieldModule`. A module's scene is loaded by name, so one left out fails as
   it loads. **A player build also needs a `BattleModule` scene**, which no sample has: make one as RPG Framework Battle's
   README says, *Setting up the battle scene*, and list it too.
6. **Open `Entry Point` and press Play**: the splash screen, then the title. **New Game** begins in `SampleField`,
   which the variable map's `CurrentField` names; its gateway on the right leads to `SampleTileField`.

---

## What's in it

| | |
| --- | --- |
| `Entry Point` | The first scene: builds the framework from the global installer and enters the splash screen |
| `Starter Global Installer` | Everything the framework asks the game for, and the stores the modules share |
| `StarterModuleDatabase` | Each module's id to the interface its scene binds, and the scene's name |
| `StarterModuleRouter` | The framework's routes, from `DefaultModuleRouter`, and the splash screen's: on to the title |
| `Variable Map` | Every variable a framework package requires, with its default |
| `Character Database` | The party's three characters, `Knight`, `Mage` and `Ranger`, each with its name's key in the `Characters` sheet and its class, exported to `StreamingAssets/Characters.bin` |
| `Item Database`, `Item Icons/` | Seven items of three kinds, each kind's placeholder icon, exported to `StreamingAssets/Items.bin` |
| `Spell Database` | Three spells, Mend, Soothe and Ember, exported to `StreamingAssets/Spells.bin` |
| `Equipment Database`, `Equipment Icons/` | Its slots and kinds, and six pieces from the Bronze Sword to the Charm, exported to `StreamingAssets/Equipment.bin` |
| `Shop Database` | Three shops, GeneralStore, Armoury and MagicShop, exported to `StreamingAssets/Shops.bin` |
| `Codex Database` | A Journal and a Bestiary, Arrival and the three enemies, their states in the map's `CodexJournal` and `CodexBestiary`, and the state each was last read in in `CodexJournalRead` and `CodexBestiaryRead`, exported to `StreamingAssets/Codex.bin` |
| `Items/` | The code behind the item database's own effects, `Battle` and `RaiseMaxHp`, and `StarterItemEffectDatabase`, which holds them by name for the global installer to bind; `StarterSpellProvider`, each member's spells, kept by `LearnedSpellStore`; `StarterSpellGoods`, which sells them, held by `StarterGoodsProviderDatabase` |
| `Starter Input Actions` | A **Player** map for the field and battle — `Movement`, `Confirm`, `Cancel`, `Menu`, the shoulders and triggers, `Start` and `Select` — and the **UI** map the menus and UI Toolkit read, with the menus' `Delete`. Confirm is E or the pad's south button, Enter and Space left free |
| `Transitions/` | The transition config and database, using Core's fade, and the router's config |
| `Dialogue/` | The dialogue window, using Core's, and its text styles |
| `Audio/` | Empty music and SFX providers, a System Sound Config with every sound none, and a mixer with a group for each stem |
| `SplashScreen/` | The splash screen module, in an assembly of its own |

---

## Making it your own

- **A module of your own** joins both databases, under an id of its own, and its scene the build's scene list. The
  router decides what follows each of its outcomes.
- **Sounds**: the Starter is silent. The music and SFX providers are empty, and `Audio/System Sound Config` sets the
  sounds the menus, the field's questions and the debug room play — the cursor, confirm, cancel, error, new game, load
  and save — to none. Fill the providers (Create > RPG Framework > Audio) and pick each system sound by name in the
  config; no code is needed.
- **Variables**: declare your game's in the `Variable Map`. When a framework package adds a required variable, **Add
  Missing Required Variables** in its inspector declares it.
- **Items**: list your game's in the `Item Database`, its kinds first with their icons, then press **Export** in its
  inspector. A player reads the file it writes, and a build refuses one that no longer matches the database. The seven
  items' text keys (`Items/Potion`, `Items/PotionHelp` and so on) are for your own spreadsheet's `Items` sheet.
- **What an item does** is its effect's code. `Heal`, `Revive` and `Camp` are RPG Framework Core's own, over each
  member's `Hp` and `MaxHp` in the `Roster`: the Potion heals one member 50, Salts bring a knocked-out member back with
  an eighth of their maximum, and the Tent restores everyone where saving is allowed. **Add Core's Effects** in the
  database's inspector declares them. Your game's own effects are each an `IItemEffect` in `Items/`, held under its
  name's hash by `StarterItemEffectDatabase`: here `Battle`, which starts the battle its two names give, an encounter
  and an arena, unless a countdown is shown, and `RaiseMaxHp`, which the Ironwort uses to raise a member's maximum by 15,
  to no more than 120. An effect the database declares with no code refuses every item naming
  it, and the editor says so. Declare a new effect on the database, write its class, and add it to
  `StarterItemEffectDatabase` under the same name.
- **What the menu says of an item** is on its entry, each a key, none for one that says nothing: *Used Text* once it has
  been used, as the Ironwort says by how much the maximum rose, the number `RaiseMaxHpEffect` answers with; *No Effect
  Text* where it would change nothing, as the Ironwort at the maximum; *Refused Text* where it cannot be used, as the
  Tent away from a save point. A spell has the first two, and Mend says when it heals no one.
- **Spells**: list your game's in the `Spell Database` and press **Export** in its inspector, as for items. Mend and
  Soothe heal with Core's `Heal`, one member 60 or the whole party 30; Ember is a battle's alone, so the Magic menu
  greys it. What each member can cast is `StarterSpellProvider`'s: the spells they have learned, each a hash in the
  `Roster`'s `Spell`, a place each in the order learned, paid for in `Mp` at a cost from its own table — Mend 4, Soothe
  10, Ember 3. A new game teaches the leader all three and the second member Mend, everyone on 30 MP. A game keeping a
  stock by place, or working its list out from what a member equips, writes its own `ISpellProvider` in its place. The
  spells' text keys (`Spells/Mend`, `Spells/MendHelp` and so on) are for your own spreadsheet's `Spells` sheet.
- **Shops**: list your game's in the `Shop Database` and press **Export** in its inspector, as for items. A ware is
  picked from what has a price, which each item, piece and spell has on its own entry beside what a shop gives for it;
  the GateKey and the Horn have neither, so no shop sells or takes them. GeneralStore keeps its Tent off its list until
  the `Variable Map`'s `RareWares` is on, as a ware's **Shown When** asks. A field's script opens a shop with
  `OPEN_MENU Shop` and the shop's name, and no field of the samples does yet. The shops' name keys (`Shops/GeneralStore` and so on) are for your
  own spreadsheet's `Shops` sheet.
- **What a shop can sell** beyond items and equipment is an `IGoodsProvider` in `StarterGoodsProviderDatabase`. Here it
  is spells, in MagicShop: `StarterSpellGoods` sells one to a member the player chooses, who learns it, and refuses a
  member who knows it or has no place left in `Roster`'s `Spell`. Goods of another kind join the list the same way
  (RPG Framework Core's README, *Selling spells, and goods of your own*).
- **Text**: the menus' localisation keys are in the Menu Sample's installer. Replace them with your own spreadsheet's
  (RPG Framework Localisation's README).
- **The debug room**: install RPG Framework Debug Room and add `ENABLE_RPG_FRAMEWORK_DEBUG` to a build profile's
  scripting defines. The databases already name its module under that define; a scene named `DebugRoomModule`, with a
  scene installer and GameObject > RPG Framework > Debug Room > Debug Room Module, joins that profile's scene list.

---

## A module of your own: the splash screen

A module is a scene, an interface Core resolves and enters, and a component in the scene binding it:

- **`SplashScreenConstants`** gives it an id no framework module uses — Field is 0, Menu 1, Battle 2 and the debug room
  255 — and the outcome it reports when it is done.
- **`ISplashScreenModule`** is what the module database names, and **`SplashScreenModule`** implements it: once Core
  has revealed the scene it waits three seconds, then reports `OUTCOME_FINISHED`.
- **`SplashScreenModuleMonoBehaviour`**, in the scene, implements Core's `IModuleBindings`: Core calls it after the
  game's scene installer, and it binds the module only where the installer bound nothing, as every framework module
  binds its own types.
- **`SplashScreenSceneInstaller`** is the game's installer for that scene. It binds nothing, but every module scene
  needs one.
- **`StarterModuleRouter`** routes the outcome, clearing the module stack for the title menu.

It is in its own assembly, `StarterSample.SplashScreen`, which references only Core, Core's shared types and DI: the
composition root knows the module, and the module knows nothing of the game.
