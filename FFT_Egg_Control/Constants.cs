namespace FFT_Egg_Control.Constants
{
    public static class Constants
    {
        public enum MonsterID
        {
            Chocobo = 94,
            Black_Chocobo = 95,
            Red_Chocobo = 96,
            Goblin = 97,
            Black_Goblin = 98,
            Gobbledygook = 99,
            Bomb = 100,
            Grenade = 101,
            Exploder = 102,
            Red_Panther = 103,
            Coeurl = 104,
            Vampire_Cat = 105,
            Piscodaemon = 106,
            Squidraken = 107,
            Mindflayer = 108,
            Skeleton = 109,
            Bonesnatch = 110,
            Skeletal_Fiend = 111,
            Ghoul = 112,
            Ghast = 113,
            Revenant = 114,
            Floating_Eye = 115,
            Ahriman = 116,
            Plague_Horror = 117,
            Jura_Aevis = 118,
            Steelhawk = 119,
            Cockatrice = 120,
            Pig = 121,
            Swine = 122,
            Wild_Boar = 123,
            Dryad = 124,
            Treant = 125,
            Elder_Treant = 126,
            Wisenkin = 127,
            Minotaur = 128,
            Sekhret = 129,
            Malboro = 130,
            Ochu = 131,
            Greater_Malboro = 132,
            Behemoth = 133,
            Behemoth_King = 134,
            Dark_Behemoth = 135,
            Dragon = 136,
            Blue_Dragon = 137,
            Red_Dragon = 138,
            Hydra = 139,
            Greater_Hydra = 140,
            Tiamat = 141,
        }

        public enum SpawnType
        {
            Generic_Male = 0,
            Generic_Female = 1,
            Ramza = 2,
            Generic_Monster = 3
        }

        public static class UITextRow
        {
            public const int ReleaseFromPartyRowKey = 521;
            public const int MonsterPoachedRowKey = 524;
            public const int ReleaseNowRowKey = 568;
            public const int ReleaseRowKey = 571;
        }

        public const int PoachAbilityID = 0x1D7;
        public const int ThiefLocalJobNumber = 0x53 - 0x4A;

        public const int JobLearnedAbilitiesOffset = 0x32;
        public const int JobLearnedAbilitiesStride = 3;

        public const int PoachAbilitySlot = 19;
    }
}
