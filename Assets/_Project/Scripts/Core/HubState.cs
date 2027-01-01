using FridgeRaider.Data;

namespace FridgeRaider.Core
{
    /// <summary>The den, between one night and the next: progress of the campaign and upgrades.</summary>
    public sealed class HubState : IGameState
    {
        private readonly GameManager game;

        public HubState(GameManager game)
        {
            this.game = game;
        }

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
        /// Buys one level of the upgrade, if possible. The screen does not change, so there is no
        /// StateChanged: the view reads the result from CampaignState.
        /// </summary>
        public void BuyUpgrade(UpgradeDefinition upgrade)
        {
            game.Campaign.TryBuy(upgrade);
        }

        /// <summary>Goes to choose a house for tonight.</summary>
        public void GoOut()
        {
            game.ChangeState(new HouseSelectState(game));
        }
    }
}
