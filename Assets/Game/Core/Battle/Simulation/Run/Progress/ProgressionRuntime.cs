namespace Game.Run
{
    public sealed class ProgressionRuntime
    {
        public string LevelId;
        public int Xp;
        public int RunLevel = 1;

        // 结算经验并返回本次升了几级
        public int GainExperience(int amount, int xpPerLevel)
        {
            if (amount <= 0) return 0;

            Xp += amount;
            int levelsGained = 0;

            while (Xp >= xpPerLevel)
            {
                Xp -= xpPerLevel;
                RunLevel++;
                levelsGained++;
            }

            return levelsGained;
        }
    }
}