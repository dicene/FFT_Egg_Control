using FFT_Egg_Control.Configuration;
using NenTools.ImGui.Interfaces;
using NenTools.ImGui.Interfaces.Shell;
using System.Drawing;
using System.Numerics;
using static FFT_Egg_Control.Constants.Constants;

namespace FFT_Egg_Control
{
    public static class ExtensionMethods
    {
        public static Vector4 ToV4(this Color color) => new(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
    }

    [ImGuiMenu(Category = "Mods", Priority = 0, Owner = "Egg Control")]
    public class SettingsMenu : IImGuiComponent
    {
        public Config Configuration { get; set; }

        public SettingsMenu(Config configuration)
        {
            Configuration = configuration;
            LoadConfig();
        }

        public IImGui imGui { get; set; }

        public bool IsOverlay => false;
        public bool WindowOpen = true;

        private bool ConfigChanged = false;

        private bool Egg_Culling_Enabled;
        private bool Egg_AutoPoach_Enabled;
        private bool Dismiss_Poaching_Enabled;
        private bool AfterBattle_Poaching_Enabled;
        private bool Require_Poach_For_Rewards;
        private bool Walking_Poach_Toast_Enabled;
        private int Walking_Poach_Toast_Duration;
        private bool Logging_Enabled;

        private int Rare_Egg_AutoPoach_Rate;
        private int Uncommon_Egg_AutoPoach_Rate;
        private int Common_Egg_AutoPoach_Rate;
        private int Premium_Poach_Rate;

        private bool Smart_Monster_Settings;

        private bool Keep_Chocobos_Eggs;
        private bool Keep_Black_Chocobos_Eggs;
        private bool Keep_Red_Chocobos_Eggs;
        private bool Keep_Goblins_Eggs;
        private bool Keep_Black_Goblins_Eggs;
        private bool Keep_Gobbledygooks_Eggs;
        private bool Keep_Bombs_Eggs;
        private bool Keep_Grenades_Eggs;
        private bool Keep_Exploders_Eggs;
        private bool Keep_Red_Panthers_Eggs;
        private bool Keep_Coeurls_Eggs;
        private bool Keep_Vampire_Cats_Eggs;
        private bool Keep_Piscodaemons_Eggs;
        private bool Keep_Squidrakens_Eggs;
        private bool Keep_Mindflayers_Eggs;
        private bool Keep_Skeletons_Eggs;
        private bool Keep_Bonesnatchs_Eggs;
        private bool Keep_Skeletal_Fiends_Eggs;
        private bool Keep_Ghouls_Eggs;
        private bool Keep_Ghasts_Eggs;
        private bool Keep_Revenants_Eggs;
        private bool Keep_Floating_Eyes_Eggs;
        private bool Keep_Ahrimans_Eggs;
        private bool Keep_Plague_Horrors_Eggs;
        private bool Keep_Jura_Aeviss_Eggs;
        private bool Keep_Steelhawks_Eggs;
        private bool Keep_Cockatrices_Eggs;
        private bool Keep_Pigs_Eggs;
        private bool Keep_Swines_Eggs;
        private bool Keep_Wild_Boars_Eggs;
        private bool Keep_Dryads_Eggs;
        private bool Keep_Treants_Eggs;
        private bool Keep_Elder_Treants_Eggs;
        private bool Keep_Wisenkins_Eggs;
        private bool Keep_Minotaurs_Eggs;
        private bool Keep_Sekhrets_Eggs;
        private bool Keep_Malboros_Eggs;
        private bool Keep_Ochus_Eggs;
        private bool Keep_Greater_Malboros_Eggs;
        private bool Keep_Behemoths_Eggs;
        private bool Keep_Behemoth_Kings_Eggs;
        private bool Keep_Dark_Behemoths_Eggs;
        private bool Keep_Dragons_Eggs;
        private bool Keep_Blue_Dragons_Eggs;
        private bool Keep_Red_Dragons_Eggs;
        private bool Keep_Hydras_Eggs;
        private bool Keep_Greater_Hydras_Eggs;
        private bool Keep_Tiamats_Eggs;

        private bool AutoPoach_Chocobos;
        private bool AutoPoach_Black_Chocobos;
        private bool AutoPoach_Red_Chocobos;
        private bool AutoPoach_Goblins;
        private bool AutoPoach_Black_Goblins;
        private bool AutoPoach_Gobbledygooks;
        private bool AutoPoach_Bombs;
        private bool AutoPoach_Grenades;
        private bool AutoPoach_Exploders;
        private bool AutoPoach_Red_Panthers;
        private bool AutoPoach_Coeurls;
        private bool AutoPoach_Vampire_Cats;
        private bool AutoPoach_Piscodaemons;
        private bool AutoPoach_Squidrakens;
        private bool AutoPoach_Mindflayers;
        private bool AutoPoach_Skeletons;
        private bool AutoPoach_Bonesnatchs;
        private bool AutoPoach_Skeletal_Fiends;
        private bool AutoPoach_Ghouls;
        private bool AutoPoach_Ghasts;
        private bool AutoPoach_Revenants;
        private bool AutoPoach_Floating_Eyes;
        private bool AutoPoach_Ahrimans;
        private bool AutoPoach_Plague_Horrors;
        private bool AutoPoach_Jura_Aeviss;
        private bool AutoPoach_Steelhawks;
        private bool AutoPoach_Cockatrices;
        private bool AutoPoach_Pigs;
        private bool AutoPoach_Swines;
        private bool AutoPoach_Wild_Boars;
        private bool AutoPoach_Dryads;
        private bool AutoPoach_Treants;
        private bool AutoPoach_Elder_Treants;
        private bool AutoPoach_Wisenkins;
        private bool AutoPoach_Minotaurs;
        private bool AutoPoach_Sekhrets;
        private bool AutoPoach_Malboros;
        private bool AutoPoach_Ochus;
        private bool AutoPoach_Greater_Malboros;
        private bool AutoPoach_Behemoths;
        private bool AutoPoach_Behemoth_Kings;
        private bool AutoPoach_Dark_Behemoths;
        private bool AutoPoach_Dragons;
        private bool AutoPoach_Blue_Dragons;
        private bool AutoPoach_Red_Dragons;
        private bool AutoPoach_Hydras;
        private bool AutoPoach_Greater_Hydras;
        private bool AutoPoach_Tiamats;

