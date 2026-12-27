using UnityEngine;

namespace FridgeRaider.Data
{
    /// <summary>
    /// Turns the visits to a house into its difficulty. In every curve, the horizontal axis is the
    /// number of previous visits. A new asset changes nothing: no traps, all the food in sight and the
    /// owner as in its profile.
    /// </summary>
    [CreateAssetMenu(menuName = "Fridge Raider/Difficulty Curve", fileName = "DifficultyCurve")]
    public sealed class DifficultyCurve : ScriptableObject
    {
        [SerializeField, Tooltip("Number of traps.")]
        private AnimationCurve traps = new AnimationCurve();
        [SerializeField, Tooltip("Fraction of the house's base food.")]
        private AnimationCurve food = AnimationCurve.Constant(0f, 1f, 1f);
        [SerializeField, Tooltip("Fraction of the food that is hidden, from 0 to 1.")]
        private AnimationCurve hidden = new AnimationCurve();
        [SerializeField, Tooltip("Multiplies the owner's speed.")]
        private AnimationCurve speed = AnimationCurve.Constant(0f, 1f, 1f);
        [SerializeField, Tooltip("Multiplies the owner's vision range.")]
        private AnimationCurve vision = AnimationCurve.Constant(0f, 1f, 1f);
        [SerializeField, Tooltip("Multiplies the owner's hearing factor.")]
        private AnimationCurve hearing = AnimationCurve.Constant(0f, 1f, 1f);

        public AnimationCurve Traps => traps;
        public AnimationCurve Food => food;
        public AnimationCurve Hidden => hidden;
        public AnimationCurve Speed => speed;
        public AnimationCurve Vision => vision;
        public AnimationCurve Hearing => hearing;

        public DifficultyProfile Evaluate(int visits)
        {
            return new DifficultyProfile(
                trapCount: Mathf.RoundToInt(traps.Evaluate(visits)),
                foodAmount: food.Evaluate(visits),
                hiddenRatio: Mathf.Clamp01(hidden.Evaluate(visits)),
                speedMul: speed.Evaluate(visits),
                visionMul: vision.Evaluate(visits),
                hearingMul: hearing.Evaluate(visits));
        }
    }
}
