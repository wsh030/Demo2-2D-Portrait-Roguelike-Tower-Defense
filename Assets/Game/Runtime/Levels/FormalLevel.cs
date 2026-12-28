
namespace Game.Levels
{
    public sealed class FormalLevel
    {
        public LevelContent Content { get; }
        public LevelRewardConfig Rewards { get; }

        public FormalLevel(LevelContent content, LevelRewardConfig rewards)
        {
            Content = content;
            Rewards = rewards;
        }
    }
}
