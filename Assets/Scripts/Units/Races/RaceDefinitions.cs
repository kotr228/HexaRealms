namespace HexaRealms.Units.Races
{
    public enum RaceType
    {
        // ── Люди ─────────────────────────────────
        HumanOrderOfLight,   // Орден Світла
        HumanFreeBaron,      // Вільні Барони

        // ── Ельфи ────────────────────────────────
        ElfForest,           // Лісові Ельфи
        ElfDark,             // Темні Сородичі

        // ── Демони ───────────────────────────────
        DemonHellborn,       // Пекельні Споріднені
        DemonSoulEater,      // Пожирачі Душ

        // ── Дворфи ───────────────────────────────
        DwarfSteelMaster,    // Майстри Сталі
        DwarfTechno,         // Техноманти
    }

    public enum UnitTier
    {
        Tier1 = 1,
        Tier2 = 2,
        Tier3 = 3,
        Tier4 = 4,
        Tier5 = 5,
        Tier6 = 6,
        Tier7 = 7,
        Tier8 = 8,
        Tier9 = 9,
    }

    public enum UnitGrade
    {
        Base,     // базовий юніт
        Upgraded, // модифікація (апгрейд)
    }

    public enum DamageType
    {
        Physical,
        Magical,
        Fire,
        Ice,
        Lightning,
        Poison,
        Pure,     // ігнорує будь-який захист
    }

    public enum MovementType
    {
        Ground,
        Flying,
        Aquatic,
    }

    public enum AttackType
    {
        Melee,
        Ranged,
        MagicRanged,
        AOE,
    }
}
