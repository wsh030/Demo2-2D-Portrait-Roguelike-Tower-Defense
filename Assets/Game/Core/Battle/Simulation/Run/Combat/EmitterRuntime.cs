
namespace Game.Battle
{
    public sealed  class EmitterRuntime
    {
        public string Id { get; }
        public Float2 Position { get; }
        public float Range { get; }

        public EmitterRuntime(EmitterSetup setup)
        {
            Id = setup.Id;
            Position = setup.Position;
            Range = setup.Range;
        }
    }
}
