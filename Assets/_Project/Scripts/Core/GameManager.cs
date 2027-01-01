using FridgeRaider.Campaign;
using FridgeRaider.Data;
using FridgeRaider.Shared;
using UnityEngine;

namespace FridgeRaider.Core
{
    /// <summary>
    /// The only Singleton. It persists between scenes and runs before the other components, so that the
    /// EventBus exists when they subscribe in OnEnable. Nothing below Core uses it.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        private readonly GameStateMachine stateMachine = new GameStateMachine();

        public static GameManager Instance { get; private set; }

        public IGameState Current => stateMachine.Current;

        /// <summary>Null until the first campaign starts.</summary>
        public CampaignState Campaign { get; private set; }

        public EventBus Events { get; private set; }
        public GameConfig Config => config;

        /// <summary>
        /// Creates a new campaign, instead of cleaning the previous one, and goes to the den. Both Play
        /// and Play again call it.
        /// </summary>
        public void StartNewCampaign()
        {
            Campaign = new CampaignState(config);
            ChangeState(new HubState(this));
        }

        /// <summary>Publishes StateChanged once the new state has been entered.</summary>
        public void ChangeState(IGameState next)
        {
            stateMachine.ChangeState(next);
            Events.Publish(new StateChanged(Current));
        }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Events = new EventBus();
        }

        // Not in Awake: the views have not subscribed yet and would miss the first StateChanged.
        private void Start()
        {
            ChangeState(new MainMenuState(this));
        }

        private void Update()
        {
            stateMachine.Tick(Time.deltaTime);
        }
    }
}
