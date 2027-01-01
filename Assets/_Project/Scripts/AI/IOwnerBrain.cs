namespace FridgeRaider.AI
{
    /// <summary>Decides what the owner does. NightBuilder chooses it; OwnerAgent does not know which one it has.</summary>
    public interface IOwnerBrain
    {
        OwnerCommand Decide(OwnerContext ctx);
    }
}
