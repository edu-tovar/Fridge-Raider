namespace FridgeRaider.Player
{
    /// <summary>
    /// Something in the house the raccoon can use by holding a button. Releasing it or walking away
    /// cancels, and each press does a single thing.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Seconds the button must be held right now; zero to act at once.</summary>
        float HoldTime(RaccoonController raccoon);

        void Interact(RaccoonController raccoon);
    }
}
