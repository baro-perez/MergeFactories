
using AlvaroPerez.MergeFactories.Utils;

namespace AlvaroPerez.MergeFactories.Model
{
    public interface IItemComponent
    {
        IItemComponentClass ComponentClass { get; }

        bool CanBeMerged(Board board, Item thisItem, Item otherItem);
        void OnMerge(Board board, Item newItem, ref IntVector2 position, Item sourceA, Item sourceB);
        void Tick(Board board, Item item, float deltaTime);
        void Activate(Board board, Item item);
        string Serialize();
    }
}
