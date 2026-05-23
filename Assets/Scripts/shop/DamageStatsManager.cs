public static class DamageStatsManager
{
    public static int TotalDamageToEnemies { get; private set; }

    public static void ResetRunDamage()
    {
        TotalDamageToEnemies = 0;
    }

    public static void AddDamageToEnemies(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        TotalDamageToEnemies += amount;
    }

    public static void AddDamageToEnemy(int amount)
    {
        AddDamageToEnemies(amount);
    }

    public static void RecordDamageToEnemy(int amount)
    {
        AddDamageToEnemies(amount);
    }

    public static void RecordDamageToEnemies(int amount)
    {
        AddDamageToEnemies(amount);
    }
}