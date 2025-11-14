using AlvaroPerez.MergeFactories.Model;
using AlvaroPerez.MergeFactories.Utils;
using AlvaroPerez.MergeFactories.Utils.Unity;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public class ViewManager : MonoBehaviour
    {
        [SerializeField] private ViewConfiguration viewConfiguration = null;
        [SerializeField] private Transform gameOrigin = null;
        [SerializeField] private Camera gameCamera = null;
        [Space]
        [SerializeField] private Transform boardTransfom = null;
        [SerializeField] private float boardBorder = 0.05f;
        [SerializeField] private float boardScaleFactor = 0.1f;

        private Dictionary<Item, ItemView> itemViews = new Dictionary<Item, ItemView>();

        public Board Board { get; set; }
        public Camera Camera => gameCamera;
        public ViewConfiguration ViewConfiguration => viewConfiguration;

        public void Setup()
        {
            if (Board != null)
            {
                Board.OnItemAboutToRemove += OnItemAboutToRemove;
                Board.OnItemPlaced += OnItemPlaced;

                if (boardTransfom != null)
                {
                    var boardOffset = (Board.Items.SizeX % 2 == 0) ? 0 : .5f;
                    boardTransfom.position = GetWorldPosition(
                        new Vector2(Board.Items.SizeX * .5f - boardOffset, Board.Items.SizeY * .5f - boardOffset));

                    // Swap X and Y to get the correct rotation
                    boardTransfom.localScale = new Vector3(
                        Board.Items.SizeY * viewConfiguration.CellSize.y * boardScaleFactor + boardBorder,
                        1,
                        Board.Items.SizeX * viewConfiguration.CellSize.x * boardScaleFactor + boardBorder);

                    var cameraPosition = boardTransfom.position;
                    cameraPosition.y = Camera.transform.position.y;
                    Camera.transform.position = cameraPosition;
                }

            }
        }

        public void TearDown()
        {
            if (Board != null)
            {
                Board.OnItemAboutToRemove -= OnItemAboutToRemove;
                Board.OnItemPlaced -= OnItemPlaced;
            }

            foreach(var itemView in itemViews)
            {
                UnityEngine.Object.Destroy(itemView.Value.gameObject);
            }
            itemViews.Clear();
        }

        private void OnItemPlaced(Board board, Board.OnItemPlacedEventArgs args)
        {
            var newItem = args.newItem;
            var newItemPrefab = viewConfiguration.GetItemViewPrefab(newItem);
            var newItemGameObject = UnityEngine.Object.Instantiate(newItemPrefab.gameObject);
            var newItemView = newItemGameObject.GetComponent<ItemView>();

            var position = newItem.Position;
            newItemGameObject.name = $"{newItem.ItemClass.TypeId}-lvl{newItem.Level}-{{{position.x},{position.y}}}";
            var newItemTransform = newItemGameObject.transform;
            newItemTransform.parent = gameOrigin;
            newItemTransform.localPosition = GetWorldPosition(new Vector2(position.x, position.y));
            newItemTransform.localRotation = Quaternion.identity;
            newItemTransform.localScale = Vector3.one;

            newItemView.Item = newItem;
            newItemView.ViewManager = this;
            newItemView.SetItem(newItem);
            itemViews[newItem] = newItemView;

        }

        private Vector3 GetWorldPosition(Vector2 position)
        {
            // Swap X and Y to get the correct rotation
            return new Vector3(
                (position.y - Board.Items.SizeY * .5f) * viewConfiguration.CellSize.y,
                0,
                (Board.Items.SizeX - position.x - Board.Items.SizeX * .5f) * viewConfiguration.CellSize.x);
        }

        private void OnItemAboutToRemove(Board board, Board.OnItemAboutToRemoveEventArgs args)
        {
            if (itemViews.TryGetValue(args.removingItem, out var itemView))
            {
                UnityEngine.Object.Destroy(itemView.gameObject);
                itemViews.Remove(args.removingItem);
            }
        }

        public bool FindItemAtCameraRay(Ray ray, out ItemView itemView)
        {
            if (!Physics.Raycast(ray, out var hitInfo))
            {
                itemView = null;
                return false;
            }

            var collider = hitInfo.collider;
            itemView = collider.GetComponent<ItemView>();
            if (itemView != null)
            {
                return true;
            }

            var indirectReference = collider.GetComponent<IndirectReference>();
            if (indirectReference != null && indirectReference.Reference != null)
            {
                var reference = indirectReference.Reference;
                itemView = reference switch
                {
                    ItemView referencedItemView => referencedItemView,
                    GameObject referencedGameObject => referencedGameObject.GetComponent<ItemView>(),
                    Component referencedComponent => referencedComponent.GetComponent<ItemView>(),
                    _ => itemView
                };
            }

            return itemView != null;
        }
    }
}
