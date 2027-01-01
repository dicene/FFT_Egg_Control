using FFT_Egg_Control.Template.Configuration;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FFT_Egg_Control.Configuration
{
    public class Config : Configurable<Config>
    {
        [DisplayName("Debug Logging Enabled")]
        [Description("Whether to log debug messages.")]
        [DefaultValue(true)]
        [Display(Order = 0)]
        public bool Logging_Enabled { get; set; } = true;

        [DisplayName("Egg Culling Enabled")]
        [Description("Toggle whether to prevent unwanted types of eggs from being spawned.")]
        [DefaultValue(true)]
        [Display(Order = 1)]
        public bool Egg_Culling_Enabled { get; set; } = true;

        [DisplayName("Egg AutoPoach Enabled")]
        [Description("Toggle whether culled eggs get autopoached or just destroyed.")]
        [DefaultValue(true)]
        [Display(Order = 2)]
        public bool Egg_AutoPoach_Enabled { get; set; } = true;

        [DisplayName("Dismiss Poaching")]
        [Description("Toggle whether dismissing and releasing monsters and eggs automatically poaches the dismissed monster/egg.")]
        [DefaultValue(true)]
        [Display(Order = 3)]
        public bool Dismiss_Poaching_Enabled { get; set; } = true;

        [DisplayName("")]
        [Description("Toggle whether to occasionally generate and poach carcasses from the types of monsters your units could generate eggs for. Note: This does NOT kill your units, it simulates your creature laying and egg and that egg being poached immediately.")]
        [DefaultValue(false)]
        [Display(Order = 4)]
        public bool AfterBattle_Poaching_Enabled { get; set; } = true;

        [DisplayName("Require Poach Ability For Rewards")]
        [Description("When enabled, auto-poached rewards (carcasses and gil) are only generated if at least one unit in your full roster has learned the Poach support ability. New eggs are still terminated/culled as usual; only the item and gil rewards are suppressed.")]
        [DefaultValue(true)]
        [Display(Order = 5)]
        public bool Require_Poach_For_Rewards { get; set; } = true;

        [DisplayName("Smart Monster Settings")]
        [Description("When enabled, automatically update Monster Settings based on your roster, allowing eggs for higher tier monsters than you have, poaching all other eggs.")]
        [DefaultValue(true)]
        [Display(Order = 6)]
        public bool Smart_Monster_Settings { get; set; } = true;

        [DisplayName("Walking AutoPoach Toast")]
        [Description("Show a transient on-screen list of auto-poach results (carcasses/gil) that occur while moving around the world map. Messages are removed automatically after the configured duration.")]
        [DefaultValue(true)]
        [Display(Order = 7)]
        public bool Walking_Poach_Toast_Enabled { get; set; } = true;

        [DisplayName("Rare Egg AutoPoach Rate")]
        [Description("Likelihood of generating and auto-poaching the rare egg from a creature after battle. Formula for this calculation is <rare>/256. Defaults to 6 (2.3% chance).")]
        [DefaultValue(true)]
        [Display(Order = 8)]
        public int Rare_Egg_AutoPoach_Rate { get; set; } = 6;

        [DisplayName("Uncommon Egg AutoPoach Rate")]
        [Description("Likelihood of generating and auto-poaching the uncommon egg from a creature after battle. Formula for this calculation is <uncommon - rare>/256. Defaults to 16 (3.9% chance assuming default rare rate of 6).")]
        [DefaultValue(true)]
        [Display(Order = 9)]
        public int Uncommon_Egg_AutoPoach_Rate { get; set; } = 16;

        [DisplayName("Common Egg AutoPoach Rate")]
        [Description("Likelihood of generating and auto-poaching the common egg from a creature after battle. Formula for this calculation is <common - uncommon>/256. Defaults to 32 (6.25% chance assuming default uncommon rate of 16)")]
        [DefaultValue(true)]
        [Display(Order = 10)]
        public int Common_Egg_AutoPoach_Rate { get; set; } = 32;

        [DisplayName("Premium Poach Rate")]
        [Description("Likelihood of generating a premium carcass from an autopoach. Formula is <x>/256. Defaults to 31 (12.1% chance)")]
        [DefaultValue(true)]
        [Display(Order = 11)]
        public int Premium_Poach_Rate { get; set; } = 31;

        [DisplayName("Walking AutoPoach Toast Duration (seconds)")]
        [Description("How long each walking auto-poach message remains on screen before being removed.")]
        [DefaultValue(8)]
        [Display(Order = 12)]
        public int Walking_Poach_Toast_Duration { get; set; } = 8;

        [DisplayName("Keep Chocobo Eggs")]
        [Description("Whether to keep new Chocobo eggs.")]
        [DefaultValue(true)]
        [Display(Order = 13)]
        public bool Keep_Chocobos_Eggs { get; set; } = true;

        [DisplayName("Keep Black Chocobo Eggs")]
        [Description("Whether to keep new Black Chocobo eggs.")]
        [DefaultValue(true)]
        [Display(Order = 14)]
        public bool Keep_Black_Chocobos_Eggs { get; set; } = true;

        [DisplayName("Keep Red Chocobo Eggs")]
        [Description("Whether to keep new Red Chocobo eggs.")]
        [DefaultValue(true)]
        [Display(Order = 15)]
        public bool Keep_Red_Chocobos_Eggs { get; set; } = true;

        [DisplayName("Keep Goblin Eggs")]
        [Description("Whether to keep new Goblin eggs.")]
        [DefaultValue(true)]
        [Display(Order = 16)]
        public bool Keep_Goblins_Eggs { get; set; } = true;

        [DisplayName("Keep Black Goblin Eggs")]
        [Description("Whether to keep new Black Goblin eggs.")]
        [DefaultValue(true)]
        [Display(Order = 17)]
        public bool Keep_Black_Goblins_Eggs { get; set; } = true;

        [DisplayName("Keep Gobbledygook Eggs")]
        [Description("Whether to keep new Gobbledygook eggs.")]
        [DefaultValue(true)]
        [Display(Order = 18)]
        public bool Keep_Gobbledygooks_Eggs { get; set; } = true;

        [DisplayName("Keep Bomb Eggs")]
        [Description("Whether to keep new Bomb eggs.")]
        [DefaultValue(true)]
        [Display(Order = 19)]
        public bool Keep_Bombs_Eggs { get; set; } = true;

        [DisplayName("Keep Grenade Eggs")]
        [Description("Whether to keep new Grenade eggs.")]
        [DefaultValue(true)]
        [Display(Order = 20)]
        public bool Keep_Grenades_Eggs { get; set; } = true;

        [DisplayName("Keep Exploder Eggs")]
        [Description("Whether to keep new Exploder eggs.")]
        [DefaultValue(true)]
        [Display(Order = 21)]
        public bool Keep_Exploders_Eggs { get; set; } = true;

        [DisplayName("Keep Red Panther Eggs")]
        [Description("Whether to keep new Red Panther eggs.")]
        [DefaultValue(true)]
        [Display(Order = 22)]
        public bool Keep_Red_Panthers_Eggs { get; set; } = true;

        [DisplayName("Keep Coeurl Eggs")]
        [Description("Whether to keep new Coeurl eggs.")]
        [DefaultValue(true)]
        [Display(Order = 23)]
        public bool Keep_Coeurls_Eggs { get; set; } = true;

        [DisplayName("Keep Vampire Cat Eggs")]
        [Description("Whether to keep new Vampire Cat eggs.")]
        [DefaultValue(true)]
        [Display(Order = 24)]
        public bool Keep_Vampire_Cats_Eggs { get; set; } = true;

        [DisplayName("Keep Piscodaemon Eggs")]
        [Description("Whether to keep new Piscodaemon eggs.")]
        [DefaultValue(true)]
        [Display(Order = 25)]
        public bool Keep_Piscodaemons_Eggs { get; set; } = true;

        [DisplayName("Keep Squidraken Eggs")]
        [Description("Whether to keep new Squidraken eggs.")]
        [DefaultValue(true)]
        [Display(Order = 26)]
        public bool Keep_Squidrakens_Eggs { get; set; } = true;

        [DisplayName("Keep Mindflayer Eggs")]
        [Description("Whether to keep new Mindflayer eggs.")]
        [DefaultValue(true)]
        [Display(Order = 27)]
        public bool Keep_Mindflayers_Eggs { get; set; } = true;

        [DisplayName("Keep Skeleton Eggs")]
        [Description("Whether to keep new Skeleton eggs.")]
        [DefaultValue(true)]
        [Display(Order = 28)]
        public bool Keep_Skeletons_Eggs { get; set; } = true;

        [DisplayName("Keep Bonesnatch Eggs")]
        [Description("Whether to keep new Bonesnatch eggs.")]
        [DefaultValue(true)]
        [Display(Order = 29)]
        public bool Keep_Bonesnatchs_Eggs { get; set; } = true;

        [DisplayName("Keep Skeletal Fiend Eggs")]
        [Description("Whether to keep new Skeletal Fiend eggs.")]
        [DefaultValue(true)]
        [Display(Order = 30)]
        public bool Keep_Skeletal_Fiends_Eggs { get; set; } = true;

        [DisplayName("Keep Ghoul Eggs")]
        [Description("Whether to keep new Ghoul eggs.")]
        [DefaultValue(true)]
        [Display(Order = 31)]
        public bool Keep_Ghouls_Eggs { get; set; } = true;

        [DisplayName("Keep Ghast Eggs")]
        [Description("Whether to keep new Ghast eggs.")]
        [DefaultValue(true)]
        [Display(Order = 32)]
        public bool Keep_Ghasts_Eggs { get; set; } = true;

        [DisplayName("Keep Revenant Eggs")]
        [Description("Whether to keep new Revenant eggs.")]
        [DefaultValue(true)]
        [Display(Order = 33)]
        public bool Keep_Revenants_Eggs { get; set; } = true;

        [DisplayName("Keep Floating Eye Eggs")]
        [Description("Whether to keep new Floating Eye eggs.")]
        [DefaultValue(true)]
        [Display(Order = 34)]
        public bool Keep_Floating_Eyes_Eggs { get; set; } = true;

        [DisplayName("Keep Ahriman Eggs")]
        [Description("Whether to keep new Ahriman eggs.")]
        [DefaultValue(true)]
        [Display(Order = 35)]
        public bool Keep_Ahrimans_Eggs { get; set; } = true;

        [DisplayName("Keep Plague Horror Eggs")]
        [Description("Whether to keep new Plague Horror eggs.")]
        [DefaultValue(true)]
        [Display(Order = 36)]
        public bool Keep_Plague_Horrors_Eggs { get; set; } = true;

        [DisplayName("Keep Jura Aevis Eggs")]
        [Description("Whether to keep new Jura Aevis eggs.")]
        [DefaultValue(true)]
        [Display(Order = 37)]
        public bool Keep_Jura_Aeviss_Eggs { get; set; } = true;

        [DisplayName("Keep Steelhawk Eggs")]
        [Description("Whether to keep new Steelhawk eggs.")]
        [DefaultValue(true)]
        [Display(Order = 38)]
        public bool Keep_Steelhawks_Eggs { get; set; } = true;

        [DisplayName("Keep Cockatrice Eggs")]
        [Description("Whether to keep new Cockatrice eggs.")]
        [DefaultValue(true)]
        [Display(Order = 39)]
        public bool Keep_Cockatrices_Eggs { get; set; } = true;

        [DisplayName("Keep Pig Eggs")]
        [Description("Whether to keep new Pig eggs.")]
        [DefaultValue(true)]
        [Display(Order = 40)]
        public bool Keep_Pigs_Eggs { get; set; } = true;

        [DisplayName("Keep Swine Eggs")]
        [Description("Whether to keep new Swine eggs.")]
        [DefaultValue(true)]
        [Display(Order = 41)]
        public bool Keep_Swines_Eggs { get; set; } = true;

        [DisplayName("Keep Wild Boar Eggs")]
        [Description("Whether to keep new Wild Boar eggs.")]
        [DefaultValue(true)]
        [Display(Order = 42)]
        public bool Keep_Wild_Boars_Eggs { get; set; } = true;

        [DisplayName("Keep Dryad Eggs")]
        [Description("Whether to keep new Dryad eggs.")]
        [DefaultValue(true)]
        [Display(Order = 43)]
        public bool Keep_Dryads_Eggs { get; set; } = true;

        [DisplayName("Keep Treant Eggs")]
        [Description("Whether to keep new Treant eggs.")]
        [DefaultValue(true)]
        [Display(Order = 44)]
        public bool Keep_Treants_Eggs { get; set; } = true;

        [DisplayName("Keep Elder Treant Eggs")]
        [Description("Whether to keep new Elder Treant eggs.")]
        [DefaultValue(true)]
        [Display(Order = 45)]
        public bool Keep_Elder_Treants_Eggs { get; set; } = true;

        [DisplayName("Keep Wisenkin Eggs")]
        [Description("Whether to keep new Wisenkin eggs.")]
        [DefaultValue(true)]
        [Display(Order = 46)]
        public bool Keep_Wisenkins_Eggs { get; set; } = true;

        [DisplayName("Keep Minotaur Eggs")]
        [Description("Whether to keep new Minotaur eggs.")]
        [DefaultValue(true)]
        [Display(Order = 47)]
        public bool Keep_Minotaurs_Eggs { get; set; } = true;

        [DisplayName("Keep Sekhret Eggs")]
        [Description("Whether to keep new Sekhret eggs.")]
        [DefaultValue(true)]
        [Display(Order = 48)]
        public bool Keep_Sekhrets_Eggs { get; set; } = true;

        [DisplayName("Keep Malboro Eggs")]
        [Description("Whether to keep new Malboro eggs.")]
        [DefaultValue(true)]
        [Display(Order = 49)]
        public bool Keep_Malboros_Eggs { get; set; } = true;

        [DisplayName("Keep Ochu Eggs")]
        [Description("Whether to keep new Ochu eggs.")]
        [DefaultValue(true)]
        [Display(Order = 50)]
        public bool Keep_Ochus_Eggs { get; set; } = true;

        [DisplayName("Keep Greater Malboro Eggs")]
        [Description("Whether to keep new Greater Malboro eggs.")]
        [DefaultValue(true)]
        [Display(Order = 51)]
        public bool Keep_Greater_Malboros_Eggs { get; set; } = true;

        [DisplayName("Keep Behemoth Eggs")]
        [Description("Whether to keep new Behemoth eggs.")]
        [DefaultValue(true)]
        [Display(Order = 52)]
        public bool Keep_Behemoths_Eggs { get; set; } = true;

        [DisplayName("Keep Behemoth King Eggs")]
        [Description("Whether to keep new Behemoth King eggs.")]
        [DefaultValue(true)]
        [Display(Order = 53)]
        public bool Keep_Behemoth_Kings_Eggs { get; set; } = true;

        [DisplayName("Keep Dark Behemoth Eggs")]
        [Description("Whether to keep new Dark Behemoth eggs.")]
        [DefaultValue(true)]
        [Display(Order = 54)]
        public bool Keep_Dark_Behemoths_Eggs { get; set; } = true;

        [DisplayName("Keep Dragon Eggs")]
        [Description("Whether to keep new Dragon eggs.")]
        [DefaultValue(true)]
        [Display(Order = 55)]
        public bool Keep_Dragons_Eggs { get; set; } = true;

        [DisplayName("Keep Blue Dragon Eggs")]
        [Description("Whether to keep new Blue Dragon eggs.")]
        [DefaultValue(true)]
        [Display(Order = 56)]
        public bool Keep_Blue_Dragons_Eggs { get; set; } = true;

        [DisplayName("Keep Red Dragon Eggs")]
        [Description("Whether to keep new Red Dragon eggs.")]
        [DefaultValue(true)]
        [Display(Order = 57)]
        public bool Keep_Red_Dragons_Eggs { get; set; } = true;

        [DisplayName("Keep Hydra Eggs")]
        [Description("Whether to keep new Hydra eggs.")]
        [DefaultValue(true)]
        [Display(Order = 58)]
        public bool Keep_Hydras_Eggs { get; set; } = true;

        [DisplayName("Keep Greater Hydra Eggs")]
        [Description("Whether to keep new Greater Hydra eggs.")]
        [DefaultValue(true)]
        [Display(Order = 59)]
        public bool Keep_Greater_Hydras_Eggs { get; set; } = true;

        [DisplayName("Keep Tiamat Eggs")]
        [Description("Whether to keep new Tiamat eggs.")]
        [DefaultValue(true)]
        [Display(Order = 60)]
        public bool Keep_Tiamats_Eggs { get; set; } = true;

        //[DisplayName("AutoPoach Chocobo")]
        //[Description("Whether to autopoach Chocobos.")]
        //[DefaultValue(true)]
        //[Display(Order = 62)]
        //public bool AutoPoach_Chocobos { get; set; } = true;

        //[DisplayName("AutoPoach Black Chocobo")]
        //[Description("Whether to autopoach Black Chocobos.")]
        //[DefaultValue(true)]
        //[Display(Order = 63)]
        //public bool AutoPoach_Black_Chocobos { get; set; } = true;

        //[DisplayName("AutoPoach Red Chocobo")]
        //[Description("Whether to autopoach Red Chocobos.")]
        //[DefaultValue(true)]
        //[Display(Order = 64)]
        //public bool AutoPoach_Red_Chocobos { get; set; } = true;

        //[DisplayName("AutoPoach Goblin")]
        //[Description("Whether to autopoach Goblins.")]
        //[DefaultValue(true)]
        //[Display(Order = 65)]
        //public bool AutoPoach_Goblins { get; set; } = true;

        //[DisplayName("AutoPoach Black Goblin")]
        //[Description("Whether to autopoach Black Goblins.")]
        //[DefaultValue(true)]
        //[Display(Order = 66)]
        //public bool AutoPoach_Black_Goblins { get; set; } = true;

        //[DisplayName("AutoPoach Gobbledygook")]
        //[Description("Whether to autopoach Gobbledygooks.")]
        //[DefaultValue(true)]
        //[Display(Order = 67)]
        //public bool AutoPoach_Gobbledygooks { get; set; } = true;

        //[DisplayName("AutoPoach Bomb")]
        //[Description("Whether to autopoach Bombs.")]
        //[DefaultValue(true)]
        //[Display(Order = 68)]
        //public bool AutoPoach_Bombs { get; set; } = true;

        //[DisplayName("AutoPoach Grenade")]
        //[Description("Whether to autopoach Grenades.")]
        //[DefaultValue(true)]
        //[Display(Order = 69)]
        //public bool AutoPoach_Grenades { get; set; } = true;

        //[DisplayName("AutoPoach Exploder")]
        //[Description("Whether to autopoach Exploders.")]
        //[DefaultValue(true)]
        //[Display(Order = 70)]
        //public bool AutoPoach_Exploders { get; set; } = true;

        //[DisplayName("AutoPoach Red Panther")]
        //[Description("Whether to autopoach Red Panthers.")]
        //[DefaultValue(true)]
        //[Display(Order = 71)]
        //public bool AutoPoach_Red_Panthers { get; set; } = true;

        //[DisplayName("AutoPoach Coeurl")]
        //[Description("Whether to autopoach Coeurls.")]
        //[DefaultValue(true)]
        //[Display(Order = 72)]
        //public bool AutoPoach_Coeurls { get; set; } = true;

        //[DisplayName("AutoPoach Vampire Cat")]
        //[Description("Whether to autopoach Vampire Cats.")]
        //[DefaultValue(true)]
        //[Display(Order = 73)]
        //public bool AutoPoach_Vampire_Cats { get; set; } = true;

        //[DisplayName("AutoPoach Piscodaemon")]
        //[Description("Whether to autopoach Piscodaemons.")]
        //[DefaultValue(true)]
        //[Display(Order = 74)]
        //public bool AutoPoach_Piscodaemons { get; set; } = true;

        //[DisplayName("AutoPoach Squidraken")]
        //[Description("Whether to autopoach Squidrakens.")]
        //[DefaultValue(true)]
        //[Display(Order = 75)]
        //public bool AutoPoach_Squidrakens { get; set; } = true;

        //[DisplayName("AutoPoach Mindflayer")]
        //[Description("Whether to autopoach Mindflayers.")]
        //[DefaultValue(true)]
        //[Display(Order = 76)]
        //public bool AutoPoach_Mindflayers { get; set; } = true;

        //[DisplayName("AutoPoach Skeleton")]
        //[Description("Whether to autopoach Skeletons.")]
        //[DefaultValue(true)]
        //[Display(Order = 77)]
        //public bool AutoPoach_Skeletons { get; set; } = true;

        //[DisplayName("AutoPoach Bonesnatch")]
        //[Description("Whether to autopoach Bonesnatchs.")]
        //[DefaultValue(true)]
        //[Display(Order = 78)]
        //public bool AutoPoach_Bonesnatchs { get; set; } = true;

        //[DisplayName("AutoPoach Skeletal Fiend")]
        //[Description("Whether to autopoach Skeletal Fiends.")]
        //[DefaultValue(true)]
        //[Display(Order = 79)]
        //public bool AutoPoach_Skeletal_Fiends { get; set; } = true;

        //[DisplayName("AutoPoach Ghoul")]
        //[Description("Whether to autopoach Ghouls.")]
        //[DefaultValue(true)]
        //[Display(Order = 80)]
        //public bool AutoPoach_Ghouls { get; set; } = true;

        //[DisplayName("AutoPoach Ghast")]
        //[Description("Whether to autopoach Ghasts.")]
        //[DefaultValue(true)]
        //[Display(Order = 81)]
        //public bool AutoPoach_Ghasts { get; set; } = true;

        //[DisplayName("AutoPoach Revenant")]
        //[Description("Whether to autopoach Revenants.")]
        //[DefaultValue(true)]
        //[Display(Order = 82)]
        //public bool AutoPoach_Revenants { get; set; } = true;

        //[DisplayName("AutoPoach Floating Eye")]
        //[Description("Whether to autopoach Floating Eyes.")]
        //[DefaultValue(true)]
        //[Display(Order = 83)]
        //public bool AutoPoach_Floating_Eyes { get; set; } = true;

        //[DisplayName("AutoPoach Ahriman")]
        //[Description("Whether to autopoach Ahrimans.")]
        //[DefaultValue(true)]
        //[Display(Order = 84)]
        //public bool AutoPoach_Ahrimans { get; set; } = true;

        //[DisplayName("AutoPoach Plague Horror")]
        //[Description("Whether to autopoach Plague Horrors.")]
        //[DefaultValue(true)]
        //[Display(Order = 85)]
        //public bool AutoPoach_Plague_Horrors { get; set; } = true;

        //[DisplayName("AutoPoach Jura Aevis")]
        //[Description("Whether to autopoach Jura Aeviss.")]
        //[DefaultValue(true)]
        //[Display(Order = 86)]
        //public bool AutoPoach_Jura_Aeviss { get; set; } = true;

        //[DisplayName("AutoPoach Steelhawk")]
        //[Description("Whether to autopoach Steelhawks.")]
        //[DefaultValue(true)]
        //[Display(Order = 87)]
        //public bool AutoPoach_Steelhawks { get; set; } = true;

        //[DisplayName("AutoPoach Cockatrice")]
        //[Description("Whether to autopoach Cockatrices.")]
        //[DefaultValue(true)]
        //[Display(Order = 88)]
        //public bool AutoPoach_Cockatrices { get; set; } = true;

        //[DisplayName("AutoPoach Pig")]
        //[Description("Whether to autopoach Pigs.")]
        //[DefaultValue(true)]
        //[Display(Order = 89)]
        //public bool AutoPoach_Pigs { get; set; } = true;

        //[DisplayName("AutoPoach Swine")]
        //[Description("Whether to autopoach Swines.")]
        //[DefaultValue(true)]
        //[Display(Order = 90)]
        //public bool AutoPoach_Swines { get; set; } = true;

        //[DisplayName("AutoPoach Wild Boar")]
        //[Description("Whether to autopoach Wild Boars.")]
        //[DefaultValue(true)]
        //[Display(Order = 91)]
        //public bool AutoPoach_Wild_Boars { get; set; } = true;

        //[DisplayName("AutoPoach Dryad")]
        //[Description("Whether to autopoach Dryads.")]
        //[DefaultValue(true)]
        //[Display(Order = 92)]
        //public bool AutoPoach_Dryads { get; set; } = true;

        //[DisplayName("AutoPoach Treant")]
        //[Description("Whether to autopoach Treants.")]
        //[DefaultValue(true)]
        //[Display(Order = 93)]
        //public bool AutoPoach_Treants { get; set; } = true;

        //[DisplayName("AutoPoach Elder Treant")]
        //[Description("Whether to autopoach Elder Treants.")]
        //[DefaultValue(true)]
        //[Display(Order = 94)]
        //public bool AutoPoach_Elder_Treants { get; set; } = true;

        //[DisplayName("AutoPoach Wisenkin")]
        //[Description("Whether to autopoach Wisenkins.")]
        //[DefaultValue(true)]
        //[Display(Order = 95)]
        //public bool AutoPoach_Wisenkins { get; set; } = true;

        //[DisplayName("AutoPoach Minotaur")]
        //[Description("Whether to autopoach Minotaurs.")]
        //[DefaultValue(true)]
        //[Display(Order = 96)]
        //public bool AutoPoach_Minotaurs { get; set; } = true;

        //[DisplayName("AutoPoach Sekhret")]
        //[Description("Whether to autopoach Sekhrets.")]
        //[DefaultValue(true)]
        //[Display(Order = 97)]
        //public bool AutoPoach_Sekhrets { get; set; } = true;

        //[DisplayName("AutoPoach Malboro")]
        //[Description("Whether to autopoach Malboros.")]
        //[DefaultValue(true)]
        //[Display(Order = 98)]
        //public bool AutoPoach_Malboros { get; set; } = true;

        //[DisplayName("AutoPoach Ochu")]
        //[Description("Whether to autopoach Ochus.")]
        //[DefaultValue(true)]
        //[Display(Order = 99)]
        //public bool AutoPoach_Ochus { get; set; } = true;

        //[DisplayName("AutoPoach Greater Malboro")]
        //[Description("Whether to autopoach Greater Malboros.")]
        //[DefaultValue(true)]
        //[Display(Order = 100)]
        //public bool AutoPoach_Greater_Malboros { get; set; } = true;

        //[DisplayName("AutoPoach Behemoth")]
        //[Description("Whether to autopoach Behemoths.")]
        //[DefaultValue(true)]
        //[Display(Order = 101)]
        //public bool AutoPoach_Behemoths { get; set; } = true;

        //[DisplayName("AutoPoach Behemoth King")]
        //[Description("Whether to autopoach Behemoth Kings.")]
        //[DefaultValue(true)]
        //[Display(Order = 102)]
        //public bool AutoPoach_Behemoth_Kings { get; set; } = true;

        //[DisplayName("AutoPoach Dark Behemoth")]
        //[Description("Whether to autopoach Dark Behemoths.")]
        //[DefaultValue(true)]
        //[Display(Order = 103)]
        //public bool AutoPoach_Dark_Behemoths { get; set; } = true;

        //[DisplayName("AutoPoach Dragon")]
        //[Description("Whether to autopoach Dragons.")]
        //[DefaultValue(true)]
        //[Display(Order = 104)]
        //public bool AutoPoach_Dragons { get; set; } = true;

        //[DisplayName("AutoPoach Blue Dragon")]
        //[Description("Whether to autopoach Blue Dragons.")]
        //[DefaultValue(true)]
        //[Display(Order = 105)]
        //public bool AutoPoach_Blue_Dragons { get; set; } = true;

        //[DisplayName("AutoPoach Red Dragon")]
        //[Description("Whether to autopoach Red Dragons.")]
        //[DefaultValue(true)]
        //[Display(Order = 106)]
        //public bool AutoPoach_Red_Dragons { get; set; } = true;

        //[DisplayName("AutoPoach Hydra")]
        //[Description("Whether to autopoach Hydras.")]
        //[DefaultValue(true)]
        //[Display(Order = 107)]
        //public bool AutoPoach_Hydras { get; set; } = true;

        //[DisplayName("AutoPoach Greater Hydra")]
        //[Description("Whether to autopoach Greater Hydras.")]
        //[DefaultValue(true)]
        //[Display(Order = 108)]
        //public bool AutoPoach_Greater_Hydras { get; set; } = true;

        //[DisplayName("AutoPoach Tiamat")]
        //[Description("Whether to autopoach Tiamats.")]
        //[DefaultValue(true)]
        //[Display(Order = 109)]
        //public bool AutoPoach_Tiamats { get; set; } = true;
    }

    public class ConfiguratorMixin : ConfiguratorMixinBase
    {

    }
}