        public Action PoachAction { get; set; }
        public Action CarcassCountAction { get; set; }
        public Action UpdateSmartMonsterSettings { get; set; }
        public Func<Dictionary<int, int>> GetUnitCountAction { get; set; }
        public Func<Dictionary<int, (int, int, int, int)>> GetUnitsAction { get; set; }
        // Invoked with the new value when the "AutoPoach Manually Dismissed Monsters and Eggs" toggle changes,
        // so the game's "Release" text can be swapped for "Poach" and back.
        public Action<bool> OverrideReleaseTextAction { get; set; }
        //public Dictionary<MonsterID, Func<bool>> MonsterIDToConfigMap { get; set; }
        public Dictionary<MonsterID, Mod.BoolSetting> MonsterConfigMap { get; set; }
        public Dictionary<int, int> MonsterUnitCount => GetUnitCountAction();
        public bool EnabledChanged = false;

        public void RenderMenu(IImGuiShell imGuiShell)
        {
            if (imGui.MenuItem("Egg Control"))
            {
                WindowOpen = true;
            }
        }

        public void Render(IImGuiShell imGuiShell)
        {
            try
            {
                if (WindowOpen)
                {
                    var size = imGui.GetMainViewport().Size;
                    var workSize = imGui.GetMainViewport().WorkSize;

                    imGui.SetNextWindowSize(new Vector2(400, workSize.Y * 0.8f), ImGuiCond.ImGuiCond_Appearing);
                    imGui.SetNextWindowPos(new Vector2(size.X - 400 - 100, workSize.Y * 0.2f / 2f), ImGuiCond.ImGuiCond_Appearing);
                    var result = imGui.Begin("Egg Control Settings", ref WindowOpen, ImGuiWindowFlags.ImGuiWindowFlags_None);

                    if (imGui.IsWindowCollapsed())
                    {
                        imGui.End();
                        return;
                    }

                    //imGui.Text($"Size: {size.X}, {size.Y}");
                    //imGui.Text($"WorkSize: {workSize.X}, {workSize.Y}");

                    if (imGui.Button("Test overlay!"))
                    {
                        PoachAction?.Invoke();
                    }

                    //var units = GetUnitsAction();
                    //foreach ((int i, (int spriteSet, int unitIndex, int job, int index2)) in units)
                    //{
                    //    imGui.Text($"Unit {i}: SpriteSet=0x{spriteSet:X}, UnitIndex=0x{unitIndex:X}, Job=0x{job:X}, Index2=0x{index2:X}");
                    //}

                    LoadConfig();

                    ConfigChanged = false;

                    if (imGui.CollapsingHeader("General Settings"u8, ImGuiTreeNodeFlags.ImGuiTreeNodeFlags_DefaultOpen))
                    {
                        ConfigChanged = ConfigChanged || imGui.Checkbox("Log Debug Information", ref Logging_Enabled);
                        ConfigChanged = ConfigChanged || imGui.Checkbox("Cull Unwanted Eggs", ref Egg_Culling_Enabled);
                        ConfigChanged = ConfigChanged || imGui.Checkbox("AutoPoach Culled Eggs", ref Egg_AutoPoach_Enabled);
                        var dismissPoachingChanged = imGui.Checkbox("AutoPoach Manually Dismissed Monsters and Eggs", ref Dismiss_Poaching_Enabled);
                        ConfigChanged = ConfigChanged || dismissPoachingChanged;
                        if (dismissPoachingChanged)
                        {
                            OverrideReleaseTextAction?.Invoke(Dismiss_Poaching_Enabled);
                        }
                        ConfigChanged = ConfigChanged || imGui.Checkbox("AfterBattle AutoPoaching", ref AfterBattle_Poaching_Enabled);
                        ConfigChanged = ConfigChanged || imGui.Checkbox("Require Poach Ability For AutoPoach Rewards", ref Require_Poach_For_Rewards);
                        ConfigChanged = ConfigChanged || imGui.Checkbox("Show Walking AutoPoach Toast", ref Walking_Poach_Toast_Enabled);

                        if (Walking_Poach_Toast_Enabled)
                        {
                            ConfigChanged = ConfigChanged || imGui.SliderInt("Walking AutoPoach Toast Duration (s)", ref Walking_Poach_Toast_Duration, 1, 30);
                        }
                    }

                    var toggleTextMaxWidth = imGui.CalcTextSize("Uncommon Egg AutoPoach Rate:");

                    imGui.Separator();
                    if (imGui.CollapsingHeader("AutoPoach Odds"u8, ImGuiTreeNodeFlags.ImGuiTreeNodeFlags_SpanFullWidth | ImGuiTreeNodeFlags.ImGuiTreeNodeFlags_DefaultOpen))
                    {
                        //if (imGui.BeginTable("AutoPoach Odds Table"u8, 3, ImGuiTableFlags.ImGuiTableFlags_None))
                        if (imGui.BeginTable("AutoPoach Odds Table"u8, 3, ImGuiTableFlags.ImGuiTableFlags_SizingFixedFit | ImGuiTableFlags.ImGuiTableFlags_Borders))
                        {
                            imGui.TableSetupColumn("Description"u8, ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthFixed);
                            imGui.TableSetupColumn("Value Slider"u8, ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthStretch);
                            imGui.TableSetupColumn(""u8, ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthFixed);
                            //imGui.TableSetupColumnEx("Percent Chance"u8, ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthFixed, imGui.CalcTextSize("00.00%").X, 0);
                            //imGui.TableSetupColumn("Percent Chance"u8, ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthFixed);
                            //imGui.Text("AutoPoach Egg Frequency"u8);
                            //imGui.SetNextItemWidth(toggleTextMaxWidth.X);
                            //imGui.Text("Rare Egg AutoPoach Rate:");
                            //imGui.SameLine();
                            //imGui.SetNextItemWidth(150);
                            //imGui.SameLine();

                            imGui.TableNextRow();
                            imGui.TableNextColumn();
                            imGui.AlignTextToFramePadding();
                            imGui.Text("Rare Egg AutoPoach Rate"u8);
                            imGui.TableNextColumn();
                            imGui.SetNextItemWidth(-0.00001f);
                            ConfigChanged = ConfigChanged || imGui.SliderInt("##Rare_Egg_AutoPoach_Rate"u8, ref Rare_Egg_AutoPoach_Rate, 0, 255);
                            imGui.TableNextColumn();
                            //imGui.SameLine();
                            imGui.Text($"{(Rare_Egg_AutoPoach_Rate) / 255f * 100:f}%%");

                            //imGui.SetNextItemWidth(toggleTextMaxWidth.X);
                            //imGui.Text("Uncommon Egg AutoPoach Rate:");
                            //imGui.SameLine();
                            //imGui.SetNextItemWidth(150);
                            //imGui.SameLine();
                            imGui.TableNextRow();
                            imGui.TableNextColumn();
                            imGui.AlignTextToFramePadding();
                            imGui.Text("Uncommon Egg AutoPoach Rate"u8);
                            imGui.TableNextColumn();
                            imGui.SetNextItemWidth(-0.00001f);
                            ConfigChanged = ConfigChanged || imGui.SliderInt("##Uncommon_Egg_AutoPoach_Rate"u8, ref Uncommon_Egg_AutoPoach_Rate, 0, 255);
                            imGui.TableNextColumn();
                            //imGui.SameLine();
                            //var rarePercentText = $"{(Uncommon_Egg_AutoPoach_Rate - Rare_Egg_AutoPoach_Rate) / 255f * 100:f}%%";
                            //imGui.Text(rarePercentText);
                            imGui.Text($"{(Uncommon_Egg_AutoPoach_Rate - Rare_Egg_AutoPoach_Rate) / 255f * 100:f}%%");

                            //imGui.SetNextItemWidth(toggleTextMaxWidth.X);
                            //imGui.Text("Common Egg AutoPoach Rate:");
                            //imGui.SameLine();
                            //imGui.SetNextItemWidth(150);

                            imGui.TableNextRow();
                            imGui.TableNextColumn();
                            imGui.AlignTextToFramePadding();
                            imGui.Text("Common Egg AutoPoach Rate"u8);
                            imGui.TableNextColumn();
                            imGui.SetNextItemWidth(-0.00001f);
                            ConfigChanged = ConfigChanged || imGui.SliderInt("##Common_Egg_AutoPoach_Rate"u8, ref Common_Egg_AutoPoach_Rate, 0, 255);
                            imGui.TableNextColumn();
                            //imGui.SameLine();
                            imGui.Text($"{(Common_Egg_AutoPoach_Rate - Uncommon_Egg_AutoPoach_Rate) / 255f * 100:f}%%");

                            imGui.TableNextRow();
                            imGui.TableNextColumn();
                            imGui.AlignTextToFramePadding();
                            imGui.Text("AutoPoach Premium Carcass Rate"u8);
                            imGui.TableNextColumn();
                            imGui.SetNextItemWidth(-0.00001f);
                            ConfigChanged = ConfigChanged || imGui.SliderInt("##Premium_Poach_Rate"u8, ref Premium_Poach_Rate, 0, 255);
                            imGui.TableNextColumn();
                            imGui.Text($"{Premium_Poach_Rate / 255f * 100:f}%%");

                            imGui.EndTable();
                        }
                    }

                    //imGui.SetNextItemWidth(toggleTextMaxWidth.X);
                    //imGui.Text("Premium Poach Rate:");
                    //imGui.SameLine();

                    //ConfigChanged = ConfigChanged || imGui.SliderInt("Rare Egg Auto-Poach Rate", ref Rare_Egg_AutoPoach_Rate, 0, 255);
                    //ConfigChanged = ConfigChanged || imGui.SliderInt("Uncommon Egg Auto-Poach Rate", ref Uncommon_Egg_AutoPoach_Rate, 0, 255);
                    //ConfigChanged = ConfigChanged || imGui.SliderInt("Common Egg Auto-Poach Rate", ref Common_Egg_AutoPoach_Rate, 0, 255);
                    //ConfigChanged = ConfigChanged || imGui.SliderInt("Premium Auto-Poach Rate", ref Premium_Poach_Rate, 0, 255);

                    imGui.Separator();
                    //imGui.Text("Monster Auto-Poach Settings:");

                    var monsterCounts = MonsterUnitCount;

                    var maxNameSize = imGui.CalcTextSize("Greater Malboros_12345678");

                    void DrawMonsterCheckbox(MonsterID monsterID, ref bool enabledValue, ref bool autoPoachValue, bool interactable)
                    {
                        imGui.TableNextRow();
                        imGui.TableNextColumn();
                        var monsterName = monsterID.ToString().Replace("_", " ");
                        //imGui.PushItemWidth(maxNameSize.X);
                        imGui.AlignTextToFramePadding();
                        imGui.Text(monsterName);
                        //imGui.PopItemWidth();
                        //imGui.SameLine();
                        imGui.TableNextColumn();
                        var monsterCount = monsterCounts.ContainsKey((int)monsterID) ? monsterCounts[(int)monsterID] : 0;
                        imGui.TextColored(monsterCount > 0 ? Color.White.ToV4() : Color.DarkGray.ToV4(), monsterCount.ToString());
                        //imGui.SameLine();
                        imGui.TableNextColumn();

                        imGui.BeginDisabled(interactable);
                        ConfigChanged = ConfigChanged || imGui.Checkbox($"##Keep_Eggs_{monsterName}", ref enabledValue);
                        imGui.EndDisabled();

                        //ConfigChanged = ConfigChanged || imGui.Checkbox($"Enabled##{monsterName}", ref enabledValue);
                        //imGui.SameLine();

                        //imGui.TableNextColumn();
                        //ConfigChanged = ConfigChanged || imGui.Checkbox($"##AutoPoach_{monsterName}", ref autoPoachValue);
                    }

                    void TableRowSeparator()
                    {
                        //imGui.PushStyleColorImVec4(ImGuiCol.ImGuiCol_TableRowBgAlt, Color.FromArgb(125, 20, 120, 20).ToV4());
                        //imGui.PushStyleColorImVec4(ImGuiCol.ImGuiCol_TableRowBg, Color.FromArgb(125, 20, 120, 20).ToV4());
                        //imGui.TableSetBgColor(ImGuiTableBgTarget.ImGuiTableBgTarget_RowBg0, 0, -1);
                        imGui.TableNextRow();
                        //imGui.TableNextRowEx(ImGuiTableRowFlags.ImGuiTableRowFlags_None, 5f);
                        imGui.TableNextColumn();
                        //imGui.TableSetBgColor(ImGuiTableBgTarget.ImGuiTableBgTarget_RowBg0, 0, -1);
                        //imGui.Text("Separator1");
                        //imGui.TableSetBgColor(ImGuiTableBgTarget.ImGuiTableBgTarget_RowBg0, 0, -1);
                        //imGui.Text("Separator2");
                        imGui.TableSetBgColor(ImGuiTableBgTarget.ImGuiTableBgTarget_RowBg0, 0xff404040, -1);
                        //imGui.Separator();
                        //imGui.Dummy(new Vector2(100, 100));
                        //imGui.PopStyleColor();
                        //imGui.PopStyleColor();
                    }

                    if (imGui.Checkbox("Smart Monster Settings", ref Smart_Monster_Settings))
                    {
                        Configuration.Smart_Monster_Settings = Smart_Monster_Settings;
                        ConfigChanged = true;

                        if (Smart_Monster_Settings)
                        {
                            UpdateSmartMonsterSettings?.Invoke();
                        }

                        LoadConfig();
                    }

                    if (imGui.CollapsingHeader("Individual Monster Settings", ImGuiTreeNodeFlags.ImGuiTreeNodeFlags_None))
                    {
                        if (imGui.BeginTable("MonsterOptions", 3, ImGuiTableFlags.ImGuiTableFlags_SizingFixedFit | ImGuiTableFlags.ImGuiTableFlags_Borders | ImGuiTableFlags.ImGuiTableFlags_NoHostExtendX))
                        //if (imGui.BeginTable("MonsterOptions", 4, ImGuiTableFlags.ImGuiTableFlags_SizingFixedFit | ImGuiTableFlags.ImGuiTableFlags_Borders | ImGuiTableFlags.ImGuiTableFlags_NoHostExtendX))
                        {
                            //imGui.BeginTable("MonsterOptions", 4, ImGuiTableFlags.ImGuiTableFlags_SizingStretchSame | ImGuiTableFlags.ImGuiTableFlags_Borders | ImGuiTableFlags.ImGuiTableFlags_Resizable);
                            //imGui.BeginTable("MonsterOptions", 4, ImGuiTableFlags.ImGuiTableFlags_SizingStretchSame | ImGuiTableFlags.ImGuiTableFlags_BordersInnerH | ImGuiTableFlags.ImGuiTableFlags_Resizable | ImGuiTableFlags.ImGuiTableFlags_RowBg);

                            imGui.PushStyleColorImVec4(ImGuiCol.ImGuiCol_TableRowBg, Color.FromArgb(255, 0, 0, 0).ToV4());
                            imGui.PushStyleColorImVec4(ImGuiCol.ImGuiCol_TableRowBgAlt, Color.FromArgb(255, 0, 0, 0).ToV4());

                            imGui.TableSetupColumn("Type", ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthStretch);
                            imGui.TableSetupColumn("# in Formation", ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthFixed);
                            imGui.TableSetupColumn("Keep Eggs", ImGuiTableColumnFlags.ImGuiTableColumnFlags_WidthFixed);
                            imGui.TableHeadersRow();

                            //imGui.TableNextRow();
                            //imGui.TableNextColumn();
                            //imGui.Text("Type");
                            //imGui.TableNextColumn();
                            //imGui.Text("# in units");
                            //imGui.TableNextColumn();
                            //imGui.Text("Keep Eggs");
                            //imGui.TableNextColumn();
                            //imGui.Text("AutoPoach");

                            var interactable = Configuration.Smart_Monster_Settings;

                            DrawMonsterCheckbox(MonsterID.Chocobo, ref Keep_Chocobos_Eggs, ref AutoPoach_Chocobos, interactable);
                            DrawMonsterCheckbox(MonsterID.Black_Chocobo, ref Keep_Black_Chocobos_Eggs, ref AutoPoach_Black_Chocobos, interactable);
                            DrawMonsterCheckbox(MonsterID.Red_Chocobo, ref Keep_Red_Chocobos_Eggs, ref AutoPoach_Red_Chocobos, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Goblin, ref Keep_Goblins_Eggs, ref AutoPoach_Goblins, interactable);
                            DrawMonsterCheckbox(MonsterID.Black_Goblin, ref Keep_Black_Goblins_Eggs, ref AutoPoach_Black_Goblins, interactable);
                            DrawMonsterCheckbox(MonsterID.Gobbledygook, ref Keep_Gobbledygooks_Eggs, ref AutoPoach_Gobbledygooks, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Bomb, ref Keep_Bombs_Eggs, ref AutoPoach_Bombs, interactable);
                            DrawMonsterCheckbox(MonsterID.Grenade, ref Keep_Grenades_Eggs, ref AutoPoach_Grenades, interactable);
                            DrawMonsterCheckbox(MonsterID.Exploder, ref Keep_Exploders_Eggs, ref AutoPoach_Exploders, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Red_Panther, ref Keep_Red_Panthers_Eggs, ref AutoPoach_Red_Panthers, interactable);
                            DrawMonsterCheckbox(MonsterID.Coeurl, ref Keep_Coeurls_Eggs, ref AutoPoach_Coeurls, interactable);
                            DrawMonsterCheckbox(MonsterID.Vampire_Cat, ref Keep_Vampire_Cats_Eggs, ref AutoPoach_Vampire_Cats, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Piscodaemon, ref Keep_Piscodaemons_Eggs, ref AutoPoach_Piscodaemons, interactable);
                            DrawMonsterCheckbox(MonsterID.Squidraken, ref Keep_Squidrakens_Eggs, ref AutoPoach_Squidrakens, interactable);
                            DrawMonsterCheckbox(MonsterID.Mindflayer, ref Keep_Mindflayers_Eggs, ref AutoPoach_Mindflayers, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Skeleton, ref Keep_Skeletons_Eggs, ref AutoPoach_Skeletons, interactable);
                            DrawMonsterCheckbox(MonsterID.Bonesnatch, ref Keep_Bonesnatchs_Eggs, ref AutoPoach_Bonesnatchs, interactable);
                            DrawMonsterCheckbox(MonsterID.Skeletal_Fiend, ref Keep_Skeletal_Fiends_Eggs, ref AutoPoach_Skeletal_Fiends, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Ghoul, ref Keep_Ghouls_Eggs, ref AutoPoach_Ghouls, interactable);
                            DrawMonsterCheckbox(MonsterID.Ghast, ref Keep_Ghasts_Eggs, ref AutoPoach_Ghasts, interactable);
                            DrawMonsterCheckbox(MonsterID.Revenant, ref Keep_Revenants_Eggs, ref AutoPoach_Revenants, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Floating_Eye, ref Keep_Floating_Eyes_Eggs, ref AutoPoach_Floating_Eyes, interactable);
                            DrawMonsterCheckbox(MonsterID.Ahriman, ref Keep_Ahrimans_Eggs, ref AutoPoach_Ahrimans, interactable);
                            DrawMonsterCheckbox(MonsterID.Plague_Horror, ref Keep_Plague_Horrors_Eggs, ref AutoPoach_Plague_Horrors, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Jura_Aevis, ref Keep_Jura_Aeviss_Eggs, ref AutoPoach_Jura_Aeviss, interactable);
                            DrawMonsterCheckbox(MonsterID.Steelhawk, ref Keep_Steelhawks_Eggs, ref AutoPoach_Steelhawks, interactable);
                            DrawMonsterCheckbox(MonsterID.Cockatrice, ref Keep_Cockatrices_Eggs, ref AutoPoach_Cockatrices, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Pig, ref Keep_Pigs_Eggs, ref AutoPoach_Pigs, interactable);
                            DrawMonsterCheckbox(MonsterID.Swine, ref Keep_Swines_Eggs, ref AutoPoach_Swines, interactable);
                            DrawMonsterCheckbox(MonsterID.Wild_Boar, ref Keep_Wild_Boars_Eggs, ref AutoPoach_Wild_Boars, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Dryad, ref Keep_Dryads_Eggs, ref AutoPoach_Dryads, interactable);
                            DrawMonsterCheckbox(MonsterID.Treant, ref Keep_Treants_Eggs, ref AutoPoach_Treants, interactable);
                            DrawMonsterCheckbox(MonsterID.Elder_Treant, ref Keep_Elder_Treants_Eggs, ref AutoPoach_Elder_Treants, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Wisenkin, ref Keep_Wisenkins_Eggs, ref AutoPoach_Wisenkins, interactable);
                            DrawMonsterCheckbox(MonsterID.Minotaur, ref Keep_Minotaurs_Eggs, ref AutoPoach_Minotaurs, interactable);
                            DrawMonsterCheckbox(MonsterID.Sekhret, ref Keep_Sekhrets_Eggs, ref AutoPoach_Sekhrets, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Malboro, ref Keep_Malboros_Eggs, ref AutoPoach_Malboros, interactable);
                            DrawMonsterCheckbox(MonsterID.Ochu, ref Keep_Ochus_Eggs, ref AutoPoach_Ochus, interactable);
                            DrawMonsterCheckbox(MonsterID.Greater_Malboro, ref Keep_Greater_Malboros_Eggs, ref AutoPoach_Greater_Malboros, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Behemoth, ref Keep_Behemoths_Eggs, ref AutoPoach_Behemoths, interactable);
                            DrawMonsterCheckbox(MonsterID.Behemoth_King, ref Keep_Behemoth_Kings_Eggs, ref AutoPoach_Behemoth_Kings, interactable);
                            DrawMonsterCheckbox(MonsterID.Dark_Behemoth, ref Keep_Dark_Behemoths_Eggs, ref AutoPoach_Dark_Behemoths, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Dragon, ref Keep_Dragons_Eggs, ref AutoPoach_Dragons, interactable);
                            DrawMonsterCheckbox(MonsterID.Blue_Dragon, ref Keep_Blue_Dragons_Eggs, ref AutoPoach_Blue_Dragons, interactable);
                            DrawMonsterCheckbox(MonsterID.Red_Dragon, ref Keep_Red_Dragons_Eggs, ref AutoPoach_Red_Dragons, interactable);
                            TableRowSeparator();
                            DrawMonsterCheckbox(MonsterID.Hydra, ref Keep_Hydras_Eggs, ref AutoPoach_Hydras, interactable);
                            DrawMonsterCheckbox(MonsterID.Greater_Hydra, ref Keep_Greater_Hydras_Eggs, ref AutoPoach_Greater_Hydras, interactable);
                            DrawMonsterCheckbox(MonsterID.Tiamat, ref Keep_Tiamats_Eggs, ref AutoPoach_Tiamats, interactable);
                            imGui.PopStyleColor();
                            imGui.PopStyleColor();
                            imGui.EndTable();
                        }
                    }

                    //for (int i = 0; i < 4; i++)
                    //{
                    //    imGui.Text($"Item {i}: ");
                    //    imGui.SameLine();
                    //    imGui.TextColored(Color.LightGray.ToV4(), "Common");
                    //    imGui.SameLine();
                    //    imGui.TextColored(Color.Gold.ToV4(), "Rare");
                    //}                

                    imGui.End();

                    if (ConfigChanged)
                    {
                        SaveConfig();
                        ConfigChanged = false;
                    }
                }
            }
            catch (Exception ex)
            {
                imGuiShell.LogWriteLine($"Egg Control", $"Exception while drawing ImGui SettingsMenu: {ex}");
            }
        }

