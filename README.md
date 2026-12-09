# SkipLoadTimers
A BepInEx mod for Get To Work that removes non loading countdowns from the loading screen. 
Restarting goes from 10.9s to about 5.7 s on average (with 4070 Super, i7 14700F, 16 GB RAM, NVMe SSD).

## Install (reccomended)
Install it with the [Get To Work Mod Manager](https://github.com/Dullfin/gtw-mod-manager): find SkipLoadTimers in the mod list and click install

### Manual install
1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx) (you already have if you use other Get To Work mods if so skip this step)
2. Put `SkipLoadTimers.dll` in `Get To Work/BepInEx/plugins/`, to uninstall delete the DLL

## How it works (nerd stuff)

### How the loading works
Restart, Continue, and starting a new game all go through the same loading routine (`GameState.StartGameRoutine`, with `GTWGameState.FinalizeLoading` in step 6). It runs through eight steps, and the loading screen stock line chart shows which one its on:

| Loading step | What it does |
|---|---|
| 1. Loading Loading Scene | Loads the loading screen |
| 2. Warning: Incoming Game | **Waits 5 s** (skipped) |
| 3. Configuring Game | Sets up the game mode, then **waits 0.5 s** (skipped) |
| 4. Loading Essential Stuff | Loads a scene the game needs |
| 5. Loading Starting Area | Loads the starting areas scene |
| 6. Loading Level Sections and Cooling Down IK | Waits until the level sections around you are loaded, then **waits 1 s** (kept) |
| 7. Unloading Loading Screen | Removes the loading screen |
| 8. Begin Happy Fun Time | Means its done you can play not normally shown but funny name:) |

Each wait is a loop like this one:

```csharp
for (float timer = 5f; timer > 0; timer -= Time.deltaTime)
```

### Can we skip these waits? 
The first two waits dont do anything. Each loop only moves the loading stock line chart and waits. All real
loads (the scenes and level sections) has its own check that waits until its done, so nothing relies on
those countdowns. The 1 s IK cooldown in step 6 is kept. Baldie looked the same with and without it, but
I dont fully understand what it is for, so the mod leaves it alone in case it does something I dont know about.

### What the mod does
The mod makes each `timer` start at 0, so each loop ends straight away. Nothing else is changed.
These loops are inside coroutines, so `timer` cant be reached with a normal Harmony prefix or postfix.
Instead the mod uses a Harmony transpiler on the `MoveNext` method of `GameState.StartGameRoutine`. It finds every number
stored into a variable named `timer` and replaces it with 0. In that routine those are the 5 s and 0.5 s waits.
`GTWGameState.FinalizeLoading` (the IK cooldown) is not patched. The loading bars progress values and everything else stay the same.

### How to verify it
1. Read `SkipLoadTimers.cs`. Its very short.
2. Open `Get To Work_Data/Managed/Isto.Core.dll` and `Assembly-CSharp.dll` in
   [dnSpy](https://github.com/dnSpyEx/dnSpy), and look at `GameState.StartGameRoutine` and
   `GTWGameState.FinalizeLoading`. Youll find the three `timer` loops, and that the two in `StartGameRoutine` only move the loading bar.
