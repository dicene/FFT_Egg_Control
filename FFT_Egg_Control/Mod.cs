using FF16Framework.Interfaces.Nex;
using FFT_Egg_Control.Configuration;
using FFT_Egg_Control.Template;
using NenTools.ImGui.Interfaces;
using NenTools.ImGui.Interfaces.Shell;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory;
using Reloaded.Memory.Interfaces;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System.Diagnostics;
using System.Drawing;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static FFT_Egg_Control.Constants.Constants;

namespace FFT_Egg_Control
{
    public class Mod : ModBase
    {
        private readonly IModLoader _modLoader;

        private readonly Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks? _hooks;

        private readonly ILogger _logger;

        private readonly IMod _owner;

        private Config _configuration;
        
        private IImGui _imGui;
        private IImGuiShell _imGuiShell;

        private SettingsMenu settingsMenu;
        private SpoilsOverlay _spoilsOverlay;
        private ToastOverlay _toastOverlay;

        private readonly IModConfig _modConfig;

        //private Dictionary<MonsterID, Func<bool>> MonsterIDToConfigMap;

        public readonly record struct BoolSetting(Func<bool> Get, Action<bool> Set);
        private Dictionary<MonsterID, BoolSetting> MonsterConfigMap;

        public GameDataService GameData { get; private set; }

        public delegate void LogFunc(string text, Color color = default);
        public LogFunc Log { get; set; }

        [Function([FunctionAttribute.Register.rcx, FunctionAttribute.Register.rdx, FunctionAttribute.Register.r14], FunctionAttribute.Register.rax, false)]
        private delegate Int64 SpawnCreatureEgg(SpawnType spawnType, int eggID, MonsterID monsterID);
        private IHook<SpawnCreatureEgg> SpawnCreatureEgg_Hook;

        [Function(CallingConventions.Microsoft)]
        private delegate Int64 ShowVictoryScreen();
        private IHook<ShowVictoryScreen> ShowVictoryScreen_Hook;
        private ShowVictoryScreen ShowVictoryScreen_Func;

        [Function(CallingConventions.Microsoft)]
        private delegate UInt64 ShowWarTrophies(Int64 a1, Int32 a2);
        private IHook<ShowWarTrophies> ShowWarTrophies_Hook;

        [Function(CallingConventions.Microsoft)]
        private delegate void ProcessSpoils();
        private IHook<ProcessSpoils> ProcessSpoils_Hook;

        [Function(CallingConventions.Microsoft)]
        private delegate void UnitDismiss();
        private IHook<UnitDismiss> UnitDismiss_Hook;

        [Function(CallingConventions.Microsoft)]
        private delegate void WaitForButtonPress(int a1);
        private IHook<WaitForButtonPress> WaitForButtonPress_Hook;

        [Function(CallingConventions.Microsoft)]
        private delegate Int64 IncrementWarFunds(int funds);
        private IncrementWarFunds IncrementWarFunds_Func;
        
        private Int64 SpawnCreatureEgg_Replacement(SpawnType spawnType, int eggID, MonsterID monsterID)
        {
            var blockSpawn = false;
            var autoPoach = false;

            if (_configuration.Smart_Monster_Settings)
            {
                UpdateSmartMonsterSettings();
            }

            //if (spawnType == SpawnType.Generic_Monster && _configuration.Egg_Culling_Enabled && MonsterIDToConfigMap.TryGetValue(monsterID, out var check) && !check())
            if (spawnType == SpawnType.Generic_Monster && _configuration.Egg_Culling_Enabled && MonsterConfigMap.TryGetValue(monsterID, out var setting) && !setting.Get())
            {
                if (_configuration.Egg_Culling_Enabled)
                {
                    blockSpawn = true;
                }
            }

            if (blockSpawn)
            {
                if (_configuration.Logging_Enabled)
                {
                    Log($"Discarding {monsterID} egg.", Color.Orange);
                }

                if (_configuration.Egg_AutoPoach_Enabled && AutoPoachRewardsAllowed)
                {
                    PoachCulledEgg(monsterID);
                }

                return -1;
            }

            if (_configuration.Logging_Enabled)
            {
                Log($"Allowing {monsterID} egg.", Color.SkyBlue);
            }

            var ret = SpawnCreatureEgg_Hook.OriginalFunction(spawnType, eggID, monsterID);

            if (_configuration.Smart_Monster_Settings)
            {
                UpdateSmartMonsterSettings();
            }

            return ret;
        }

        private Int64 ShowVictoryScreen_Replacement()
        {
            if (_configuration.Logging_Enabled)
            {
                Log($"Showing victory screen...", Color.Gold);
            }

            // Only show the spoils overlay when auto-poach rewards are actually granted
            // (i.e. the Poach requirement is satisfied).
            _spoilsOverlay.WindowOpen = AutoPoachRewardsAllowed;

            var ret = ShowVictoryScreen_Hook.OriginalFunction();

            if (_configuration.Logging_Enabled)
            {
                Log($"Closing victory screen...", Color.Gold);
            }

            _spoilsOverlay.WindowOpen = false;

            return ret;
        }

        private UInt64 ShowWarTrophies_Replacement(Int64 a1, Int32 a2)
        {
            if (_configuration.Logging_Enabled)
            {
                Log($"Show War Trophies: 0x{a1:X}, 0x{a2:X}", Color.Gold);
            }

            //_spoilsOverlay.WindowOpen = true;

            if (a2 == 0)
            {
                // Only show the spoils overlay when auto-poach rewards are actually granted
                // (i.e. the Poach requirement is satisfied).
                _spoilsOverlay.WindowOpen = AutoPoachRewardsAllowed;
            }
            else
            {
                _spoilsOverlay.WindowOpen = false;
            }

                var ret = ShowWarTrophies_Hook.OriginalFunction(a1, a2);

            if (_configuration.Logging_Enabled)
            {
                Log($"Finishing ShowWarTrophies...", Color.Gold);
            }

            //_spoilsOverlay.WindowOpen = false;

            return ret;
        }

        private void ProcessSpoils_Replacement()
        {
            if (_configuration.Logging_Enabled)
            {
                Log($"ProcessSpoils:", Color.Gold);
            }

            //_spoilsOverlay.WindowOpen = true;

            ProcessSpoils_Hook.OriginalFunction();

            if (_configuration.Logging_Enabled)
            {
                Log($"Finishing ProcessSpoils...", Color.Gold);
            }

            if (_configuration.AfterBattle_Poaching_Enabled)
            {
                PoachFromUnits();
            }
        }

        private void UnitDismiss_Replacement()
        {
            var dismissed = GameData.ReadDismissedUnit();

            if (dismissed is null)
            {
                UnitDismiss_Hook.OriginalFunction();

                Log($"Failed to read dismissed unit, dismissing as normal.", Color.Red);

                return;
            }

            var notAMonster = dismissed is not { IsMonster: true };
            var jobId = dismissed.GetJob();
            var monsterId = dismissed.MonsterType;

            UnitDismiss_Hook.OriginalFunction();

            if (_configuration.Smart_Monster_Settings)
            {
                UpdateSmartMonsterSettings();
            }

            if (!_configuration.Dismiss_Poaching_Enabled || !AutoPoachRewardsAllowed)
            {
                return;
            }

            if (notAMonster)
            {
                return;
            }

            if (_configuration.Logging_Enabled)
            {
                Log($"Dismiss->Poached {monsterId} (0x{jobId:X})", Color.Orange);
            }

            PoachCulledEgg(monsterId);
        }

        //private void WaitForButtonPress_Replacement(int a1)
        //{
        //    //0x1402C0D04
        //    if (_configuration.Logging_Enabled)
        //    {
        //        Log($"WaitForButtonPress:", Color.Gold);
        //    }

        //    //_spoilsOverlay.WindowOpen = true;

