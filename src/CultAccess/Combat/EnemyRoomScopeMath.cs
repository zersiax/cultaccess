namespace CultAccess.Combat
{
    /// <summary>Pure planar bounds check shared with the regression harness.</summary>
    internal static class EnemyRoomScopeMath
    {
        internal static bool Contains(
            float x, float y,
            float minX, float minY,
            float maxX, float maxY,
            float margin)
        {
            return x >= minX - margin && x <= maxX + margin &&
                   y >= minY - margin && y <= maxY + margin;
        }
    }
}