        public void LoadConfig()
        {
            Egg_Culling_Enabled = Configuration.Egg_Culling_Enabled;
            Egg_AutoPoach_Enabled = Configuration.Egg_AutoPoach_Enabled;
            Dismiss_Poaching_Enabled = Configuration.Dismiss_Poaching_Enabled;
            AfterBattle_Poaching_Enabled = Configuration.AfterBattle_Poaching_Enabled;
            Require_Poach_For_Rewards = Configuration.Require_Poach_For_Rewards;
            Walking_Poach_Toast_Enabled = Configuration.Walking_Poach_Toast_Enabled;
            Walking_Poach_Toast_Duration = Configuration.Walking_Poach_Toast_Duration;
            Logging_Enabled = Configuration.Logging_Enabled;
            Smart_Monster_Settings = Configuration.Smart_Monster_Settings;

            Rare_Egg_AutoPoach_Rate = Configuration.Rare_Egg_AutoPoach_Rate;
            Uncommon_Egg_AutoPoach_Rate = Configuration.Uncommon_Egg_AutoPoach_Rate;
            Common_Egg_AutoPoach_Rate = Configuration.Common_Egg_AutoPoach_Rate;
            Premium_Poach_Rate = Configuration.Premium_Poach_Rate;

            Keep_Chocobos_Eggs = Configuration.Keep_Chocobos_Eggs;
            Keep_Black_Chocobos_Eggs = Configuration.Keep_Black_Chocobos_Eggs;
            Keep_Red_Chocobos_Eggs = Configuration.Keep_Red_Chocobos_Eggs;
            Keep_Goblins_Eggs = Configuration.Keep_Goblins_Eggs;
            Keep_Black_Goblins_Eggs = Configuration.Keep_Black_Goblins_Eggs;
            Keep_Gobbledygooks_Eggs = Configuration.Keep_Gobbledygooks_Eggs;
            Keep_Bombs_Eggs = Configuration.Keep_Bombs_Eggs;
            Keep_Grenades_Eggs = Configuration.Keep_Grenades_Eggs;
            Keep_Exploders_Eggs = Configuration.Keep_Exploders_Eggs;
            Keep_Red_Panthers_Eggs = Configuration.Keep_Red_Panthers_Eggs;
            Keep_Coeurls_Eggs = Configuration.Keep_Coeurls_Eggs;
            Keep_Vampire_Cats_Eggs = Configuration.Keep_Vampire_Cats_Eggs;
            Keep_Piscodaemons_Eggs = Configuration.Keep_Piscodaemons_Eggs;
            Keep_Squidrakens_Eggs = Configuration.Keep_Squidrakens_Eggs;
            Keep_Mindflayers_Eggs = Configuration.Keep_Mindflayers_Eggs;
            Keep_Skeletons_Eggs = Configuration.Keep_Skeletons_Eggs;
            Keep_Bonesnatchs_Eggs = Configuration.Keep_Bonesnatchs_Eggs;
            Keep_Skeletal_Fiends_Eggs = Configuration.Keep_Skeletal_Fiends_Eggs;
            Keep_Ghouls_Eggs = Configuration.Keep_Ghouls_Eggs;
            Keep_Ghasts_Eggs = Configuration.Keep_Ghasts_Eggs;
            Keep_Revenants_Eggs = Configuration.Keep_Revenants_Eggs;
            Keep_Floating_Eyes_Eggs = Configuration.Keep_Floating_Eyes_Eggs;
            Keep_Ahrimans_Eggs = Configuration.Keep_Ahrimans_Eggs;
            Keep_Plague_Horrors_Eggs = Configuration.Keep_Plague_Horrors_Eggs;
            Keep_Jura_Aeviss_Eggs = Configuration.Keep_Jura_Aeviss_Eggs;
            Keep_Steelhawks_Eggs = Configuration.Keep_Steelhawks_Eggs;
            Keep_Cockatrices_Eggs = Configuration.Keep_Cockatrices_Eggs;
            Keep_Pigs_Eggs = Configuration.Keep_Pigs_Eggs;
            Keep_Swines_Eggs = Configuration.Keep_Swines_Eggs;
            Keep_Wild_Boars_Eggs = Configuration.Keep_Wild_Boars_Eggs;
            Keep_Dryads_Eggs = Configuration.Keep_Dryads_Eggs;
            Keep_Treants_Eggs = Configuration.Keep_Treants_Eggs;
            Keep_Elder_Treants_Eggs = Configuration.Keep_Elder_Treants_Eggs;
            Keep_Wisenkins_Eggs = Configuration.Keep_Wisenkins_Eggs;
            Keep_Minotaurs_Eggs = Configuration.Keep_Minotaurs_Eggs;
            Keep_Sekhrets_Eggs = Configuration.Keep_Sekhrets_Eggs;
            Keep_Malboros_Eggs = Configuration.Keep_Malboros_Eggs;
            Keep_Ochus_Eggs = Configuration.Keep_Ochus_Eggs;
            Keep_Greater_Malboros_Eggs = Configuration.Keep_Greater_Malboros_Eggs;
            Keep_Behemoths_Eggs = Configuration.Keep_Behemoths_Eggs;
            Keep_Behemoth_Kings_Eggs = Configuration.Keep_Behemoth_Kings_Eggs;
            Keep_Dark_Behemoths_Eggs = Configuration.Keep_Dark_Behemoths_Eggs;
            Keep_Dragons_Eggs = Configuration.Keep_Dragons_Eggs;
            Keep_Blue_Dragons_Eggs = Configuration.Keep_Blue_Dragons_Eggs;
            Keep_Red_Dragons_Eggs = Configuration.Keep_Red_Dragons_Eggs;
            Keep_Hydras_Eggs = Configuration.Keep_Hydras_Eggs;
            Keep_Greater_Hydras_Eggs = Configuration.Keep_Greater_Hydras_Eggs;
            Keep_Tiamats_Eggs = Configuration.Keep_Tiamats_Eggs;

            //AutoPoach_Chocobos = _configuration.AutoPoach_Chocobos;
            //AutoPoach_Black_Chocobos = _configuration.AutoPoach_Black_Chocobos;
            //AutoPoach_Red_Chocobos = _configuration.AutoPoach_Red_Chocobos;
            //AutoPoach_Goblins = _configuration.AutoPoach_Goblins;
            //AutoPoach_Black_Goblins = _configuration.AutoPoach_Black_Goblins;
            //AutoPoach_Gobbledygooks = _configuration.AutoPoach_Gobbledygooks;
            //AutoPoach_Bombs = _configuration.AutoPoach_Bombs;
            //AutoPoach_Grenades = _configuration.AutoPoach_Grenades;
            //AutoPoach_Exploders = _configuration.AutoPoach_Exploders;
            //AutoPoach_Red_Panthers = _configuration.AutoPoach_Red_Panthers;
            //AutoPoach_Coeurls = _configuration.AutoPoach_Coeurls;
            //AutoPoach_Vampire_Cats = _configuration.AutoPoach_Vampire_Cats;
            //AutoPoach_Piscodaemons = _configuration.AutoPoach_Piscodaemons;
            //AutoPoach_Squidrakens = _configuration.AutoPoach_Squidrakens;
            //AutoPoach_Mindflayers = _configuration.AutoPoach_Mindflayers;
            //AutoPoach_Skeletons = _configuration.AutoPoach_Skeletons;
            //AutoPoach_Bonesnatchs = _configuration.AutoPoach_Bonesnatchs;
            //AutoPoach_Skeletal_Fiends = _configuration.AutoPoach_Skeletal_Fiends;
            //AutoPoach_Ghouls = _configuration.AutoPoach_Ghouls;
            //AutoPoach_Ghasts = _configuration.AutoPoach_Ghasts;
            //AutoPoach_Revenants = _configuration.AutoPoach_Revenants;
            //AutoPoach_Floating_Eyes = _configuration.AutoPoach_Floating_Eyes;
            //AutoPoach_Ahrimans = _configuration.AutoPoach_Ahrimans;
            //AutoPoach_Plague_Horrors = _configuration.AutoPoach_Plague_Horrors;
            //AutoPoach_Jura_Aeviss = _configuration.AutoPoach_Jura_Aeviss;
            //AutoPoach_Steelhawks = _configuration.AutoPoach_Steelhawks;
            //AutoPoach_Cockatrices = _configuration.AutoPoach_Cockatrices;
            //AutoPoach_Pigs = _configuration.AutoPoach_Pigs;
            //AutoPoach_Swines = _configuration.AutoPoach_Swines;
            //AutoPoach_Wild_Boars = _configuration.AutoPoach_Wild_Boars;
            //AutoPoach_Dryads = _configuration.AutoPoach_Dryads;
            //AutoPoach_Treants = _configuration.AutoPoach_Treants;
            //AutoPoach_Elder_Treants = _configuration.AutoPoach_Elder_Treants;
            //AutoPoach_Wisenkins = _configuration.AutoPoach_Wisenkins;
            //AutoPoach_Minotaurs = _configuration.AutoPoach_Minotaurs;
            //AutoPoach_Sekhrets = _configuration.AutoPoach_Sekhrets;
            //AutoPoach_Malboros = _configuration.AutoPoach_Malboros;
            //AutoPoach_Ochus = _configuration.AutoPoach_Ochus;
            //AutoPoach_Greater_Malboros = _configuration.AutoPoach_Greater_Malboros;
            //AutoPoach_Behemoths = _configuration.AutoPoach_Behemoths;
            //AutoPoach_Behemoth_Kings = _configuration.AutoPoach_Behemoth_Kings;
            //AutoPoach_Dark_Behemoths = _configuration.AutoPoach_Dark_Behemoths;
            //AutoPoach_Dragons = _configuration.AutoPoach_Dragons;
            //AutoPoach_Blue_Dragons = _configuration.AutoPoach_Blue_Dragons;
            //AutoPoach_Red_Dragons = _configuration.AutoPoach_Red_Dragons;
            //AutoPoach_Hydras = _configuration.AutoPoach_Hydras;
            //AutoPoach_Greater_Hydras = _configuration.AutoPoach_Greater_Hydras;
            //AutoPoach_Tiamats = _configuration.AutoPoach_Tiamats;
        }

