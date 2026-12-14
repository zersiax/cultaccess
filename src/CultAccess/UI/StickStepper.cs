namespace CultAccess.UI
{
    /// <summary>
    /// Turns one analogue stick axis into single steps, for the settings menu.
    ///
    /// A step fires once when the axis is pushed past <see cref="Press"/>, and not again until
    /// it has come back inside <see cref="Release"/>. The gap between the two keeps a stick
    /// resting near the threshold from stepping over and over. There is no auto-repeat: the
    /// arrow keys and the D-pad do not repeat in this menu either, so a held stick behaves
    /// the same way as everything else.
    /// </summary>
    internal sealed class StickStepper
    {
        internal const float Press = 0.6f;
        internal const float Release = 0.3f;

        private int _direction;

        /// <summary>1 or -1 on the frame the axis is pushed past the threshold, otherwise 0.</summary>
        internal int Step(float axis)
        {
            // Still pushed the same way: that push has already stepped.
            if (_direction != 0 && axis * _direction >= Release) return 0;

            // Back near the centre, or flicked straight across to the other side, which counts
            // as a new push in the same frame.
            _direction = 0;
            if (axis >= Press) _direction = 1;
            else if (axis <= -Press) _direction = -1;
            return _direction;
        }

        internal void Reset() => _direction = 0;
    }
}
