using System;

namespace FridgeRaider.Shared
{
    /// <summary>
    /// Wraps another provider and passes every stat through. Each upgrade or penalty overrides only
    /// the stats it changes.
    /// </summary>
    public abstract class StatDecorator : IStatProvider
    {
        protected readonly IStatProvider inner;

        protected StatDecorator(IStatProvider inner)
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public virtual float Speed => inner.Speed;
        public virtual int Capacity => inner.Capacity;
        public virtual float NoiseFactor => inner.NoiseFactor;
        public virtual float SniffCooldown => inner.SniffCooldown;
        public virtual float SniffRadius => inner.SniffRadius;
        public virtual bool SniffShowsCategory => inner.SniffShowsCategory;
    }
}