        public void SaveConfig()
        {
            Configuration.Egg_Culling_Enabled = Egg_Culling_Enabled;
            Configuration.Egg_AutoPoach_Enabled = Egg_AutoPoach_Enabled;
            Configuration.Dismiss_Poaching_Enabled = Dismiss_Poaching_Enabled;
            Configuration.AfterBattle_Poaching_Enabled = AfterBattle_Poaching_Enabled;
            Configuration.Require_Poach_For_Rewards = Require_Poach_For_Rewards;
            Configuration.Walking_Poach_Toast_Enabled = Walking_Poach_Toast_Enabled;
            Configuration.Walking_Poach_Toast_Duration = Walking_Poach_Toast_Duration;
            Configuration.Logging_Enabled = Logging_Enabled;
            Configuration.Smart_Monster_Settings = Smart_Monster_Settings;

            Configuration.Rare_Egg_AutoPoach_Rate = Rare_Egg_AutoPoach_Rate;
            Configuration.Uncommon_Egg_AutoPoach_Rate = Uncommon_Egg_AutoPoach_Rate;
            Configuration.Common_Egg_AutoPoach_Rate = Common_Egg_AutoPoach_Rate;
            Configuration.Premium_Poach_Rate = Premium_Poach_Rate;

            Configuration.Keep_Chocobos_Eggs = Keep_Chocobos_Eggs;
            Configuration.Keep_Black_Chocobos_Eggs = Keep_Black_Chocobos_Eggs;
            Configuration.Keep_Red_Chocobos_Eggs = Keep_Red_Chocobos_Eggs;
            Configuration.Keep_Goblins_Eggs = Keep_Goblins_Eggs;
            Configuration.Keep_Black_Goblins_Eggs = Keep_Black_Goblins_Eggs;
            Configuration.Keep_Gobbledygooks_Eggs = Keep_Gobbledygooks_Eggs;
            Configuration.Keep_Bombs_Eggs = Keep_Bombs_Eggs;
            Configuration.Keep_Grenades_Eggs = Keep_Grenades_Eggs;
            Configuration.Keep_Exploders_Eggs = Keep_Exploders_Eggs;
            Configuration.Keep_Red_Panthers_Eggs = Keep_Red_Panthers_Eggs;
            Configuration.Keep_Coeurls_Eggs = Keep_Coeurls_Eggs;
            Configuration.Keep_Vampire_Cats_Eggs = Keep_Vampire_Cats_Eggs;
            Configuration.Keep_Piscodaemons_Eggs = Keep_Piscodaemons_Eggs;
            Configuration.Keep_Squidrakens_Eggs = Keep_Squidrakens_Eggs;
            Configuration.Keep_Mindflayers_Eggs = Keep_Mindflayers_Eggs;
            Configuration.Keep_Skeletons_Eggs = Keep_Skeletons_Eggs;
            Configuration.Keep_Bonesnatchs_Eggs = Keep_Bonesnatchs_Eggs;
            Configuration.Keep_Skeletal_Fiends_Eggs = Keep_Skeletal_Fiends_Eggs;
            Configuration.Keep_Ghouls_Eggs = Keep_Ghouls_Eggs;
            Configuration.Keep_Ghasts_Eggs = Keep_Ghasts_Eggs;
            Configuration.Keep_Revenants_Eggs = Keep_Revenants_Eggs;
            Configuration.Keep_Floating_Eyes_Eggs = Keep_Floating_Eyes_Eggs;
            Configuration.Keep_Ahrimans_Eggs = Keep_Ahrimans_Eggs;
            Configuration.Keep_Plague_Horrors_Eggs = Keep_Plague_Horrors_Eggs;
            Configuration.Keep_Jura_Aeviss_Eggs = Keep_Jura_Aeviss_Eggs;
            Configuration.Keep_Steelhawks_Eggs = Keep_Steelhawks_Eggs;
            Configuration.Keep_Cockatrices_Eggs = Keep_Cockatrices_Eggs;
            Configuration.Keep_Pigs_Eggs = Keep_Pigs_Eggs;
            Configuration.Keep_Swines_Eggs = Keep_Swines_Eggs;
            Configuration.Keep_Wild_Boars_Eggs = Keep_Wild_Boars_Eggs;
            Configuration.Keep_Dryads_Eggs = Keep_Dryads_Eggs;
            Configuration.Keep_Treants_Eggs = Keep_Treants_Eggs;
            Configuration.Keep_Elder_Treants_Eggs = Keep_Elder_Treants_Eggs;
            Configuration.Keep_Wisenkins_Eggs = Keep_Wisenkins_Eggs;
            Configuration.Keep_Minotaurs_Eggs = Keep_Minotaurs_Eggs;
            Configuration.Keep_Sekhrets_Eggs = Keep_Sekhrets_Eggs;
            Configuration.Keep_Malboros_Eggs = Keep_Malboros_Eggs;
            Configuration.Keep_Ochus_Eggs = Keep_Ochus_Eggs;
            Configuration.Keep_Greater_Malboros_Eggs = Keep_Greater_Malboros_Eggs;
            Configuration.Keep_Behemoths_Eggs = Keep_Behemoths_Eggs;
            Configuration.Keep_Behemoth_Kings_Eggs = Keep_Behemoth_Kings_Eggs;
            Configuration.Keep_Dark_Behemoths_Eggs = Keep_Dark_Behemoths_Eggs;
            Configuration.Keep_Dragons_Eggs = Keep_Dragons_Eggs;
            Configuration.Keep_Blue_Dragons_Eggs = Keep_Blue_Dragons_Eggs;
            Configuration.Keep_Red_Dragons_Eggs = Keep_Red_Dragons_Eggs;
            Configuration.Keep_Hydras_Eggs = Keep_Hydras_Eggs;
            Configuration.Keep_Greater_Hydras_Eggs = Keep_Greater_Hydras_Eggs;
            Configuration.Keep_Tiamats_Eggs = Keep_Tiamats_Eggs;

            //_configuration.AutoPoach_Chocobos = AutoPoach_Chocobos;
            //_configuration.AutoPoach_Black_Chocobos = AutoPoach_Black_Chocobos;
            //_configuration.AutoPoach_Red_Chocobos = AutoPoach_Red_Chocobos;
            //_configuration.AutoPoach_Goblins = AutoPoach_Goblins;
            //_configuration.AutoPoach_Black_Goblins = AutoPoach_Black_Goblins;
            //_configuration.AutoPoach_Gobbledygooks = AutoPoach_Gobbledygooks;
            //_configuration.AutoPoach_Bombs = AutoPoach_Bombs;
            //_configuration.AutoPoach_Grenades = AutoPoach_Grenades;
            //_configuration.AutoPoach_Exploders = AutoPoach_Exploders;
            //_configuration.AutoPoach_Red_Panthers = AutoPoach_Red_Panthers;
            //_configuration.AutoPoach_Coeurls = AutoPoach_Coeurls;
            //_configuration.AutoPoach_Vampire_Cats = AutoPoach_Vampire_Cats;
            //_configuration.AutoPoach_Piscodaemons = AutoPoach_Piscodaemons;
            //_configuration.AutoPoach_Squidrakens = AutoPoach_Squidrakens;
            //_configuration.AutoPoach_Mindflayers = AutoPoach_Mindflayers;
            //_configuration.AutoPoach_Skeletons = AutoPoach_Skeletons;
            //_configuration.AutoPoach_Bonesnatchs = AutoPoach_Bonesnatchs;
            //_configuration.AutoPoach_Skeletal_Fiends = AutoPoach_Skeletal_Fiends;
            //_configuration.AutoPoach_Ghouls = AutoPoach_Ghouls;
            //_configuration.AutoPoach_Ghasts = AutoPoach_Ghasts;
            //_configuration.AutoPoach_Revenants = AutoPoach_Revenants;
            //_configuration.AutoPoach_Floating_Eyes = AutoPoach_Floating_Eyes;
            //_configuration.AutoPoach_Ahrimans = AutoPoach_Ahrimans;
            //_configuration.AutoPoach_Plague_Horrors = AutoPoach_Plague_Horrors;
            //_configuration.AutoPoach_Jura_Aeviss = AutoPoach_Jura_Aeviss;
            //_configuration.AutoPoach_Steelhawks = AutoPoach_Steelhawks;
            //_configuration.AutoPoach_Cockatrices = AutoPoach_Cockatrices;
            //_configuration.AutoPoach_Pigs = AutoPoach_Pigs;
            //_configuration.AutoPoach_Swines = AutoPoach_Swines;
            //_configuration.AutoPoach_Wild_Boars = AutoPoach_Wild_Boars;
            //_configuration.AutoPoach_Dryads = AutoPoach_Dryads;
            //_configuration.AutoPoach_Treants = AutoPoach_Treants;
            //_configuration.AutoPoach_Elder_Treants = AutoPoach_Elder_Treants;
            //_configuration.AutoPoach_Wisenkins = AutoPoach_Wisenkins;
            //_configuration.AutoPoach_Minotaurs = AutoPoach_Minotaurs;
            //_configuration.AutoPoach_Sekhrets = AutoPoach_Sekhrets;
            //_configuration.AutoPoach_Malboros = AutoPoach_Malboros;
            //_configuration.AutoPoach_Ochus = AutoPoach_Ochus;
            //_configuration.AutoPoach_Greater_Malboros = AutoPoach_Greater_Malboros;
            //_configuration.AutoPoach_Behemoths = AutoPoach_Behemoths;
            //_configuration.AutoPoach_Behemoth_Kings = AutoPoach_Behemoth_Kings;
            //_configuration.AutoPoach_Dark_Behemoths = AutoPoach_Dark_Behemoths;
            //_configuration.AutoPoach_Dragons = AutoPoach_Dragons;
            //_configuration.AutoPoach_Blue_Dragons = AutoPoach_Blue_Dragons;
            //_configuration.AutoPoach_Red_Dragons = AutoPoach_Red_Dragons;
            //_configuration.AutoPoach_Hydras = AutoPoach_Hydras;
            //_configuration.AutoPoach_Greater_Hydras = AutoPoach_Greater_Hydras;
            //_configuration.AutoPoach_Tiamats = AutoPoach_Tiamats;
            Configuration.Save();
        }
    }
}
