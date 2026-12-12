namespace CultAccess.Audio
{
    /// <summary>Which independently owned target currently drives the shared beacon.</summary>
    internal enum BeaconOwner
    {
        None,
        Enemy,
        Navigation,
    }

    /// <summary>
    /// Keeps the normal enemy-first contract in one testable decision while permitting a
    /// narrowly requested navigation override. The override never clears the enemy slot;
    /// when navigation ends, the same enemy becomes audible again automatically.
    /// </summary>
    internal static class BeaconOwnership
    {
        internal static BeaconOwner Resolve(
            bool enemyActive,
            bool navigationActive,
            bool navigationOverridesEnemy)
        {
            if (navigationOverridesEnemy && navigationActive) return BeaconOwner.Navigation;
            if (enemyActive) return BeaconOwner.Enemy;
            if (navigationActive) return BeaconOwner.Navigation;
            return BeaconOwner.None;
        }
    }
}
