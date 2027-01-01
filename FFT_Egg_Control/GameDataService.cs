using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory;
using Reloaded.Memory.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using static FFT_Egg_Control.Constants.Constants;
using static FFT_Egg_Control.GameDataService;

namespace FFT_Egg_Control
{
    public class GameDataService
    {
        #region NexFuncs
        [Function(CallingConventions.Microsoft)]
        public delegate UInt64 GetTable(UInt64 nexModule, int tableID);
        public GetTable GetTable_Func;

        [Function(CallingConventions.Microsoft)]
        public delegate UInt64 NexSearchRow1K(UInt64 table, int key);
        public NexSearchRow1K NexSearchRow1K_Func;

        [Function(CallingConventions.Microsoft)]
        public delegate UInt64 NexGetRowData(UInt64 row);
        public NexGetRowData NexGetRowData_Func;
        #endregion

        public Dictionary<MonsterID, (string CommonName, string RareName)> PoachRewards { get; private set; }

        public nuint NexModulePointerAddress;
        public nuint CarcassCountsAddress;
        public nuint UnitDataAddress;

        public nuint ChrIndexAddress;
        public nuint ChrListRva;

        public delegate void LogFunc(string text, Color color = default);
        private LogFunc log;
        
        public const int JobTableId = 0x2E;
        public const int EggTableId = 0x136;
        public const int ItemTableId = 0x2D;
        public const int PoachItemTableId = 0xEC;
        
        public GameDataService(LogFunc log)
        {
            this.log = log;
        }

        public void Initialize()
        {
            PoachRewards = new Dictionary<MonsterID, (string, string)>();

            //var generatedMonsterJob = GetRowPointer(JobTable, job);

            //var generatedMonsterJobCommonPoach = Memory.Instance.Read<int>((nuint)(generatedMonsterJob + 0x24));
            //var generatedMonsterJobRarePoach = Memory.Instance.Read<int>((nuint)(generatedMonsterJob + 0x28));

            //var generatedMonsterJobNamePointer = (generatedMonsterJob + 0x8) + Memory.Instance.Read<UInt32>((nuint)(generatedMonsterJob + 0x8));
            //var generatedMonsterJobName = "blank";
            //generatedMonsterJobName = Marshal.PtrToStringAnsi((nint)generatedMonsterJobNamePointer);

            //Log($"Monster {i} ({jobName}) rolled rarity: {eggRarity}({rng}): Monster: {generatedMonsterJobName}(0x{generatedMonsterID:X})", Color.LawnGreen);

            //var rollPoachID = generatedMonsterJobCommonPoach;

            //var poachRarityRoll = Random.Shared.Next(256);

            //if (poachRarityRoll <= _configuration.Premium_Poach_Rate) // Default: 31
            //{
            //    rollPoachID = generatedMonsterJobRarePoach;
            //}

            //var poachItem = GetPoachItemData(rollPoachID);
            //var carcassItemNamePointer = (poachItem + 0x8) + Memory.Instance.Read<UInt32>((nuint)(poachItem + 0x8));
            //var carcassItemName = "blank";
            //carcassItemName = Marshal.PtrToStringAnsi((nint)carcassItemNamePointer).Replace("<Icon=103>", "+");

            //var carcassAddress = (nuint)(CarcassCountsAddress + (nuint)rollPoachID);
            //var carcassCount = Memory.Instance.Read<byte>(carcassAddress);

            //if (carcassCount < 99)
            //{
            //    if (carcassItemName.Contains("+"))
            //    {
            //        _spoilsOverlay.LastPremiumCarcassList.Add(carcassItemName);
            //    }
            //    else
            //    {
            //        _spoilsOverlay.LastCarcassList.Add(carcassItemName);
            //    }

            //    carcassCount++;
            //    Memory.Instance.SafeWrite(carcassAddress, new Span<byte>([carcassCount]));
            //    Log($"Obtained {carcassItemName}, total count: {carcassCount}");
            //}
            //else
            //{
            //    var carcassValue = Memory.Instance.Read<int>((nuint)(poachItem + 0x28)) / 2;

            //    _spoilsOverlay.LastOverstockCarcassGil += carcassValue;
            //    _spoilsOverlay.LastSoldCarcassList.Add((carcassItemName, carcassValue));

            //    var newWarFunds = GameData.IncrementWarFunds_Func(carcassValue);
            //    var originalWarFunds = newWarFunds - carcassValue;
            //    Log($"Already have 99 of {carcassItemName}, sold for {carcassValue}. {originalWarFunds} -> {newWarFunds}");
            //}

        }