        //    WaitForButtonPress_Hook.OriginalFunction(a1);

        //    if (_configuration.Logging_Enabled)
        //    {
        //        Log($"Finishing WaitForButtonPress...", Color.Gold);
        //    }

        //    //_spoilsOverlay.WindowOpen = false;
        //}

        private INextExcelDBApiManagedV2 nextExcelDBApi;
        private INexTable uiTable;
        private INexRow releaseFromPartyRow;
        private INexRow monsterPoachedRow;
        private INexRow releaseNowRow;
        private INexRow releaseRow;

        private const uint UiTextColumnOffset = 0x4;

        private readonly Dictionary<int, string> _releaseTextOriginals = new();

        /// <summary>
        /// Updates all relevant Release/released strings to Poach/poached, or restores them.
        /// </summary>
        public void OverrideReleaseStrings(bool updateToPoach)
        {
            if (nextExcelDBApi is null || !nextExcelDBApi.Initialized)
            {
                _logger.WriteLine($"Can't override release text, nextExcelDBApi not initialized.");
                return;
            }

            uiTable = nextExcelDBApi.GetTable(NexTableIds.ui);

            releaseFromPartyRow ??= uiTable.GetRow(UITextRow.ReleaseFromPartyRowKey);
            monsterPoachedRow ??= uiTable.GetRow(UITextRow.MonsterPoachedRowKey);
            releaseNowRow ??= uiTable.GetRow(UITextRow.ReleaseNowRowKey);
            releaseRow ??= uiTable.GetRow(UITextRow.ReleaseRowKey);

            UpdateReleaseString(UITextRow.ReleaseFromPartyRowKey, releaseFromPartyRow, updateToPoach);
            UpdateReleaseString(UITextRow.MonsterPoachedRowKey, monsterPoachedRow, updateToPoach);
            UpdateReleaseString(UITextRow.ReleaseNowRowKey, releaseNowRow, updateToPoach);
            UpdateReleaseString(UITextRow.ReleaseRowKey, releaseRow, updateToPoach);

            _logger.WriteLine($"Release text set to {(updateToPoach ? "Poach" : "Release")}.");
        }

        /// <summary>
        /// Swaps Release/released for Poach/poached in a single UI text row.
        /// </summary>
        private unsafe void UpdateReleaseString(int rowKey, INexRow row, bool toPoach)
        {
            if (row is null)
                return;

            if (!_releaseTextOriginals.TryGetValue(rowKey, out var original))
            {
                original = row.GetString(UiTextColumnOffset, true, 0);
                _releaseTextOriginals[rowKey] = original;
            }

            var text = toPoach
                ? original.Replace("released", "poached").Replace("Release", "Poach")
                : original;

            var view = row.GetRowDataView(1);
            var rowData = (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(view));
            var strPtr = rowData + UiTextColumnOffset + row.GetInt32(UiTextColumnOffset);

            int slotLength = System.Text.Encoding.UTF8.GetByteCount(original) + 1;
            byte[] bytes = new byte[slotLength];
            int written = System.Text.Encoding.UTF8.GetBytes(text, 0, text.Length, bytes, 0);
            
            if (written + 1 > slotLength)
            {
                _logger.WriteLine($"Release string for ui row {rowKey} doesn't fit the existing slot ({written + 1} > {slotLength}).", Color.OrangeRed);
                return;
            }

            Marshal.Copy(bytes, 0, (nint)strPtr, slotLength);
        }

