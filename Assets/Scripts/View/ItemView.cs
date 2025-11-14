using AlvaroPerez.MergeFactories.Model;
using AlvaroPerez.MergeFactories.Utils.Unity;
using System;
using System.Linq;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public class ItemView : MonoBehaviour
    {
        private static readonly Plane raycastPlane = new Plane(Vector3.up, 0);

        [SerializeField] private ClickCapture clickCapture = null;
        [SerializeField] private Transform shakeRoot = null;
        [Space]
        [SerializeField] private Renderer[] colorRenderers = new Renderer[0];
        [SerializeField] private Renderer[] allRenderers = new Renderer[0];
        [SerializeField] private Collider[] colliders = new Collider[0];
        [Space]
        [SerializeField] private LevelConditionalData[] levelDatas = new LevelConditionalData[0];
        [Space]
        [SerializeField] private ActiveProducerView[] activeProducerViews = new ActiveProducerView[0];
        [SerializeField] private PassiveProducerView[] passiveProducerViews = new PassiveProducerView[0];


        private bool instantiateRendererMaterials = false;
        private float? mouseDownTime = default;
        private GameObject dragGhost;
        private bool draggingOutside;

        public Item Item
        {
            get => item;
            set
            {
                item = value;
                SetComponentViews();
            }
        }

        public ViewManager ViewManager { get; set; }
        public ViewConfiguration ViewConfiguration => ViewManager.ViewConfiguration;

        private bool highlightMerge;
        private float highlightMergeStart;
        private ItemView mergeCandidate = null;
        private Item item;

        public bool HighlightMerge
        {
            get => highlightMerge;
            set
            {
                if (!highlightMerge && value)
                {
                    highlightMergeStart = Time.realtimeSinceStartup;
                }
                else if (highlightMerge && !value)
                {
                    highlightMergeStart = 0;
                }

                highlightMerge = value;
            }
        }

        [Serializable]
        public class LevelConditionalData
        {
            [SerializeField] private int level = 0;
            [SerializeField] private GameObject[] activeGameObjects = new GameObject[0];
            [SerializeField] private bool setColor;
            [SerializeField] private Color color;

            public int Level => level;
            public GameObject[] ActiveGameObjects => activeGameObjects;

            public bool SetColor => setColor;
            public Color Color => color;

            public static int CompareLevel(LevelConditionalData x, LevelConditionalData y)
            {
                return x.level.CompareTo(y.level);
            }
        }


        [ContextMenu("Collect components")]
        private void CollectComponents()
        {
            allRenderers = GetComponentsInChildren<Renderer>();
            colliders = GetComponentsInChildren<Collider>();
        }

        private void Reset()
        {
            CollectComponents();
            clickCapture = GetComponentInChildren<ClickCapture>();
        }

        private void Start()
        {
            InstantiateRendererMaterials();
            SubscribeMouseEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeMouseEvents();
        }

        private void LateUpdate()
        {

            HighlightMergeCandidate();
        }

        private void HighlightMergeCandidate()
        {
            if (shakeRoot == null)
            {
                return;
            }

            if (HighlightMerge)
            {
                var frequency = ViewConfiguration.ShakeFrequency;
                var amplitude = ViewConfiguration.ShakeAmplitude;

                var t = Time.realtimeSinceStartup - highlightMergeStart;
                var x = Mathf.Sin(t * frequency.x) * amplitude.x;
                var z = Mathf.Sin(t * frequency.y) * amplitude.y;
                shakeRoot.localPosition = new Vector3(x, 0, z);
            }
            else
            {
                shakeRoot.localPosition = Vector3.zero;
            }
        }

        private void InstantiateRendererMaterials()
        {
            if (instantiateRendererMaterials)
            {
                return;
            }

            // Since we're gonna modify the materials, we should make them unique for each instance

            var allReferencedRenderers = Enumerable.Empty<Renderer>();
            if (colorRenderers != null)
            {
                allReferencedRenderers = allReferencedRenderers.Union(colorRenderers);
            }
            if (allRenderers != null)
            {
                allReferencedRenderers = allReferencedRenderers.Union(allRenderers);
            }

            foreach (var renderer in allReferencedRenderers)
            {
                if (renderer != null)
                {
                    renderer.sharedMaterial = Instantiate(renderer.sharedMaterial);
                }
            }

            instantiateRendererMaterials = true;
        }

        public void SetItem(Item newItem)
        {
            InstantiateRendererMaterials();
            SetLeveledMeshes(newItem);
        }

        private void SetLeveledMeshes(Item newItem)
        {
            var level = newItem.Level;

            Array.Sort(levelDatas, LevelConditionalData.CompareLevel);

            Color? color = default;
            foreach (var levelData in levelDatas)
            {
                var active = levelData.Level <= level;
                if (active && levelData.SetColor)
                {
                    color = levelData.Color;
                }

                // Activate meshes if
                if (levelData.ActiveGameObjects != null)
                {
                    foreach (var gameObject in levelData.ActiveGameObjects)
                    {
                        gameObject.SetActive(active);
                    }
                }
            }

            if (colorRenderers != null && color.HasValue)
            {
                foreach (var renderer in colorRenderers)
                {
                    renderer.sharedMaterial.color = color.Value;
                }
            }
        }

        private void CreateDragGhost()
        {
            dragGhost = Instantiate(gameObject);

            var ghostItemView = dragGhost.GetComponent<ItemView>();
            dragGhost.name = "Ghost";
            ghostItemView.InstantiateRendererMaterials();

            foreach (var collider in ghostItemView.colliders)
            {
                collider.enabled = false;
            }

            foreach (var renderer in ghostItemView.allRenderers)
            {
                if (renderer == null)
                {
                    continue;
                }

                var color = renderer.sharedMaterial.color;
                color.r *= ViewConfiguration.GhostDarken;
                color.g *= ViewConfiguration.GhostDarken;
                color.b *= ViewConfiguration.GhostDarken;
                renderer.sharedMaterial.color = color;
            }
        }

        #region MouseEvents

        private void SubscribeMouseEvents()
        {
            if (clickCapture != null)
            {
                clickCapture.OnMouseDownEv += OnMouseDownReceived;
                clickCapture.OnMouseUpEv += OnMouseUpReceived;
                clickCapture.OnMouseExitEv += OnMouseExitReceived;
                clickCapture.OnMouseEnterEv += OnMouseEnterReceived;
                clickCapture.OnMouseUpAsButtonEv += OnMouseUpAsButtonReceived;
                clickCapture.OnMouseDragEv += OnMouseDragReceived;
            }
        }

        private void UnsubscribeMouseEvents()
        {
            if (clickCapture != null)
            {
                clickCapture.OnMouseDownEv -= OnMouseDownReceived;
                clickCapture.OnMouseUpEv -= OnMouseUpReceived;
                clickCapture.OnMouseExitEv -= OnMouseExitReceived;
                clickCapture.OnMouseEnterEv -= OnMouseEnterReceived;
                clickCapture.OnMouseUpAsButtonEv -= OnMouseUpAsButtonReceived;
                clickCapture.OnMouseDragEv -= OnMouseDragReceived;
            }
        }

        private void OnMouseDownReceived()
        {
            mouseDownTime = Time.realtimeSinceStartup;
        }

        private void OnMouseUpReceived()
        {
            mouseDownTime = default;

            if (dragGhost != null)
            {
                AttemptMergeAtMousePosition();

                UnityEngine.Object.Destroy(dragGhost);
                dragGhost = null;
            }
            draggingOutside = false;

            RemoveMergeCandidate();
        }

        private void RemoveMergeCandidate()
        {
            if (mergeCandidate != null)
            {
                mergeCandidate.HighlightMerge = false;
            }
            mergeCandidate = null;
        }

        private void OnMouseEnterReceived()
        {
            if (mouseDownTime.HasValue)
            {
                draggingOutside = true;
            }
        }

        private void OnMouseExitReceived()
        {
            if (mouseDownTime.HasValue)
            {
                draggingOutside = true;
            }
        }

        private void OnMouseUpAsButtonReceived()
        {
            if (mouseDownTime.HasValue &&
                Time.realtimeSinceStartup - mouseDownTime.Value <= ViewConfiguration.ClickThreshold)
            {
                Item.Activate();
            }
        }

        private void OnMouseDragReceived()
        {
            if (!draggingOutside || (mouseDownTime.HasValue &&
                Time.realtimeSinceStartup - mouseDownTime.Value <= ViewConfiguration.ClickThreshold))
            {
                // No drag in click threshold or until exited the collider
                return;
            }

            if (dragGhost == null)
            {
                CreateDragGhost();
            }

            FindMergeCandidateAtMousePosition();
        }

        #endregion


        private void FindMergeCandidateAtMousePosition()
        {
            var ray = ViewManager.Camera.ScreenPointToRay(Input.mousePosition);
            if (raycastPlane.Raycast(ray, out var distance))
            {
                dragGhost.transform.position = ray.GetPoint(distance);
            }

            if (ViewManager.FindItemAtCameraRay(ray, out var draggingOver))
            {
                if (!Item.CanBeMergedWith(draggingOver.Item))
                {
                    draggingOver = null;
                }
            }

            if (draggingOver == null || draggingOver != mergeCandidate)
            {
                RemoveMergeCandidate();

                if (draggingOver != null)
                {
                    mergeCandidate = draggingOver;
                    mergeCandidate.HighlightMerge = true;
                }
            }
        }

        private void AttemptMergeAtMousePosition()
        {
            var ray = ViewManager.Camera.ScreenPointToRay(Input.mousePosition);
            if (ViewManager.FindItemAtCameraRay(ray, out var draggingOver) &&
                Item.CanBeMergedWith(draggingOver.Item))
            {
                Item.MergeWith(draggingOver.Item);
            }
        }


        private void SetComponentViews()
        {
            int nPassives = 0;
            int nActives = 0;

            // Iterate components and assign to the available views
            foreach (var component in Item.Components)
            {
                switch(component)
                {
                    case PassiveProducer passiveProducer:
                        {
                            if (passiveProducerViews.Length > nPassives)
                            {
                                passiveProducerViews[nPassives].PassiveProducer = passiveProducer;
                            }
                            ++nPassives;
                        }
                        break;
                    case ActiveProducer activeProducer:
                        {
                            if (activeProducerViews.Length > nActives)
                            {
                                activeProducerViews[nActives].ActiveProducer = activeProducer;
                            }
                            ++nActives;
                        }
                        break;
                }
            }

            // Unassign any remaining ones
            for(; nPassives < passiveProducerViews.Length; ++nPassives)
            {
                passiveProducerViews[nPassives].PassiveProducer = null;
            }

            for (; nActives < activeProducerViews.Length; ++nActives)
            {
                activeProducerViews[nActives].ActiveProducer = null;
            }
        }
    }
}
