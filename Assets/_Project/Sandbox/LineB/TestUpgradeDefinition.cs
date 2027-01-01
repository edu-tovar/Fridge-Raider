using FridgeRaider.Data;
using FridgeRaider.Shared;

namespace FridgeRaider.Sandbox.LineB
{
    /// <summary>An upgrade that can be bought but changes no stats. The real ones belong to line A.</summary>
    public sealed class TestUpgradeDefinition : UpgradeDefinition
    {
        public override StatDecorator Wrap(IStatProvider inner, int level)
        {
            return new UnchangedStats(inner);
        }

        private sealed class UnchangedStats : StatDecorator
        {
            public UnchangedStats(IStatProvider inner) : base(inner)
            {
            }
        }
    }
}