        public Mod(ModContext context)
        {
            _modLoader = context.ModLoader;
            _hooks = context.Hooks;
            _logger = context.Logger;
            _owner = context.Owner;
            _configuration = context.Configuration;
            _modConfig = context.ModConfig;
            Log = ModLog;


#if DEBUG
            Debugger.Launch();
#endif

            GameData = new GameDataService(ModLog);
            GameData.Initialize();

            var _nexApi = _modLoader.GetController<INextExcelDBApiManagedV2>();
            if (!_nexApi.TryGetTarget(out nextExcelDBApi))
            {
                _logger.WriteLine($"[{_modConfig.ModId}] Could not get INextExcelDBApi.");
                return;
            }
            
            nextExcelDBApi.OnNexLoaded += NextExcelDBApi_OnNexLoaded;
            
            //NexTableLayout layout = TableMappingReader.ReadTableLayout("photocameraparam"); // From FF16Tools.Files

            //float collisionSphereRadius = row.GetSingle((uint)layout.Columns["CollisionSphereRadius"].Offset);
            /*
             *  Release <string=lstr0> from your party?
                <string=lstr0> released.
                <color=guide_special>Release Now</color>
                Release
            */
            var startupScannerController = _modLoader.GetController<IStartupScanner>();
            if (startupScannerController == null || !startupScannerController.TryGetTarget(out var startupScanner))
            {
                _logger.WriteLineAsync($"[{_modConfig.ModId}] Unable to find startupScanner. Ensure Reloaded.Memory.SigScan is installed.", Color.OrangeRed);

                return;
            }
            startupScanner.AddMainModuleScan("40 53 48 83 EC ?? 44 8B C1 E8 ?? ?? ?? ?? 48 63 D8 85 C0 78", result => // 0x14DE9E013 in 1.2.0, 0x14DAD771C in 1.3.0, 0x14027528C in 1.5.2 (mov r8d,ecx re-encoded 41 89 C8 -> 44 8B C1)
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for SpawnCreatureEgg function!", Color.OrangeRed);
                    return;
                }

                //MonsterIDToConfigMap = new()
                //{
                //    [MonsterID.Chocobo] = () => { return _configuration.Keep_Chocobos_Eggs; },
                //    [MonsterID.Black_Chocobo] = () => { return _configuration.Keep_Black_Chocobos_Eggs; },
                //    [MonsterID.Red_Chocobo] = () => { return _configuration.Keep_Red_Chocobos_Eggs; },
                //    [MonsterID.Goblin] = () => { return _configuration.Keep_Goblins_Eggs; },
                //    [MonsterID.Black_Goblin] = () => { return _configuration.Keep_Black_Goblins_Eggs; },
                //    [MonsterID.Gobbledygook] = () => { return _configuration.Keep_Gobbledygooks_Eggs; },
                //    [MonsterID.Bomb] = () => { return _configuration.Keep_Bombs_Eggs; },
                //    [MonsterID.Grenade] = () => { return _configuration.Keep_Grenades_Eggs; },
                //    [MonsterID.Exploder] = () => { return _configuration.Keep_Exploders_Eggs; },
                //    [MonsterID.Red_Panther] = () => { return _configuration.Keep_Red_Panthers_Eggs; },
                //    [MonsterID.Coeurl] = () => { return _configuration.Keep_Coeurls_Eggs; },
                //    [MonsterID.Vampire_Cat] = () => { return _configuration.Keep_Vampire_Cats_Eggs; },
                //    [MonsterID.Piscodaemon] = () => { return _configuration.Keep_Piscodaemons_Eggs; },
                //    [MonsterID.Squidraken] = () => { return _configuration.Keep_Squidrakens_Eggs; },
                //    [MonsterID.Mindflayer] = () => { return _configuration.Keep_Mindflayers_Eggs; },
                //    [MonsterID.Skeleton] = () => { return _configuration.Keep_Skeletons_Eggs; },
                //    [MonsterID.Bonesnatch] = () => { return _configuration.Keep_Bonesnatchs_Eggs; },
                //    [MonsterID.Skeletal_Fiend] = () => { return _configuration.Keep_Skeletal_Fiends_Eggs; },
                //    [MonsterID.Ghoul] = () => { return _configuration.Keep_Ghouls_Eggs; },
                //    [MonsterID.Ghast] = () => { return _configuration.Keep_Ghasts_Eggs; },
                //    [MonsterID.Revenant] = () => { return _configuration.Keep_Revenants_Eggs; },
                //    [MonsterID.Floating_Eye] = () => { return _configuration.Keep_Floating_Eyes_Eggs; },
                //    [MonsterID.Ahriman] = () => { return _configuration.Keep_Ahrimans_Eggs; },
                //    [MonsterID.Plague_Horror] = () => { return _configuration.Keep_Plague_Horrors_Eggs; },
                //    [MonsterID.Jura_Aevis] = () => { return _configuration.Keep_Jura_Aeviss_Eggs; },
                //    [MonsterID.Steelhawk] = () => { return _configuration.Keep_Steelhawks_Eggs; },
                //    [MonsterID.Cockatrice] = () => { return _configuration.Keep_Cockatrices_Eggs; },
                //    [MonsterID.Pig] = () => { return _configuration.Keep_Pigs_Eggs; },
                //    [MonsterID.Swine] = () => { return _configuration.Keep_Swines_Eggs; },
                //    [MonsterID.Wild_Boar] = () => { return _configuration.Keep_Wild_Boars_Eggs; },
                //    [MonsterID.Dryad] = () => { return _configuration.Keep_Dryads_Eggs; },
                //    [MonsterID.Treant] = () => { return _configuration.Keep_Treants_Eggs; },
                //    [MonsterID.Elder_Treant] = () => { return _configuration.Keep_Elder_Treants_Eggs; },
                //    [MonsterID.Wisenkin] = () => { return _configuration.Keep_Wisenkins_Eggs; },
                //    [MonsterID.Minotaur] = () => { return _configuration.Keep_Minotaurs_Eggs; },
                //    [MonsterID.Sekhret] = () => { return _configuration.Keep_Sekhrets_Eggs; },
                //    [MonsterID.Malboro] = () => { return _configuration.Keep_Malboros_Eggs; },
                //    [MonsterID.Ochu] = () => { return _configuration.Keep_Ochus_Eggs; },
                //    [MonsterID.Greater_Malboro] = () => { return _configuration.Keep_Greater_Malboros_Eggs; },
                //    [MonsterID.Behemoth] = () => { return _configuration.Keep_Behemoths_Eggs; },
                //    [MonsterID.Behemoth_King] = () => { return _configuration.Keep_Behemoth_Kings_Eggs; },
                //    [MonsterID.Dark_Behemoth] = () => { return _configuration.Keep_Dark_Behemoths_Eggs; },
                //    [MonsterID.Dragon] = () => { return _configuration.Keep_Dragons_Eggs; },
                //    [MonsterID.Blue_Dragon] = () => { return _configuration.Keep_Blue_Dragons_Eggs; },
                //    [MonsterID.Red_Dragon] = () => { return _configuration.Keep_Red_Dragons_Eggs; },
                //    [MonsterID.Hydra] = () => { return _configuration.Keep_Hydras_Eggs; },
                //    [MonsterID.Greater_Hydra] = () => { return _configuration.Keep_Greater_Hydras_Eggs; },
                //    [MonsterID.Tiamat] = () => { return _configuration.Keep_Tiamats_Eggs; },
                //};

                MonsterConfigMap = new()
                {
                    [MonsterID.Chocobo] = new BoolSetting(() => { return _configuration.Keep_Chocobos_Eggs; }, (value) => { _configuration.Keep_Chocobos_Eggs = value; }),
                    [MonsterID.Black_Chocobo] = new BoolSetting(() => { return _configuration.Keep_Black_Chocobos_Eggs; }, (value) => { _configuration.Keep_Black_Chocobos_Eggs = value; }),
                    [MonsterID.Red_Chocobo] = new BoolSetting(() => { return _configuration.Keep_Red_Chocobos_Eggs; }, (value) => { _configuration.Keep_Red_Chocobos_Eggs = value; }),
                    [MonsterID.Goblin] = new BoolSetting(() => { return _configuration.Keep_Goblins_Eggs; }, (value) => { _configuration.Keep_Goblins_Eggs = value; }),
                    [MonsterID.Black_Goblin] = new BoolSetting(() => { return _configuration.Keep_Black_Goblins_Eggs; }, (value) => { _configuration.Keep_Black_Goblins_Eggs = value; }),
                    [MonsterID.Gobbledygook] = new BoolSetting(() => { return _configuration.Keep_Gobbledygooks_Eggs; }, (value) => { _configuration.Keep_Gobbledygooks_Eggs = value; }),
                    [MonsterID.Bomb] = new BoolSetting(() => { return _configuration.Keep_Bombs_Eggs; }, (value) => { _configuration.Keep_Bombs_Eggs = value; }),
                    [MonsterID.Grenade] = new BoolSetting(() => { return _configuration.Keep_Grenades_Eggs; }, (value) => { _configuration.Keep_Grenades_Eggs = value; }),
                    [MonsterID.Exploder] = new BoolSetting(() => { return _configuration.Keep_Exploders_Eggs; }, (value) => { _configuration.Keep_Exploders_Eggs = value; }),
                    [MonsterID.Red_Panther] = new BoolSetting(() => { return _configuration.Keep_Red_Panthers_Eggs; }, (value) => { _configuration.Keep_Red_Panthers_Eggs = value; }),
                    [MonsterID.Coeurl] = new BoolSetting(() => { return _configuration.Keep_Coeurls_Eggs; }, (value) => { _configuration.Keep_Coeurls_Eggs = value; }),
                    [MonsterID.Vampire_Cat] = new BoolSetting(() => { return _configuration.Keep_Vampire_Cats_Eggs; }, (value) => { _configuration.Keep_Vampire_Cats_Eggs = value; }),
                    [MonsterID.Piscodaemon] = new BoolSetting(() => { return _configuration.Keep_Piscodaemons_Eggs; }, (value) => { _configuration.Keep_Piscodaemons_Eggs = value; }),
                    [MonsterID.Squidraken] = new BoolSetting(() => { return _configuration.Keep_Squidrakens_Eggs; }, (value) => { _configuration.Keep_Squidrakens_Eggs = value; }),
                    [MonsterID.Mindflayer] = new BoolSetting(() => { return _configuration.Keep_Mindflayers_Eggs; }, (value) => { _configuration.Keep_Mindflayers_Eggs = value; }),
                    [MonsterID.Skeleton] = new BoolSetting(() => { return _configuration.Keep_Skeletons_Eggs; }, (value) => { _configuration.Keep_Skeletons_Eggs = value; }),
                    [MonsterID.Bonesnatch] = new BoolSetting(() => { return _configuration.Keep_Bonesnatchs_Eggs; }, (value) => { _configuration.Keep_Bonesnatchs_Eggs = value; }),
                    [MonsterID.Skeletal_Fiend] = new BoolSetting(() => { return _configuration.Keep_Skeletal_Fiends_Eggs; }, (value) => { _configuration.Keep_Skeletal_Fiends_Eggs = value; }),
                    [MonsterID.Ghoul] = new BoolSetting(() => { return _configuration.Keep_Ghouls_Eggs; }, (value) => { _configuration.Keep_Ghouls_Eggs = value; }),
                    [MonsterID.Ghast] = new BoolSetting(() => { return _configuration.Keep_Ghasts_Eggs; }, (value) => { _configuration.Keep_Ghasts_Eggs = value; }),
                    [MonsterID.Revenant] = new BoolSetting(() => { return _configuration.Keep_Revenants_Eggs; }, (value) => { _configuration.Keep_Revenants_Eggs = value; }),
                    [MonsterID.Floating_Eye] = new BoolSetting(() => { return _configuration.Keep_Floating_Eyes_Eggs; }, (value) => { _configuration.Keep_Floating_Eyes_Eggs = value; }),
                    [MonsterID.Ahriman] = new BoolSetting(() => { return _configuration.Keep_Ahrimans_Eggs; }, (value) => { _configuration.Keep_Ahrimans_Eggs = value; }),
                    [MonsterID.Plague_Horror] = new BoolSetting(() => { return _configuration.Keep_Plague_Horrors_Eggs; }, (value) => { _configuration.Keep_Plague_Horrors_Eggs = value; }),
                    [MonsterID.Jura_Aevis] = new BoolSetting(() => { return _configuration.Keep_Jura_Aeviss_Eggs; }, (value) => { _configuration.Keep_Jura_Aeviss_Eggs = value; }),
                    [MonsterID.Steelhawk] = new BoolSetting(() => { return _configuration.Keep_Steelhawks_Eggs; }, (value) => { _configuration.Keep_Steelhawks_Eggs = value; }),
                    [MonsterID.Cockatrice] = new BoolSetting(() => { return _configuration.Keep_Cockatrices_Eggs; }, (value) => { _configuration.Keep_Cockatrices_Eggs = value; }),
                    [MonsterID.Pig] = new BoolSetting(() => { return _configuration.Keep_Pigs_Eggs; }, (value) => { _configuration.Keep_Pigs_Eggs = value; }),
                    [MonsterID.Swine] = new BoolSetting(() => { return _configuration.Keep_Swines_Eggs; }, (value) => { _configuration.Keep_Swines_Eggs = value; }),
                    [MonsterID.Wild_Boar] = new BoolSetting(() => { return _configuration.Keep_Wild_Boars_Eggs; }, (value) => { _configuration.Keep_Wild_Boars_Eggs = value; }),
                    [MonsterID.Dryad] = new BoolSetting(() => { return _configuration.Keep_Dryads_Eggs; }, (value) => { _configuration.Keep_Dryads_Eggs = value; }),
                    [MonsterID.Treant] = new BoolSetting(() => { return _configuration.Keep_Treants_Eggs; }, (value) => { _configuration.Keep_Treants_Eggs = value; }),
                    [MonsterID.Elder_Treant] = new BoolSetting(() => { return _configuration.Keep_Elder_Treants_Eggs; }, (value) => { _configuration.Keep_Elder_Treants_Eggs = value; }),
                    [MonsterID.Wisenkin] = new BoolSetting(() => { return _configuration.Keep_Wisenkins_Eggs; }, (value) => { _configuration.Keep_Wisenkins_Eggs = value; }),
                    [MonsterID.Minotaur] = new BoolSetting(() => { return _configuration.Keep_Minotaurs_Eggs; }, (value) => { _configuration.Keep_Minotaurs_Eggs = value; }),
                    [MonsterID.Sekhret] = new BoolSetting(() => { return _configuration.Keep_Sekhrets_Eggs; }, (value) => { _configuration.Keep_Sekhrets_Eggs = value; }),
                    [MonsterID.Malboro] = new BoolSetting(() => { return _configuration.Keep_Malboros_Eggs; }, (value) => { _configuration.Keep_Malboros_Eggs = value; }),
                    [MonsterID.Ochu] = new BoolSetting(() => { return _configuration.Keep_Ochus_Eggs; }, (value) => { _configuration.Keep_Ochus_Eggs = value; }),
                    [MonsterID.Greater_Malboro] = new BoolSetting(() => { return _configuration.Keep_Greater_Malboros_Eggs; }, (value) => { _configuration.Keep_Greater_Malboros_Eggs = value; }),
                    [MonsterID.Behemoth] = new BoolSetting(() => { return _configuration.Keep_Behemoths_Eggs; }, (value) => { _configuration.Keep_Behemoths_Eggs = value; }),
                    [MonsterID.Behemoth_King] = new BoolSetting(() => { return _configuration.Keep_Behemoth_Kings_Eggs; }, (value) => { _configuration.Keep_Behemoth_Kings_Eggs = value; }),
                    [MonsterID.Dark_Behemoth] = new BoolSetting(() => { return _configuration.Keep_Dark_Behemoths_Eggs; }, (value) => { _configuration.Keep_Dark_Behemoths_Eggs = value; }),
                    [MonsterID.Dragon] = new BoolSetting(() => { return _configuration.Keep_Dragons_Eggs; }, (value) => { _configuration.Keep_Dragons_Eggs = value; }),
                    [MonsterID.Blue_Dragon] = new BoolSetting(() => { return _configuration.Keep_Blue_Dragons_Eggs; }, (value) => { _configuration.Keep_Blue_Dragons_Eggs = value; }),
                    [MonsterID.Red_Dragon] = new BoolSetting(() => { return _configuration.Keep_Red_Dragons_Eggs; }, (value) => { _configuration.Keep_Red_Dragons_Eggs = value; }),
                    [MonsterID.Hydra] = new BoolSetting(() => { return _configuration.Keep_Hydras_Eggs; }, (value) => { _configuration.Keep_Hydras_Eggs = value; }),
                    [MonsterID.Greater_Hydra] = new BoolSetting(() => { return _configuration.Keep_Greater_Hydras_Eggs; }, (value) => { _configuration.Keep_Greater_Hydras_Eggs = value; }),
                    [MonsterID.Tiamat] = new BoolSetting(() => { return _configuration.Keep_Tiamats_Eggs; }, (value) => { _configuration.Keep_Tiamats_Eggs = value; })
                };

                var spawnCreatureEgg_address = Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset;

                SpawnCreatureEgg_Hook = _hooks!.CreateHook<SpawnCreatureEgg>(SpawnCreatureEgg_Replacement, spawnCreatureEgg_address).Activate();

                if (!SpawnCreatureEgg_Hook.IsHookEnabled)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to hook SpawnCreatureEgg function at 0x{spawnCreatureEgg_address:X}.", Color.OrangeRed);
                    return;
                }

