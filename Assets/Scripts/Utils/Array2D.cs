using System.Collections;
using System.Collections.Generic;

namespace AlvaroPerez.MergeFactories.Utils
{
    public class Array2D<T> : IReadOnly2DArray<T>
    {
        private T[,] items;

        public Array2D(int w, int h)
        {
            this.items = new T[w, h];
        }

        public T this[int i, int j]
        {
            get => items[i, j];
            set => items[i, j] = value;
        }

        public int SizeX => items.GetLength(0);
        public int SizeY => items.GetLength(1);

        public IEnumerator<T> GetEnumerator()
        {
            var sizeX = SizeX;
            var sizeY = SizeY;
            for (int i = 0; i < sizeX; ++i)
            {
                for (int j = 0; j < sizeY; ++j)
                {
                    yield return items[i, j];
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