        private Dictionary<int, ulong> tablePointerCache = new();
        private Dictionary<(ulong tablePointer, int key), ulong> rowPointerCache = new();
        private Dictionary<int, Job> jobCache = new();
        private Dictionary<int, PoachItem> poachItemCache = new();
        private Dictionary<int, Item> itemCache = new();
        private Dictionary<int, Egg> eggCache = new();
        private Dictionary<int, RosterUnit> rosterUnitCache = new();
        public abstract class DataEntry
        {
            internal ulong pointer { get; init; }
            public int Id { get; init; }
            protected readonly GameDataService gameDataService;
            public abstract int TableId { get; }
            public ulong TablePointer => gameDataService.GetTablePointer(TableId);
            public DataEntry(int id, GameDataService service)
            {
                Id = id;
                gameDataService = service;

                try
                {
                    pointer = gameDataService.GetRowPointer(TablePointer, id);
                }
                catch (Exception ex)
                {
                    gameDataService.log($"Failed to get pointer for DataEntry {id} of type {this.GetType().Name}: {ex.Message}");
                    throw;
                }
            }
        }

        public class Item : DataEntry
        {
            public override int TableId => 0x2D;
            public Item(int id, GameDataService service) : base(id, service) { }

            public string Name
            {
                get
                {
                    return "";
                }
            }

            public int GetItemCount(int itemId)
            {
                //return Memory.Instance.Read<byte>((nuint)(this. + i));
                return 0;
            }
        }

        public class Egg : DataEntry
        {
            public override int TableId => 0x136;
            public Egg(int id, GameDataService service) : base(id, service) { }

            public int GetCommonMonster()
            {
                return Memory.Instance.Read<int>((nuint)pointer + 0x8);
            }
            public int GetUncommonMonster()
            {
                return Memory.Instance.Read<int>((nuint)pointer + 0xC);
            }
            public int GetRareMonster()
            {
                return Memory.Instance.Read<int>((nuint)pointer + 0x10);
            }
        }

        public class Job : DataEntry
        {
            public override int TableId => 0x2E;
            public Job(int id, GameDataService service) : base(id, service) { }

            public string GetName()
            {
                var jobNamePointer = (pointer + 0x8) + Memory.Instance.Read<UInt32>((nuint)(pointer + 0x8));
                var jobName = "N/A";
                jobName = Marshal.PtrToStringAnsi((nint)jobNamePointer);
                return jobName;
            }

            public int GetCommonPoach()
            {
                return Memory.Instance.Read<byte>((nuint)pointer + 0x24);
            }
            public int GetRarePoach()
            {
                return Memory.Instance.Read<byte>((nuint)pointer + 0x28);
            }
            public int GetEggId()
            {
                return Memory.Instance.Read<byte>((nuint)pointer + 0x34);
            }
        }

        public class PoachItem : DataEntry
        {
            public override int TableId => 0xEC;
            public PoachItem(int id, GameDataService service) : base(id, service) { }
            public string GetName()
            {
                var carcassItemNamePointer = (pointer + 0x8) + Memory.Instance.Read<UInt32>((nuint)(pointer + 0x8));
                var carcassItemName = "blank";
                return carcassItemName = Marshal.PtrToStringAnsi((nint)carcassItemNamePointer).Replace("<Icon=103>", "+");
            }

            public int GetValue()
            {
                return Memory.Instance.Read<int>((nuint)(pointer + 0x28));
            }
        }

        public ulong GetTablePointer(int tableID)
        {
            if (tablePointerCache.TryGetValue(tableID, out var cachedPointer))
            {
                return cachedPointer;
            }

            try
            {
                var nexModule = Memory.Instance.Read<UInt64>(NexModulePointerAddress);
                var result = GetTable_Func(nexModule, tableID);

                tablePointerCache[tableID] = result;

                return result;
            }
            catch (Exception ex)
            {
                log($"Error retrieving table pointer for table ID {tableID}: {ex.Message}", Color.Red);
                throw;
            }
        }

        public ulong GetRowPointer(ulong tablePointer, int key)
        {
            if (rowPointerCache.TryGetValue((tablePointer, key), out var cachedRowPointer))
            {
                return cachedRowPointer;
            }

            try
            {
                var row = NexSearchRow1K_Func(tablePointer, key);
                var result = NexGetRowData_Func(row);

                rowPointerCache.Add((tablePointer, key), result);

                return result;
            }
            catch (Exception ex)
            {
                log($"Error retrieving row data for table pointer {tablePointer} and key {key}: {ex.Message}", Color.Red);
                throw;
            }
        }

        public Job GetJob(int jobID)
        {
            if (jobCache.TryGetValue(jobID, out var cachedJobRow))
            {
                return cachedJobRow;
            }

            try
            {
                var jobRowData = new Job(jobID, this);

                jobCache[jobID] = jobRowData;

                return jobRowData;
            }
            catch (Exception ex)
            {
                log($"Error retrieving job data for job ID {jobID}: {ex.Message}", Color.Red);
                throw;
            }
        }