                _logger.WriteLineAsync($"[{_modConfig.ModId}] Hooked SpawnCreatureEgg function at 0x{spawnCreatureEgg_address:X}.", Color.LightGreen);
            });

            //var getTableFunc = _hooks.CreateWrapper<GetTable>(0x1403CE588, out nint getTableWrapperAddress);

            var imGuiController = _modLoader.GetController<IImGui>();

            if (imGuiController?.TryGetTarget(out IImGui imGui) != true)
            {
                _logger.WriteLineAsync($"[{_modConfig.ModId}] ImGui not found.");
                return;
            }

            _imGui = imGui;

            var imGuiShellController = _modLoader.GetController<IImGuiShell>();

            if (imGuiShellController?.TryGetTarget(out IImGuiShell imGuiShell) != true)
            {
                _logger.WriteLineAsync($"[{_modConfig.ModId}] ImGuiShell not found.");
                return;
            }

            _imGuiShell = imGuiShell;

            _logger.WriteLineAsync($"[{_modConfig.ModId}] {imGui}.");
            _logger.WriteLineAsync($"[{_modConfig.ModId}] {imGuiShell}.");

            settingsMenu = new SettingsMenu(_configuration);
            settingsMenu.imGui = imGui;
            settingsMenu.PoachAction = () => TestOverlay(0x5E);
            settingsMenu.OverrideReleaseTextAction = OverrideReleaseStrings;
            //settingsMenu.MonsterIDToConfigMap = MonsterIDToConfigMap;
            settingsMenu.MonsterConfigMap = MonsterConfigMap;
            settingsMenu.GetUnitCountAction = GetUnitCount;
            settingsMenu.GetUnitsAction = GetUnits;
            settingsMenu.CarcassCountAction = () => {
                Log($"Carcasses: 0x{GameData.CarcassCountsAddress:X}", Color.LightGreen);

                for (int i = 1; i <= 96; i++) 
                {
                    var poachItem = GameData.GetPoachItem(i);
                    var poachItemName = poachItem.GetName();
                    var itemCount = GameData.GetCarcassCount(i);

                    if (itemCount > 0)
                    {
                        Log($"Carcass {poachItemName.Replace("<Icon=103>", "+")}: {itemCount}.", Color.LightGreen);
                    }
                }
            };

            settingsMenu.UpdateSmartMonsterSettings = UpdateSmartMonsterSettings;
            imGuiShell.AddComponent(settingsMenu);

            _spoilsOverlay = new SpoilsOverlay(_configuration);
            _spoilsOverlay.imGui = imGui;
            _spoilsOverlay.PoachAction = () => TestOverlay(0x5E); ;
            //_spoilsOverlay.MonsterIDToConfigMap = MonsterIDToConfigMap;
            _spoilsOverlay.MonsterConfigMap = MonsterConfigMap;
            _spoilsOverlay.CarcassCountAction = () => { };
            imGuiShell.AddComponent(_spoilsOverlay);

            _toastOverlay = new ToastOverlay(_configuration);
            _toastOverlay.imGui = imGui;
            imGuiShell.AddComponent(_toastOverlay);

            //startupScanner.AddMainModuleScan("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 57 41 56 41 57 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 ?? BE ?? ?? ?? ?? 8B CE E8 ?? ?? ?? ?? 41 BF ?? ?? ?? ?? 8D 7E ?? 8D 4E", result =>
            //{
            //    if (!result.Found)
            //    {
            //        Log($"Failed to find AoB pattern for ShowVictoryScreen function!", Color.OrangeRed);
            //        return;
            //    }

            //    var showVictoryScreen_address = Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset;

            //    ShowVictoryScreen_Hook = _hooks!.CreateHook<ShowVictoryScreen>(ShowVictoryScreen_Replacement, showVictoryScreen_address).Activate();

            //    if (!ShowVictoryScreen_Hook.IsHookEnabled)
            //    {
            //        Log($"Failed to hook ShowVictoryScreen function at 0x{showVictoryScreen_address:X}.", Color.OrangeRed);
            //        return;
            //    }

            //    Log($"Hooked ShowVictoryScreen function at 0x{showVictoryScreen_address:X}.", Color.LightGreen);
            //});

            startupScanner.AddMainModuleScan("48 8B C4 48 89 58 ?? 48 89 68 ?? 48 89 70 ?? 48 89 78 ?? 41 57 48 83 EC ?? 83 25 ?? ?? ?? ?? ?? 48 8D 3D ?? ?? ?? ?? 48 8B CF E8", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for ProcessSpoils function!", Color.OrangeRed);
                    return;
                }

                var processSpoils_address = Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset;

                ProcessSpoils_Hook = _hooks!.CreateHook<ProcessSpoils>(ProcessSpoils_Replacement, processSpoils_address).Activate();

                if (!ProcessSpoils_Hook.IsHookEnabled)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to hook ProcessSpoils function at 0x{processSpoils_address:X}.", Color.OrangeRed);
                    return;
                }

                _logger.WriteLineAsync($"[{_modConfig.ModId}] Hooked ProcessSpoils function at 0x{processSpoils_address:X}.", Color.LightGreen);
            });

            // void UnitDismiss() - the unit comes from eChrIndex/ChrList, so no args. The pattern pins
            // the prologue, which also lets us pull the two disp32 operands out of the same match.
            startupScanner.AddMainModuleScan("48 8B C4 48 89 58 ?? 48 89 68 ?? 48 89 70 ?? 48 89 78 ?? 41 56 48 83 EC ?? 48 0F BF 3D ?? ?? ?? ?? 4C 8D 35 ?? ?? ?? ?? 49 8B 84 FE ?? ?? ?? ??", result => // 0x140284830 in 1.5.2
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for UnitDismiss function!", Color.OrangeRed);
                    return;
                }

                var unitDismiss_address = Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset;

                //   +0x19: movsx rdi, dword ptr [rip+X] -> eChrIndex   (disp32 at +0x1D, next insn at +0x21)
                //   +0x28: mov rax, [r14+rdi*8+X]       -> ChrList RVA (disp32 at +0x2C; r14 holds the image base)
                GameData.ChrIndexAddress = (nuint)unitDismiss_address + 0x21u + (nuint)Memory.Instance.Read<Int32>((nuint)unitDismiss_address + 0x1Du);
                GameData.ChrListRva = (nuint)Memory.Instance.Read<UInt32>((nuint)unitDismiss_address + 0x2Cu);

                UnitDismiss_Hook = _hooks!.CreateHook<UnitDismiss>(UnitDismiss_Replacement, unitDismiss_address).Activate();

                if (!UnitDismiss_Hook.IsHookEnabled)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to hook UnitDismiss function at 0x{unitDismiss_address:X}.", Color.OrangeRed);
                    return;
                }

                LogHex((nuint)unitDismiss_address);
                LogHex(GameData.ChrIndexAddress);
                LogHex(GameData.ChrListRva);
                _logger.WriteLineAsync($"[{_modConfig.ModId}] Hooked UnitDismiss function at 0x{unitDismiss_address:X}.", Color.LightGreen);
            });

            //startupScanner.AddMainModuleScan("85 C9 7E ?? 48 89 5C 24 ?? 57 48 83 EC ?? 8B F9 33 DB", result =>
            //{
            //    if (!result.Found)
            //    {
            //        _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for WaitForButtonPress function!", Color.OrangeRed);
            //        return;
            //    }

            //    var WaitForButtonPress_address = Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset;

            //    WaitForButtonPress_Hook = _hooks!.CreateHook<WaitForButtonPress>(WaitForButtonPress_Replacement, WaitForButtonPress_address).Activate();

            //    if (!WaitForButtonPress_Hook.IsHookEnabled)
            //    {
            //        _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to hook WaitForButtonPress function at 0x{WaitForButtonPress_address:X}.", Color.OrangeRed);
            //        return;
            //    }

            //    _logger.WriteLineAsync($"[{_modConfig.ModId}] Hooked ProcessSpoils function at 0x{WaitForButtonPress_address:X}.", Color.LightGreen);
            //});

            startupScanner.AddMainModuleScan("40 53 48 83 EC ?? 48 8B 05 ?? ?? ?? ?? 8B DA 48 8B 48 ?? 48 8B 89 ?? ?? ?? ?? 48 8B 01 FF 50 ?? 84 C0 74", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for ShowWarTrophies function!", Color.OrangeRed);
                    return;
                }

                var showWarTrophies_address = Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset;

                ShowWarTrophies_Hook = _hooks!.CreateHook<ShowWarTrophies>(ShowWarTrophies_Replacement, showWarTrophies_address).Activate();

                if (!ShowWarTrophies_Hook.IsHookEnabled)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to hook ShowWarTrophies function at 0x{showWarTrophies_address:X}.", Color.OrangeRed);
                    return;
                }

                _logger.WriteLineAsync($"[{_modConfig.ModId}] Hooked ShowWarTrophies function at 0x{showWarTrophies_address:X}.", Color.LightGreen);
            });

            startupScanner.AddMainModuleScan("45 33 C0 89 54 24 ?? 45 8B D0 4C 8B D9 49 B9 ?? ?? ?? ?? ?? ?? ?? ?? 42 0F B6 44 14 ?? 48 B9 ?? ?? ?? ?? ?? ?? ?? ?? 4C 33 C8 49 FF C2 4C 0F AF C9 49 83 FA ?? 72 ?? 49 8B 4B ?? 49 23 C9 4D 8B 4B", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for GetTable function!", Color.OrangeRed);
                    return;
                }

                GameData.GetTable_Func = _hooks.CreateWrapper<GameDataService.GetTable>(Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset, out var _);
            });

            startupScanner.AddMainModuleScan("48 8B 41 ?? 48 85 C0 74 ?? 48 83 E8 ?? 74 ?? 48 83 F8 ?? 74 ?? 45 33 C9 45 33 C0 E9 ?? ?? ?? ?? 45 33 C0 E9 ?? ?? ?? ?? 80 79 ?? ?? 74 ?? 3B 51", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for NexSearchRow1K function!", Color.OrangeRed);
                    return;
                }

                GameData.NexSearchRow1K_Func = _hooks.CreateWrapper<GameDataService.NexSearchRow1K>(Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset, out var _);
            });

            startupScanner.AddMainModuleScan("48 8B 01 48 BA ?? ?? ?? ?? ?? ?? ?? ?? 48 23 C2 74 ?? 48 8B 49 ?? 48 83 E8 ?? 74 ?? 48 83 F8 ?? 74 ?? 48 63 41 ?? EB ?? 48 63 41 ?? EB ?? 48 63 41 ?? 48 03 C1 C3", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for NexGetRowData function!", Color.OrangeRed);
                    return;
                }

                GameData.NexGetRowData_Func = _hooks.CreateWrapper<GameDataService.NexGetRowData>(Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset, out var _);
            });

            startupScanner.AddMainModuleScan("40 53 48 83 EC ?? 8B D9 B9 ?? ?? ?? ?? E8", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for IncrementWarFunds function!", Color.OrangeRed);
                    return;
                }

                IncrementWarFunds_Func = _hooks.CreateWrapper<IncrementWarFunds>(Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset, out var _);
            });

            startupScanner.AddMainModuleScan("48 8B 1D ?? ?? ?? ?? 48 8D 15 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 0F 57 C0 0F 11 44 24", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for pNexModule!", Color.OrangeRed);
                    return;
                }

                var nexModuleAoBBase = (UInt64)(Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset);
                var nexModuleOffset = Memory.Instance.Read<UInt32>((nuint)nexModuleAoBBase + 3);
                GameData.NexModulePointerAddress = (nuint)(nexModuleAoBBase + 7 + nexModuleOffset);

                _logger.WriteLine($"NexModule: AoB:0x{nexModuleAoBBase:X}, offset:0x{nexModuleOffset:X}, pointer:0x{GameData.NexModulePointerAddress:X}");
            });

            startupScanner.AddMainModuleScan("83 FF 60 0F 87 ?? ?? ?? ?? 48 63 C7 48 8D 15 ?? ?? ?? ?? 80 3C 10 ?? 0F 82 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 85 C0 75 ?? 48 8B 0D ?? ?? ?? ?? 48 85 C9 74", result => // 0x14030ACC2 in 1.5.2 (was "39 D7": cmp edi,edx folded to cmp edi,60h)
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for CarcassCounts!", Color.OrangeRed);
                    return;
                }

                _logger.WriteLine($"CarcassCount time!", Color.CornflowerBlue);

                var carcassCountsAoBBase = (UInt64)(Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset);
                LogHex((nuint)carcassCountsAoBBase);
                var carcassCountsOffset = Memory.Instance.Read<Int32>((nuint)carcassCountsAoBBase + 0xF);
                _logger.WriteLine($"offset: {carcassCountsOffset}: 0x{carcassCountsOffset:X}");
                GameData.CarcassCountsAddress = (nuint)((Int64)carcassCountsAoBBase + 0x13 + carcassCountsOffset);
                LogHex(GameData.CarcassCountsAddress);

                _logger.WriteLine($"Carcass Counts: AoB:0x{carcassCountsAoBBase:X}, offset:0x{carcassCountsOffset:X}, pointer:0x{GameData.CarcassCountsAddress:X}");
            });

            startupScanner.AddMainModuleScan("48 8D 05 ?? ?? ?? ?? 48 03 C8 74 ?? 8B 43 ?? F2 0F 10 43 ?? F2 0F 11 41 ?? 89 41 ?? 0F B7 43 ?? 66 89 41", result =>
            {
                if (!result.Found)
                {
                    _logger.WriteLineAsync($"[{_modConfig.ModId}] Failed to find AoB pattern for UnitDataAddress!", Color.OrangeRed);
                    return;
                }

                _logger.WriteLine($"UnitDataAddress time!", Color.CornflowerBlue);

                var UnitDataAddressAoBBase = (UInt64)(Process.GetCurrentProcess().MainModule.BaseAddress + result.Offset);
                LogHex((nuint)UnitDataAddressAoBBase);
                var UnitDataAddressOffset = Memory.Instance.Read<Int32>((nuint)UnitDataAddressAoBBase + 0x3);
                _logger.WriteLine($"offset: {UnitDataAddressOffset}: 0x{UnitDataAddressOffset:X}");
                GameData.UnitDataAddress = (nuint)((Int64)UnitDataAddressAoBBase + 0x7 + UnitDataAddressOffset);
                LogHex(GameData.UnitDataAddress);

                _logger.WriteLine($"UnitDataAddress: AoB:0x{UnitDataAddressAoBBase:X}, offset:0x{UnitDataAddressOffset:X}, pointer:0x{GameData.UnitDataAddress:X}");
            });
        }

        private void NextExcelDBApi_OnNexLoaded()
        {
            if (nextExcelDBApi.Initialized)
            {
                var uiTable = nextExcelDBApi.GetTable(0x13);

                releaseFromPartyRow = uiTable.GetRow(UITextRow.ReleaseFromPartyRowKey);
                monsterPoachedRow = uiTable.GetRow(UITextRow.MonsterPoachedRowKey);
                releaseNowRow = uiTable.GetRow(UITextRow.ReleaseNowRowKey);
                releaseRow = uiTable.GetRow(UITextRow.ReleaseRowKey);

                _logger.WriteLine($"releaseFromPartyRow: {releaseFromPartyRow.GetString(0x4, true, 0)}");
                _logger.WriteLine($"monsterPoachedRow: {monsterPoachedRow.GetString(0x4, true, 0)}");
                _logger.WriteLine($"releaseNowRow: {releaseNowRow.GetString(0x4, true, 0)}");
                _logger.WriteLine($"releaseRow: {releaseRow.GetString(0x4, true, 0)}");

                OverrideReleaseStrings(_configuration.Dismiss_Poaching_Enabled);
            }
        }

        void LogHex(nuint value, [CallerArgumentExpression("value")] string valueName = null)
        {
            _logger.WriteLine($"[{_modConfig.ModId}] {valueName}: 0x{value:X}");
        }

        void LogHex(nint value, [CallerArgumentExpression("value")] string valueName = null)
        {
            _logger.WriteLine($"[{_modConfig.ModId}] {valueName}: 0x{value:X}");
        }

        /// <summary>
        /// Generates a dictionary of Job -> UnitCount.
        /// </summary>
        private Dictionary<int, int> GetUnitCount()
        {
            var unitCount = new Dictionary<int, int>();
            
            if (GameData.UnitDataAddress == 0)
            {
                Log($"UnitDataAddress not determined, cannot get unit counts.", Color.OrangeRed);
                return unitCount;
            }

            for (int i = 0; i <= 54; i++)
            {
                var unitDataBase = GameData.UnitDataAddress + (nuint)(i * 0x258);
                var index = Memory.Instance.Read<byte>(unitDataBase + 1);
                var job = Memory.Instance.Read<byte>(unitDataBase + 2);

                if (index == 0xFF)
                {
                    continue;
                }

                if (unitCount.ContainsKey(job))
                {
                    unitCount[job]++;
                }
                else
                {
                    unitCount[job] = 1;
                }
            }

            return unitCount;
        }

        /// <summary>
        /// Automatically update smart monster settings following the rules:
        /// 
        /// Common monsters are never allowed.
        /// 
        /// Uncommon monsters are only allowed if you don't have the corresponding uncommon or rare monster.
        /// 
        /// Rare monsters are only allowed if you don't have the corresponding rare monster.
        /// 
        /// This setup allows getting progressively higher tier versions of monsters but keeps your roster clean by
        /// updating poaching rules to get rid of lower tiers and duplicates.
        /// </summary>
        private void UpdateSmartMonsterSettings()
        {
            if (MonsterConfigMap == null || MonsterConfigMap.Count == 0)
            {
                Log($"MonsterConfigMap is null, cannot update SmartMonsterSettings.", Color.OrangeRed);
                return;
            }

            if (GameData.UnitDataAddress == 0)
            {
                Log($"UnitDataAddress not determined, cannot update SmartMonsterSettings.", Color.OrangeRed);
                return;
            }

            try
            {
                var monsterCounts = GetUnitCount();

                var monsterIds = Enum.GetValues(typeof(MonsterID)).OfType<MonsterID>().ToList();

                var firstMonster = monsterIds.Min();
                var lastMonster = monsterIds.Max();

                var changed = false;

                void UpdateMonsterSetting(MonsterID monsterID)
                {
                    var tier = (monsterID - firstMonster) % 3;

                    if (tier == 0)
                    {
                        // Common monsters are never allowed.
                        if (MonsterConfigMap[monsterID].Get() != false)
                        {
                            changed = true;
                            MonsterConfigMap[monsterID].Set(false);
                        }
                    }
                    else if (tier == 1)
                    {
                        // Uncommon monsters are only allowed if you don't have the corresponding uncommon or rare monster.
                        var uncommonCount = monsterCounts.ContainsKey((int)monsterID) ? monsterCounts[(int)monsterID] : 0;
                        var rareCount = monsterCounts.ContainsKey((int)(monsterID + 1)) ? monsterCounts[(int)(monsterID + 1)] : 0;

                        var newValue = uncommonCount == 0 && rareCount == 0;

                        if (MonsterConfigMap[monsterID].Get() != newValue)
                        {
                            changed = true;
                            MonsterConfigMap[monsterID].Set(newValue);
                        }
                    }
                    else if (tier == 2)
                    {
                        // Rare monsters are only allowed if you don't have the corresponding rare monster.
                        var rareCount = monsterCounts.ContainsKey((int)monsterID) ? monsterCounts[(int)monsterID] : 0;

                        var newValue = rareCount == 0;

                        if (MonsterConfigMap[monsterID].Get() != newValue)
                        {
                            changed = true;
                            MonsterConfigMap[monsterID].Set(newValue);
                        }
                    }
                }

                for (var i = firstMonster; i <= lastMonster; i++)
                {
                    UpdateMonsterSetting(i);
                }

                if (changed)
                {
                    Log($"Smart Monster Settings updated based on current roster.", Color.LightGreen);

                    _configuration?.Save();
                }
            }
            catch (Exception ex)
            {
                Log($"Error updating Smart Monster Settings: {ex.Message}", Color.OrangeRed);
            }
        }

        /// <summary>
        /// Generates a dictionary of unit data by slot.
        /// </summary>
        private Dictionary<int, (int, int, int, int)> GetUnits()
        {
            var units = new Dictionary<int, (int, int, int, int)>();

            for (int i = 0; i <= 54; i++)
            {
                var unitDataBase = GameData.UnitDataAddress + (nuint)(i * 0x258);
                var spriteSet = Memory.Instance.Read<byte>(unitDataBase + 0);
                var unitIndex = Memory.Instance.Read<byte>(unitDataBase + 1);
                var job = Memory.Instance.Read<byte>(unitDataBase + 2);
                var index2 = Memory.Instance.Read<byte>(unitDataBase + 0x2C);

                units.Add(i, (spriteSet, unitIndex, job, index2));
            }

            return units;
        }

        /// <summary>
        /// Check if any unit in the roster knows Poach.
        /// </summary>
        private bool AnyRosterUnitKnowsPoach()
        {
            if (GameData.UnitDataAddress == 0)
            {
                return false;
            }

            var entryOffset = JobLearnedAbilitiesOffset + (JobLearnedAbilitiesStride * ThiefLocalJobNumber);
            var bitByte = PoachAbilitySlot >> 3;
            var bitMask = 1 << (7 - (PoachAbilitySlot & 7));

            for (int i = 0; i <= 54; i++)
            {
                var unitDataBase = GameData.UnitDataAddress + (nuint)(i * 0x258);
                if (Memory.Instance.Read<byte>(unitDataBase + 0x01) != 0xFF)
                {
                    var learnedByte = Memory.Instance.Read<byte>(unitDataBase + (nuint)(entryOffset + bitByte));

                    if ((learnedByte & bitMask) != 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// If RequirePoachForRewards is enabled, verify at least one unit knows Poach.
        /// </summary>
        private bool AutoPoachRewardsAllowed => !_configuration.Require_Poach_For_Rewards || AnyRosterUnitKnowsPoach();

        /// <summary>
        /// Generate and poach an egg from all monster units.
        /// </summary>
        void PoachFromUnits()
        {
            _spoilsOverlay.LastCarcassList.Clear();
            _spoilsOverlay.LastPremiumCarcassList.Clear();
            _spoilsOverlay.LastSoldCarcassList.Clear();
            _spoilsOverlay.LastOverstockCarcassGil = 0;

            if (_configuration.Smart_Monster_Settings)
            {
                UpdateSmartMonsterSettings();

            }
            if (!AutoPoachRewardsAllowed)
            {
                Log($"No unit in the roster has learned Poach (AbilityID 0x{PoachAbilityID:X}); skipping AutoPoach rewards.", Color.Orange);
                return;
            }

            for (int i = 0; i <= 54; i++)
            {
                GenerateEgg(i);
            }
        }

        /// <summary>
        /// If slot contains a monster, generate roll a chance to generate an egg and poach it.
        /// </summary>
        private void GenerateEgg(int i)
        {
            try
            {
                var rosterUnit = GameData.GetRosterUnit(i);

                var unitDataBase = GameData.UnitDataAddress + (nuint)(i * 0x258);
                var unitIndex = rosterUnit.GetUnitIndex();
                var jobId = rosterUnit.GetJob();

                // Skip empty slots.
                if (unitIndex == 0xff)
                {
                    return;
                }

                // Skip non-monster units.
                if (jobId < 94 || jobId > 141)
                {
                    return;
                }

                var job = GameData.GetJob(jobId);

                var jobCommonPoach = job.GetCommonPoach();
                var jobRarePoach = job.GetRarePoach();
                var jobEggId = job.GetEggId();
                var jobName = job.GetName();

                //Log($"Monster {i}: Job: {jobName}(0x{job:X})");
                var rng = Random.Shared.Next(256);
                var eggRarity = 0;
                var generatedMonsterID = -1;

                if (rng < _configuration.Rare_Egg_AutoPoach_Rate)        // Default: 6
                {
                    eggRarity = 3;
                }
                else if (rng < _configuration.Uncommon_Egg_AutoPoach_Rate) // Default: 16
                {
                    eggRarity = 2;
                }
                else if (rng < _configuration.Common_Egg_AutoPoach_Rate) // Default: 32
                {
                    eggRarity = 1;
                }

                if (eggRarity > 0)
                {
                    var egg = GameData.GetEgg(jobEggId);
                    var EggCommonMonster = egg.GetCommonMonster();
                    var EggUncommonMonster = egg.GetUncommonMonster();
                    var EggRareMonster = egg.GetRareMonster();

                    if (eggRarity == 1)
                    {
                        generatedMonsterID = EggCommonMonster;
                    }
                    else if (eggRarity == 2)
                    {
                        generatedMonsterID = EggUncommonMonster;
                    }
                    else if (eggRarity == 3)
                    {
                        generatedMonsterID = EggRareMonster;
                    }
                }

                if (generatedMonsterID != -1)
                {
                    var generatedMonsterJob = GameData.GetJob(generatedMonsterID);

                    var generatedMonsterJobCommonPoach = generatedMonsterJob.GetCommonPoach();
                    var generatedMonsterJobRarePoach = generatedMonsterJob.GetRarePoach();

                    var generatedMonsterJobName = generatedMonsterJob.GetName();

                    Log($"Monster {i} ({jobName}) rolled rarity: {eggRarity}({rng}): Monster: {generatedMonsterJobName}(0x{generatedMonsterID:X})", Color.LawnGreen);

                    var rollPoachID = generatedMonsterJobCommonPoach;

                    var poachRarityRoll = Random.Shared.Next(256);

                    if (poachRarityRoll <= _configuration.Premium_Poach_Rate) // Default: 31
                    {
                        rollPoachID = generatedMonsterJobRarePoach;
                    }

                    var poachItem = GameData.GetPoachItem(rollPoachID);
                    var carcassItemName = poachItem.GetName();

                    var carcassCount = GameData.GetCarcassCount(rollPoachID);

                    if (carcassCount < 99)
                    {
                        if (carcassItemName.Contains("+"))
                        {
                            _spoilsOverlay.LastPremiumCarcassList.Add(carcassItemName);
                        }
                        else
                        {
                            _spoilsOverlay.LastCarcassList.Add(carcassItemName);
                        }

                        carcassCount++;
                        GameData.SetCarcassCount(rollPoachID, carcassCount);
                        Log($"Obtained {carcassItemName}, total count: {carcassCount}");
                    }
                    else
                    {
                        var carcassValue = poachItem.GetValue() / 2;

                        _spoilsOverlay.LastOverstockCarcassGil += carcassValue;
                        _spoilsOverlay.LastSoldCarcassList.Add((carcassItemName, carcassValue));

                        var newWarFunds = IncrementWarFunds_Func(carcassValue);
                        var originalWarFunds = newWarFunds - carcassValue;
                        Log($"Already have 99 of {carcassItemName}, sold for {carcassValue}. {originalWarFunds} -> {newWarFunds}");
                    }
                }
                else
                {
                    Log($"Monster {i} ({jobName}) failed egg roll: {rng}", Color.Salmon);
                }
            }
            catch (Exception ex)
            {
                Log($"Failed while generating egg for unit {i}: {ex.Message}", Color.Red);
                return;
            }
        }

        /// <summary>
        /// Generate and poach an egg from a specific monster ID.
        /// </summary>
        private void PoachCulledEgg(MonsterID monsterID)
        {
            if (GameData.NexModulePointerAddress == 0 || GameData.CarcassCountsAddress == 0 || _toastOverlay == null ||
                GameData.GetTable_Func == null || GameData.NexSearchRow1K_Func == null || GameData.NexGetRowData_Func == null)
            {
                return;
            }

            try
            {
                var job = GameData.GetJob((int)monsterID);

                var jobCommonPoach = job.GetCommonPoach();
                var jobRarePoach = job.GetRarePoach();

                var generatedMonsterJobName = job.GetName();

                var rollPoachId = jobCommonPoach;

                if (Random.Shared.Next(256) <= _configuration.Premium_Poach_Rate) // Default: 31
                {
                    rollPoachId = jobRarePoach;
                }

                var poachItem = GameData.GetPoachItem(rollPoachId);
                var carcassItemName = poachItem.GetName();

                var isPremium = carcassItemName.Contains("+");
                var carcassCount = GameData.GetCarcassCount(rollPoachId);

                if (carcassCount < 99)
                {
                    carcassCount++;
                    GameData.SetCarcassCount(rollPoachId, carcassCount);

                    _toastOverlay.AddMessage($"AutoPoached {generatedMonsterJobName}", isPremium ? Color.MediumPurple : Color.LightGray);
                    Log($"Poach: obtained {carcassItemName}, total count: {carcassCount}");
                }
                else
                {
                    var carcassValue = poachItem.GetValue() / 2;

                    if (IncrementWarFunds_Func != null)
                    {
                        var newWarFunds = IncrementWarFunds_Func(carcassValue);
                        var originalWarFunds = newWarFunds - carcassValue;
                        Log($"Poach: already have 99 of {carcassItemName}, sold for {carcassValue}. {originalWarFunds} -> {newWarFunds}");
                    }

                    _toastOverlay.AddMessage($"{carcassItemName} overstock sold for {carcassValue} gil", Color.Gold);
                }
            }
            catch (Exception ex)
            {
                Log($"Poach failed: {ex}", Color.OrangeRed);
            }
        }

        void TestOverlay(int monsterJob)
        {
            ////_logger.WriteLine($"Poaching monster of job: 0x{monsterJob:X}");

            //var jobTable = GetTablePointer(0x2E);
            //var poachItemTable = GetTablePointer(0xEC);
            //var itemTable = GetTablePointer(0x2D);

            //var jobRowData = GetRowPointer(jobTable, monsterJob);

            //var jobCommonPoach = Memory.Instance.Read<int>((nuint)(jobRowData + 0x24));
            //var jobRarePoach = Memory.Instance.Read<int>((nuint)(jobRowData + 0x28));

            //var jobNamePointer = (jobRowData + 0x8) + Memory.Instance.Read<UInt32>((nuint)(jobRowData + 0x8));
            //var jobName = "blank";

            //jobName = Marshal.PtrToStringAnsi((nint)jobNamePointer);

            //var commonPoachItem = GetRowPointer(poachItemTable, jobCommonPoach);
            //var rarePoachItem = GetRowPointer(poachItemTable, jobRarePoach);

            //if (_configuration.Logging)
            //{
            //    Log($"Job Name: 0x{jobNamePointer:X} {jobName}: {jobCommonPoach}, {jobRarePoach}", Color.DeepSkyBlue);
            //}
            _spoilsOverlay.WindowOpen = !_spoilsOverlay.WindowOpen;

            _spoilsOverlay.LastCarcassList.Clear();
            _spoilsOverlay.LastPremiumCarcassList.Clear();
            _spoilsOverlay.LastSoldCarcassList.Clear();

            _spoilsOverlay.LastCarcassList.Add("Test Carcass A");
            _spoilsOverlay.LastCarcassList.Add("Test Carcass B");
            _spoilsOverlay.LastCarcassList.Add("Test Carcass C");
            _spoilsOverlay.LastPremiumCarcassList.Add("Test Carcass D+");
            _spoilsOverlay.LastPremiumCarcassList.Add("Test Carcass E+");
            _spoilsOverlay.LastPremiumCarcassList.Add("Test Carcass F+");
            _spoilsOverlay.LastSoldCarcassList.Add(("Test Sold Carcass G", 1000));
            _spoilsOverlay.LastSoldCarcassList.Add(("Test Sold Carcass H", 50000));
            _spoilsOverlay.LastSoldCarcassList.Add(("Test Sold Carcass I+", 120000));
            _spoilsOverlay.LastOverstockCarcassGil = 171000;
        }

        public void ModLog(string text, Color color = default)
        {
            if (!_configuration.Logging_Enabled)
            {
                return;
            }

            if (color == default)
            {
                color = Color.White;
            }

            if (_imGuiShell != null)
            {
                _imGuiShell.LogWriteLine(_modConfig.ModId, text, color, LoggerOutputTargetFlags.All);
            } else
            {
                _logger.WriteLine($"[{_modConfig.ModId}] {text}", color);
            }
        }

        #region Standard Overrides
        public override void ConfigurationUpdated(Config configuration)
        {
            _configuration = configuration;
            
            if (settingsMenu != null)
            {
                settingsMenu.Configuration = configuration;
            }

            if (_toastOverlay != null)
            {
                _toastOverlay.Configuration = configuration;
            }

            if (_spoilsOverlay != null)
            {
                _spoilsOverlay.Configuration = configuration;
            }

            _logger.WriteLine($"[{_modConfig.ModId}] Config Updated.");
        }
        #endregion

        #region For Exports, Serialization etc.
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public Mod() { }
#pragma warning restore CS8618
        #endregion
    }
}