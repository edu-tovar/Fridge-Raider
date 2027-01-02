using FridgeRaider.Campaign;

namespace FridgeRaider.Core
{
    /// <summary>The map of a house, where the raccoon chooses its entry.</summary>
    public sealed class EntrySelectState : IGameState
    {
        private readonly GameManager game;

        public EntrySelectState(GameManager game, HouseRecord house)
        {
            this.game = game;
            House = house;
        }

        public HouseRecord House { get; }

        public void Enter()
        {
        }

        public void Tick(float dt)
        {
        }

        public void Exit()
        {
        }

        /// <summary>
        /// Starts the night at that entry. Used ones are ignored. The entry is used up when the night
        /// ends, not here.
        /// </summary>
        /// <param name="entry">Index of the entry in HouseRecord.UsedEntries.</param>
        public void Select(int entry)
        {
            if (House.UsedEntries[entry])
            {
                return;
            }

            game.ChangeState(new NightState(game, House, entry));
        }

        /// <summary>Returns to the choice of house, to compare it with the others.</summary>
        public void Back()
        {
            game.ChangeState(new HouseSelectState(game));
        }
    }
}