        public PoachItem GetPoachItem(int poachId)
        {
            if (poachItemCache.TryGetValue(poachId, out var cachedPoachItem))
            {
                return cachedPoachItem;
            }

            try
            {
                var poachItem = new PoachItem(poachId, this);

                poachItemCache[poachId] = poachItem;

                return poachItem;
            }
            catch (Exception ex)
            {
                log($"Error retrieving poach item data for poach ID {poachId}: {ex.Message}", Color.Red);
                throw;
            }
        }

        public Item GetItem(int itemId)
        {
            if (itemCache.TryGetValue(itemId, out var cachedItem))
            {
                return cachedItem;
            }

            try
            {


                var item = new Item(itemId, this);

                itemCache[itemId] = item;

                return item;
            }
            catch (Exception ex)
            {
                log($"Error retrieving item data for item ID {itemId}: {ex.Message}", Color.Red);
                throw;
            }
        }

        public Egg GetEgg(int eggId)
        {
            if (eggCache.TryGetValue(eggId, out var cachedEggItem))
            {
                return cachedEggItem;
            }

            try
            {
                var egg = new Egg(eggId, this);

                eggCache[eggId] = egg;

                return egg;
            }
            catch (Exception ex)
            {
                log($"Error retrieving egg data for egg ID {eggId}: {ex.Message}", Color.Red);
                throw;
            }
        }

        public RosterUnit GetRosterUnit(int saveSlot)
        {
            if (rosterUnitCache.TryGetValue(saveSlot, out var cachedRosterUnit))
            {
                return cachedRosterUnit;
            }

            try
            {
                var rosterUnit = new RosterUnit(saveSlot, this);

                rosterUnitCache[saveSlot] = rosterUnit;

                return rosterUnit;
            }
            catch (Exception ex)
            {
                log($"Error retrieving rosterUnit data for slot {saveSlot}: {ex.Message}", Color.Red);
                throw;
            }
        }

        public byte GetCarcassCount(int carcassId)
        {
            return Memory.Instance.Read<byte>(CarcassCountsAddress + (nuint)carcassId);
        }

        public void SetCarcassCount(int carcassId, byte count)
        {
            Memory.Instance.SafeWrite(CarcassCountsAddress + (nuint)carcassId, new Span<byte>([count]));
        }
        
        public readonly record struct DismissedUnit(sbyte ChrIndex, ushort SaveSlot, byte SpriteSet, byte UnitIndex, byte Job, byte Index2)
        {
            public bool IsMonster => (MonsterID)Job is >= MonsterID.Chocobo and <= MonsterID.Tiamat;

            public MonsterID MonsterType => (MonsterID)Job;
        }

        public RosterUnit? ReadDismissedUnit()
        {
            if (ChrIndexAddress == 0 || ChrListRva == 0 || UnitDataAddress == 0)
            {
                return null;
            }

            var chrIndex = Memory.Instance.Read<sbyte>(ChrIndexAddress);
            if (chrIndex < 0)
            {
                return null;
            }

            var imageBase = (nuint)Process.GetCurrentProcess().MainModule.BaseAddress;
            var chrEntry = ChrListRva + imageBase + (nuint)(chrIndex * 8);
            var chr = Memory.Instance.Read<nuint>(chrEntry);
            if (chr == 0)
            {
                return null;
            }

            var saveSlot = Memory.Instance.Read<UInt16>(chr + 0x2C);
            if (saveSlot > 54)
            {
                return null;
            }

            var unit = GetRosterUnit(saveSlot);

            return unit;
        }

        public class RosterUnit
        {
            public int SaveSlot { get; init; }
            private nuint baseAddress { get; init; }
            protected readonly GameDataService gameDataService;

            public bool IsMonster => (MonsterID)GetJob() is >= MonsterID.Chocobo and <= MonsterID.Tiamat;
            public MonsterID MonsterType => (MonsterID)GetJob();

            public RosterUnit(int saveSlot, GameDataService dataService)
            {
                gameDataService = dataService;
                baseAddress = gameDataService.UnitDataAddress + (nuint)(saveSlot * 0x258);
            }

            public byte GetSpriteSet()
            {
                return Memory.Instance.Read<byte>(baseAddress + 0x0);
            }

            public byte GetUnitIndex()
            {
                return Memory.Instance.Read<byte>(baseAddress + 0x1);
            }

            public byte GetJob()
            {
                return Memory.Instance.Read<byte>(baseAddress + 0x2);
            }

            public byte GetIndex2()
            {
                return Memory.Instance.Read<byte>(baseAddress + 0x2C);
            }
        }
    }
}
