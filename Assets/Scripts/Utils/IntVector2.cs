namespace AlvaroPerez.MergeFactories.Utils
{
    /// <summary>
    /// Unity has a Vector2Int, but by keeping this class as native we don't depend on it for this module
    /// and therefore this could run in an Unity-independent context like a server
    /// </summary>
    public readonly struct IntVector2
    {
        public readonly int x;
        public readonly int y;

        public IntVector2(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public IntVector2 WithX(int newX)
        {
            return new IntVector2(newX, y);
        }

        public IntVector2 WithY(int newY)
        {
            return new IntVector2(x, newY);
        }

        public override bool Equals(object obj)
        {
            return obj is IntVector2 vector &&
                   x == vector.x &&
                   y == vector.y;
        }

        public override int GetHashCode()
        {
            var hashCode = 1502939027;
            hashCode = hashCode * -1521134295 + x.GetHashCode();
            hashCode = hashCode * -1521134295 + y.GetHashCode();
            return hashCode;
        }
    }
}
