using System.Collections.Generic;

namespace AlvaroPerez.MergeFactories.Utils
{
    public interface IReadOnly2DArray<T> : IEnumerable<T>
    { 
        T this[int i, int j] { get; }

        int SizeX { get; }
        int SizeY { get; }
    }
}
