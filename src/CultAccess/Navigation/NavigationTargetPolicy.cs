namespace CultAccess.Navigation
{
    /// <summary>Pure route-mode policy shared with the regression harness.</summary>
    internal static class NavigationTargetPolicy
    {
        internal static bool RequiresPathfinder(bool scriptedProximityConversation) =>
            !scriptedProximityConversation;
    }
}
