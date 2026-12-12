using System.Collections;
using UnityEngine;

namespace Project.Scripts.Tickets
{
    public class ScratchCellView : MonoBehaviour
    {
        [Header("Identification")]
        public int cellIndex;

        [Header("Références visuelles et physiques")]
        [SerializeField] private SpriteRenderer scratchLayerRenderer;
        [SerializeField] private SpriteRenderer iconRenderer;
        [SerializeField] private BoxCollider cellCollider;

        [Header("Paramètres du pinceau de grattage")]
        [SerializeField] private int textureResolution = 64;
        [SerializeField] private int brushRadiusPixels = 12;
        [Range(0.1f, 1f)]
        [SerializeField] private float revealThreshold = 0.75f;

        [Header("Surbrillance de case verrouillée")]
        [SerializeField] private Color highlightColor = new Color(1f, 0.85f, 0.2f, 1f);
        [SerializeField] private float highlightDuration = 0.25f;
        [SerializeField] private float highlightScaleMultiplier = 1.15f;

        private ScratchController controller;
        private bool isRevealed;

        private Texture2D runtimeTex;
        private Color32[] pixels;
        private int totalPixels;
        private int clearedPixels;

        private Color defaultScratchColor = Color.white;
        private Vector3 defaultScratchScale = Vector3.one;
        private Coroutine highlightRoutine;

        private void Awake()
        {
            if (scratchLayerRenderer != null)
            {
                defaultScratchColor = scratchLayerRenderer.color;
                defaultScratchScale = scratchLayerRenderer.transform.localScale;
            }
        }

        public void Init(int index, Sprite icon, ScratchController scratchController)
        {
            cellIndex = index;
            controller = scratchController;
            isRevealed = false;

            if (highlightRoutine != null)
            {
                StopCoroutine(highlightRoutine);
                highlightRoutine = null;
            }

            if (scratchLayerRenderer != null)
            {
                scratchLayerRenderer.color = defaultScratchColor;
                scratchLayerRenderer.transform.localScale = defaultScratchScale;
            }

            if (iconRenderer != null)
            {
                iconRenderer.sprite = icon;
            }

            if (cellCollider != null)
            {
                cellCollider.enabled = true;
            }

            CreateScratchTexture();
        }

        /*
         * IA Shit
         */
        private void CreateScratchTexture()
        {
            if (scratchLayerRenderer == null || scratchLayerRenderer.sprite == null) return;

            int w = textureResolution;
            int h = textureResolution;
            totalPixels = w * h;
            clearedPixels = 0;

            runtimeTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            runtimeTex.filterMode = FilterMode.Bilinear;
            runtimeTex.wrapMode = TextureWrapMode.Clamp;

            Texture2D srcTex = scratchLayerRenderer.sprite.texture;
            Rect srcRect = scratchLayerRenderer.sprite.textureRect;
            pixels = new Color32[totalPixels];

            for (int y = 0; y < h; y++)
            {
                float v = (y + 0.5f) / h;
                int srcY = Mathf.Clamp(Mathf.FloorToInt(srcRect.y + v * srcRect.height), 0, srcTex.height - 1);

                for (int x = 0; x < w; x++)
                {
                    float u = (x + 0.5f) / w;
                    int srcX = Mathf.Clamp(Mathf.FloorToInt(srcRect.x + u * srcRect.width), 0, srcTex.width - 1);
                    pixels[y * w + x] = srcTex.GetPixel(srcX, srcY);
                }
            }

            runtimeTex.SetPixels32(pixels);
            runtimeTex.Apply();

            Sprite runtimeSprite = Sprite.Create(
                runtimeTex,
                new Rect(0, 0, w, h),
                new Vector2(0.5f, 0.5f),
                w / scratchLayerRenderer.sprite.bounds.size.x
            );
            scratchLayerRenderer.sprite = runtimeSprite;
            scratchLayerRenderer.enabled = true;
        }

        /*
         * IA shit
         */
        public void ScratchAtWorldPoint(Vector3 worldHitPoint)
        {
            if (isRevealed || runtimeTex == null || scratchLayerRenderer == null) return;

            if (controller != null && !controller.CanScratchCell(this))
            {
                return;
            }

            Vector3 localPos = scratchLayerRenderer.transform.InverseTransformPoint(worldHitPoint);
            Bounds b = scratchLayerRenderer.sprite.bounds;
            float u = Mathf.InverseLerp(b.min.x, b.max.x, localPos.x);
            float v = Mathf.InverseLerp(b.min.y, b.max.y, localPos.y);

            int cx = Mathf.RoundToInt(u * (textureResolution - 1));
            int cy = Mathf.RoundToInt(v * (textureResolution - 1));
            int r2 = brushRadiusPixels * brushRadiusPixels;
            bool modified = false;

            int minX = Mathf.Max(0, cx - brushRadiusPixels);
            int maxX = Mathf.Min(textureResolution - 1, cx + brushRadiusPixels);
            int minY = Mathf.Max(0, cy - brushRadiusPixels);
            int maxY = Mathf.Min(textureResolution - 1, cy + brushRadiusPixels);

            for (int y = minY; y <= maxY; y++)
            {
                int dy = y - cy;
                for (int x = minX; x <= maxX; x++)
                {
                    int dx = x - cx;
                    if (dx * dx + dy * dy <= r2)
                    {
                        int idx = y * textureResolution + x;
                        if (pixels[idx].a != 0)
                        {
                            pixels[idx].a = 0;
                            clearedPixels++;
                            modified = true;
                        }
                    }
                }
            }

            if (modified)
            {
                runtimeTex.SetPixels32(pixels);
                runtimeTex.Apply();

                if ((float)clearedPixels / totalPixels >= revealThreshold)
                {
                    RevealComplete();
                }
            }
        }

        /*
         * Fait flasher et pulser la case pour indiquer qu'elle doit être finie avant de passer à une autre
         */
        public void TriggerHighlight()
        {
            if (isRevealed || scratchLayerRenderer == null || !gameObject.activeInHierarchy)
            {
                return;
            }

            if (highlightRoutine != null)
            {
                StopCoroutine(highlightRoutine);
            }

            highlightRoutine = StartCoroutine(HighlightRoutine());
        }

        private IEnumerator HighlightRoutine()
        {
            float elapsed = 0f;

            while (elapsed < highlightDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / highlightDuration);
                float pulse = Mathf.Sin(t * Mathf.PI);

                scratchLayerRenderer.color = Color.Lerp(defaultScratchColor, highlightColor, pulse);
                scratchLayerRenderer.transform.localScale = Vector3.Lerp(
                    defaultScratchScale,
                    defaultScratchScale * highlightScaleMultiplier,
                    pulse
                );

                yield return null;
            }

            scratchLayerRenderer.color = defaultScratchColor;
            scratchLayerRenderer.transform.localScale = defaultScratchScale;
            highlightRoutine = null;
        }

        private void RevealComplete()
        {
            isRevealed = true;

            if (highlightRoutine != null)
            {
                StopCoroutine(highlightRoutine);
                highlightRoutine = null;
            }

            if (scratchLayerRenderer != null)
            {
                scratchLayerRenderer.color = defaultScratchColor;
                scratchLayerRenderer.transform.localScale = defaultScratchScale;
                scratchLayerRenderer.enabled = false;
            }

            if (cellCollider != null)
            {
                cellCollider.enabled = false;
            }

            if (controller != null)
            {
                controller.OnCellScratched(cellIndex);
            }
        }

        private void OnDestroy()
        {
            if (runtimeTex != null)
            {
                Destroy(runtimeTex);
            }
        }
    }
}