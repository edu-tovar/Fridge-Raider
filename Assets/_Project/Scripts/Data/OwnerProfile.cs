using UnityEngine;

namespace FridgeRaider.Data
{
    [CreateAssetMenu(menuName = "Fridge Raider/Owner", fileName = "Owner")]
    public sealed class OwnerProfile : ScriptableObject
    {
        [SerializeField, Tooltip("Prefab with the OwnerAgent on its root.")]
        private GameObject prefab;
        [SerializeField, Min(0f)] private float baseSpeed;
        [SerializeField, Min(0f)] private float visionRange;
        [SerializeField, Range(0f, 360f), Tooltip("Full width of the vision cone, in degrees.")]
        private float visionAngle;
        [SerializeField, Min(0f), Tooltip("Multiplies the radius of every noise. Above 1, the owner hears beyond it.")]
        private float hearingFactor;
        [SerializeField, Min(0f), Tooltip("Seconds without finding anything before going back to patrol.")]
        private float investigateTime;
        [SerializeField, Min(0f), Tooltip("Seconds searching hiding spots before giving up.")]
        private float searchTimeout;
        [SerializeField] private PatrolMode patrol;
        [SerializeField] private BrainType brainType;

        public GameObject Prefab => prefab;
        public float BaseSpeed => baseSpeed;
        public float VisionRange => visionRange;
        public float VisionAngle => visionAngle;
        public float HearingFactor => hearingFactor;
        public float InvestigateTime => investigateTime;
        public float SearchTimeout => searchTimeout;
        public PatrolMode Patrol => patrol;
        public BrainType BrainType => brainType;
    }
}
