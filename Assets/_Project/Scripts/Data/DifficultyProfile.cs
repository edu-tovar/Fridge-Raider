namespace FridgeRaider.Data
{
    /// <summary>How hard a house is tonight. DifficultyCurve creates it from the visits so far.</summary>
    public readonly struct DifficultyProfile
    {
        public DifficultyProfile(
            int trapCount,
            float foodAmount,
            float hiddenRatio,
            float speedMul,
            float visionMul,
            float hearingMul)
        {
            TrapCount = trapCount;
            FoodAmount = foodAmount;
            HiddenRatio = hiddenRatio;
            SpeedMul = speedMul;
            VisionMul = visionMul;
            HearingMul = hearingMul;
        }

        public int TrapCount { get; }

        /// <summary>Fraction of the house's BaseFood that appears tonight.</summary>
        public float FoodAmount { get; }

        /// <summary>Fraction of the food that is hidden, from 0 to 1.</summary>
        public float HiddenRatio { get; }

        public float SpeedMul { get; }
        public float VisionMul { get; }
        public float HearingMul { get; }
    }
}
