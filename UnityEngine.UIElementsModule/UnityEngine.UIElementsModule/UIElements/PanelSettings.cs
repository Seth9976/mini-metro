using System;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x0200021B RID: 539
	[HelpURL("UIE-Runtime-Panel-Settings")]
	public class PanelSettings : ScriptableObject
	{
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0003614C File Offset: 0x0003434C
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x00036164 File Offset: 0x00034364
		public ThemeStyleSheet themeStyleSheet
		{
			get
			{
				return this.themeUss;
			}
			set
			{
				this.themeUss = value;
				this.ApplyThemeStyleSheet(null);
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x00036176 File Offset: 0x00034376
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x0003617E File Offset: 0x0003437E
		public RenderTexture targetTexture
		{
			get
			{
				return this.m_TargetTexture;
			}
			set
			{
				this.m_TargetTexture = value;
				this.m_PanelAccess.SetTargetTexture();
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00036194 File Offset: 0x00034394
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x0003619C File Offset: 0x0003439C
		public PanelScaleMode scaleMode
		{
			get
			{
				return this.m_ScaleMode;
			}
			set
			{
				this.m_ScaleMode = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x000361A8 File Offset: 0x000343A8
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x000361C0 File Offset: 0x000343C0
		public float referenceSpritePixelsPerUnit
		{
			get
			{
				return this.m_ReferenceSpritePixelsPerUnit;
			}
			set
			{
				this.m_ReferenceSpritePixelsPerUnit = value;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x000361CA File Offset: 0x000343CA
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x000361D2 File Offset: 0x000343D2
		public float scale
		{
			get
			{
				return this.m_Scale;
			}
			set
			{
				this.m_Scale = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x000361DB File Offset: 0x000343DB
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x000361E3 File Offset: 0x000343E3
		public float referenceDpi
		{
			get
			{
				return this.m_ReferenceDpi;
			}
			set
			{
				this.m_ReferenceDpi = ((value >= 1f) ? value : 96f);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x000361FB File Offset: 0x000343FB
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x00036203 File Offset: 0x00034403
		public float fallbackDpi
		{
			get
			{
				return this.m_FallbackDpi;
			}
			set
			{
				this.m_FallbackDpi = ((value >= 1f) ? value : 96f);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0003621B File Offset: 0x0003441B
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x00036223 File Offset: 0x00034423
		public Vector2Int referenceResolution
		{
			get
			{
				return this.m_ReferenceResolution;
			}
			set
			{
				this.m_ReferenceResolution = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0003622C File Offset: 0x0003442C
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x00036234 File Offset: 0x00034434
		public PanelScreenMatchMode screenMatchMode
		{
			get
			{
				return this.m_ScreenMatchMode;
			}
			set
			{
				this.m_ScreenMatchMode = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0003623D File Offset: 0x0003443D
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00036245 File Offset: 0x00034445
		public float match
		{
			get
			{
				return this.m_Match;
			}
			set
			{
				this.m_Match = value;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0003624E File Offset: 0x0003444E
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x00036256 File Offset: 0x00034456
		public float sortingOrder
		{
			get
			{
				return this.m_SortingOrder;
			}
			set
			{
				this.m_SortingOrder = value;
				this.ApplySortingOrder();
			}
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00036267 File Offset: 0x00034467
		internal void ApplySortingOrder()
		{
			this.m_PanelAccess.SetSortingPriority();
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x00036276 File Offset: 0x00034476
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x0003627E File Offset: 0x0003447E
		public int targetDisplay
		{
			get
			{
				return this.m_TargetDisplay;
			}
			set
			{
				this.m_TargetDisplay = value;
				this.m_PanelAccess.SetTargetDisplay();
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00036294 File Offset: 0x00034494
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x0003629C File Offset: 0x0003449C
		public bool clearDepthStencil
		{
			get
			{
				return this.m_ClearDepthStencil;
			}
			set
			{
				this.m_ClearDepthStencil = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x000362A5 File Offset: 0x000344A5
		public float depthClearValue
		{
			get
			{
				return 0.99f;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x000362AC File Offset: 0x000344AC
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x000362B4 File Offset: 0x000344B4
		public bool clearColor
		{
			get
			{
				return this.m_ClearColor;
			}
			set
			{
				this.m_ClearColor = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x000362BD File Offset: 0x000344BD
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x000362C5 File Offset: 0x000344C5
		public Color colorClearValue
		{
			get
			{
				return this.m_ColorClearValue;
			}
			set
			{
				this.m_ColorClearValue = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x000362CE File Offset: 0x000344CE
		internal BaseRuntimePanel panel
		{
			get
			{
				return this.m_PanelAccess.panel;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x000362DB File Offset: 0x000344DB
		internal bool isInitialized
		{
			get
			{
				PanelSettings.RuntimePanelAccess panelAccess = this.m_PanelAccess;
				return panelAccess != null && panelAccess.isInitialized;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x000362EF File Offset: 0x000344EF
		internal VisualElement visualTree
		{
			get
			{
				return this.m_PanelAccess.panel.visualTree;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x00036301 File Offset: 0x00034501
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x00036309 File Offset: 0x00034509
		public DynamicAtlasSettings dynamicAtlasSettings
		{
			get
			{
				return this.m_DynamicAtlasSettings;
			}
			set
			{
				this.m_DynamicAtlasSettings = value;
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00036314 File Offset: 0x00034514
		private PanelSettings()
		{
			this.m_PanelAccess = new PanelSettings.RuntimePanelAccess(this);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00002F4A File Offset: 0x0000114A
		private void Reset()
		{
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x000363C0 File Offset: 0x000345C0
		private void OnEnable()
		{
			bool flag = this.themeUss == null;
			if (flag)
			{
				Debug.LogWarning("No Theme Style Sheet set to PanelSettings " + base.name + ", UI will not render properly", this);
			}
			this.UpdateScreenDPI();
			this.InitializeShaders();
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0003640C File Offset: 0x0003460C
		private void OnDisable()
		{
			this.m_PanelAccess.DisposePanel();
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0003640C File Offset: 0x0003460C
		internal void DisposePanel()
		{
			this.m_PanelAccess.DisposePanel();
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0003641B File Offset: 0x0003461B
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x00036423 File Offset: 0x00034623
		private float ScreenDPI { get; set; }

		// Token: 0x06000D84 RID: 3460 RVA: 0x0003642C File Offset: 0x0003462C
		internal void UpdateScreenDPI()
		{
			this.ScreenDPI = Screen.dpi;
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0003643C File Offset: 0x0003463C
		private void ApplyThemeStyleSheet(VisualElement root = null)
		{
			bool flag = !this.m_PanelAccess.isInitialized;
			if (!flag)
			{
				bool flag2 = root == null;
				if (flag2)
				{
					root = this.visualTree;
				}
				bool flag3 = this.m_OldThemeUss != this.themeUss && this.m_OldThemeUss != null;
				if (flag3)
				{
					if (root != null)
					{
						root.styleSheets.Remove(this.m_OldThemeUss);
					}
				}
				bool flag4 = this.themeUss != null;
				if (flag4)
				{
					this.themeUss.isDefaultStyleSheet = true;
					if (root != null)
					{
						root.styleSheets.Add(this.themeUss);
					}
				}
				this.m_OldThemeUss = this.themeUss;
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00036500 File Offset: 0x00034700
		private void InitializeShaders()
		{
			bool flag = this.m_AtlasBlitShader == null;
			if (flag)
			{
				this.m_AtlasBlitShader = Shader.Find(Shaders.k_AtlasBlit);
			}
			bool flag2 = this.m_RuntimeShader == null;
			if (flag2)
			{
				this.m_RuntimeShader = Shader.Find(Shaders.k_Runtime);
			}
			bool flag3 = this.m_RuntimeWorldShader == null;
			if (flag3)
			{
				this.m_RuntimeWorldShader = Shader.Find(Shaders.k_RuntimeWorld);
			}
			this.m_PanelAccess.SetTargetTexture();
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00036580 File Offset: 0x00034780
		internal void ApplyPanelSettings()
		{
			Rect targetRect = this.m_TargetRect;
			float resolvedScale = this.m_ResolvedScale;
			this.UpdateScreenDPI();
			this.m_TargetRect = this.GetDisplayRect();
			this.m_ResolvedScale = this.ResolveScale(this.m_TargetRect, this.ScreenDPI);
			bool flag = this.visualTree.style.width.value == 0f || this.m_ResolvedScale != resolvedScale || this.m_TargetRect.width != targetRect.width || this.m_TargetRect.height != targetRect.height;
			if (flag)
			{
				this.panel.scale = ((this.m_ResolvedScale == 0f) ? 0f : (1f / this.m_ResolvedScale));
				this.visualTree.style.left = 0f;
				this.visualTree.style.top = 0f;
				this.visualTree.style.width = this.m_TargetRect.width * this.m_ResolvedScale;
				this.visualTree.style.height = this.m_TargetRect.height * this.m_ResolvedScale;
			}
			this.panel.targetTexture = this.targetTexture;
			this.panel.targetDisplay = this.targetDisplay;
			this.panel.drawToCameras = false;
			this.panel.clearSettings = new PanelClearSettings
			{
				clearColor = this.m_ClearColor,
				clearDepthStencil = this.m_ClearDepthStencil,
				color = this.m_ColorClearValue
			};
			this.panel.referenceSpritePixelsPerUnit = this.referenceSpritePixelsPerUnit;
			DynamicAtlas dynamicAtlas = this.panel.atlas as DynamicAtlas;
			bool flag2 = dynamicAtlas != null;
			if (flag2)
			{
				dynamicAtlas.minAtlasSize = this.dynamicAtlasSettings.minAtlasSize;
				dynamicAtlas.maxAtlasSize = this.dynamicAtlasSettings.maxAtlasSize;
				dynamicAtlas.maxSubTextureSize = this.dynamicAtlasSettings.maxSubTextureSize;
				dynamicAtlas.activeFilters = this.dynamicAtlasSettings.activeFilters;
				dynamicAtlas.customFilter = this.dynamicAtlasSettings.customFilter;
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x000367D9 File Offset: 0x000349D9
		public void SetScreenToPanelSpaceFunction(Func<Vector2, Vector2> screentoPanelSpaceFunction)
		{
			this.m_AssignedScreenToPanel = screentoPanelSpaceFunction;
			this.panel.screenToPanelSpace = this.m_AssignedScreenToPanel;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000367F8 File Offset: 0x000349F8
		internal float ResolveScale(Rect targetRect, float screenDpi)
		{
			float num = 1f;
			switch (this.scaleMode)
			{
			case PanelScaleMode.ConstantPhysicalSize:
			{
				float num2 = ((screenDpi == 0f) ? this.fallbackDpi : screenDpi);
				bool flag = num2 != 0f;
				if (flag)
				{
					num = this.referenceDpi / num2;
				}
				break;
			}
			case PanelScaleMode.ScaleWithScreenSize:
			{
				bool flag2 = this.referenceResolution.x * this.referenceResolution.y != 0;
				if (flag2)
				{
					Vector2 vector = this.referenceResolution;
					Vector2 vector2 = new Vector2(targetRect.width / vector.x, targetRect.height / vector.y);
					PanelScreenMatchMode screenMatchMode = this.screenMatchMode;
					PanelScreenMatchMode panelScreenMatchMode = screenMatchMode;
					float num4;
					if (panelScreenMatchMode != PanelScreenMatchMode.Shrink)
					{
						if (panelScreenMatchMode != PanelScreenMatchMode.Expand)
						{
							float num3 = Mathf.Clamp01(this.match);
							num4 = Mathf.Lerp(vector2.x, vector2.y, num3);
						}
						else
						{
							num4 = Mathf.Min(vector2.x, vector2.y);
						}
					}
					else
					{
						num4 = Mathf.Max(vector2.x, vector2.y);
					}
					bool flag3 = num4 != 0f;
					if (flag3)
					{
						num = 1f / num4;
					}
				}
				break;
			}
			}
			bool flag4 = this.scale > 0f;
			if (flag4)
			{
				num /= this.scale;
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00036984 File Offset: 0x00034B84
		internal Rect GetDisplayRect()
		{
			bool flag = this.m_TargetTexture != null;
			Rect rect;
			if (flag)
			{
				rect = new Rect(0f, 0f, (float)this.m_TargetTexture.width, (float)this.m_TargetTexture.height);
			}
			else
			{
				rect = new Rect(0f, 0f, (float)BaseRuntimePanel.getScreenRenderingWidth(this.targetDisplay), (float)BaseRuntimePanel.getScreenRenderingHeight(this.targetDisplay));
			}
			return rect;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x000369F8 File Offset: 0x00034BF8
		internal void AttachAndInsertUIDocumentToVisualTree(UIDocument uiDocument)
		{
			bool flag = this.m_AttachedUIDocumentsList == null;
			if (flag)
			{
				this.m_AttachedUIDocumentsList = new UIDocumentList();
			}
			else
			{
				this.m_AttachedUIDocumentsList.RemoveFromListAndFromVisualTree(uiDocument);
			}
			this.m_AttachedUIDocumentsList.AddToListAndToVisualTree(uiDocument, this.visualTree, 0);
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00036A48 File Offset: 0x00034C48
		internal void DetachUIDocument(UIDocument uiDocument)
		{
			bool flag = this.m_AttachedUIDocumentsList == null;
			if (!flag)
			{
				this.m_AttachedUIDocumentsList.RemoveFromListAndFromVisualTree(uiDocument);
				bool flag2 = this.m_AttachedUIDocumentsList.m_AttachedUIDocuments.Count == 0;
				if (flag2)
				{
					this.m_PanelAccess.MarkPotentiallyEmpty();
				}
			}
		}

		// Token: 0x0400069A RID: 1690
		private const int k_DefaultSortingOrder = 0;

		// Token: 0x0400069B RID: 1691
		private const float k_DefaultScaleValue = 1f;

		// Token: 0x0400069C RID: 1692
		internal const string k_DefaultStyleSheetPath = "Packages/com.unity.ui/PackageResources/StyleSheets/Generated/Default.tss.asset";

		// Token: 0x0400069D RID: 1693
		[SerializeField]
		private ThemeStyleSheet themeUss;

		// Token: 0x0400069E RID: 1694
		[SerializeField]
		private RenderTexture m_TargetTexture;

		// Token: 0x0400069F RID: 1695
		[SerializeField]
		private PanelScaleMode m_ScaleMode = PanelScaleMode.ConstantPhysicalSize;

		// Token: 0x040006A0 RID: 1696
		[SerializeField]
		private float m_ReferenceSpritePixelsPerUnit = 100f;

		// Token: 0x040006A1 RID: 1697
		[SerializeField]
		private float m_Scale = 1f;

		// Token: 0x040006A2 RID: 1698
		private const float DefaultDpi = 96f;

		// Token: 0x040006A3 RID: 1699
		[SerializeField]
		private float m_ReferenceDpi = 96f;

		// Token: 0x040006A4 RID: 1700
		[SerializeField]
		private float m_FallbackDpi = 96f;

		// Token: 0x040006A5 RID: 1701
		[SerializeField]
		private Vector2Int m_ReferenceResolution = new Vector2Int(1200, 800);

		// Token: 0x040006A6 RID: 1702
		[SerializeField]
		private PanelScreenMatchMode m_ScreenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;

		// Token: 0x040006A7 RID: 1703
		[Range(0f, 1f)]
		[SerializeField]
		private float m_Match = 0f;

		// Token: 0x040006A8 RID: 1704
		[SerializeField]
		private float m_SortingOrder = 0f;

		// Token: 0x040006A9 RID: 1705
		[SerializeField]
		private int m_TargetDisplay = 0;

		// Token: 0x040006AA RID: 1706
		[SerializeField]
		private bool m_ClearDepthStencil = true;

		// Token: 0x040006AB RID: 1707
		[SerializeField]
		private bool m_ClearColor;

		// Token: 0x040006AC RID: 1708
		[SerializeField]
		private Color m_ColorClearValue = Color.clear;

		// Token: 0x040006AD RID: 1709
		private PanelSettings.RuntimePanelAccess m_PanelAccess;

		// Token: 0x040006AE RID: 1710
		internal UIDocumentList m_AttachedUIDocumentsList;

		// Token: 0x040006AF RID: 1711
		[HideInInspector]
		[SerializeField]
		private DynamicAtlasSettings m_DynamicAtlasSettings = DynamicAtlasSettings.defaults;

		// Token: 0x040006B0 RID: 1712
		[SerializeField]
		[HideInInspector]
		private Shader m_AtlasBlitShader;

		// Token: 0x040006B1 RID: 1713
		[SerializeField]
		[HideInInspector]
		private Shader m_RuntimeShader;

		// Token: 0x040006B2 RID: 1714
		[HideInInspector]
		[SerializeField]
		private Shader m_RuntimeWorldShader;

		// Token: 0x040006B3 RID: 1715
		[SerializeField]
		public PanelTextSettings textSettings;

		// Token: 0x040006B4 RID: 1716
		private Rect m_TargetRect;

		// Token: 0x040006B5 RID: 1717
		private float m_ResolvedScale;

		// Token: 0x040006B6 RID: 1718
		private StyleSheet m_OldThemeUss;

		// Token: 0x040006B8 RID: 1720
		private Func<Vector2, Vector2> m_AssignedScreenToPanel;

		// Token: 0x0200021C RID: 540
		private class RuntimePanelAccess
		{
			// Token: 0x06000D8D RID: 3469 RVA: 0x00036A96 File Offset: 0x00034C96
			internal RuntimePanelAccess(PanelSettings settings)
			{
				this.m_Settings = settings;
			}

			// Token: 0x170002C6 RID: 710
			// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00036AA7 File Offset: 0x00034CA7
			internal bool isInitialized
			{
				get
				{
					return this.m_RuntimePanel != null;
				}
			}

			// Token: 0x170002C7 RID: 711
			// (get) Token: 0x06000D8F RID: 3471 RVA: 0x00036AB4 File Offset: 0x00034CB4
			internal BaseRuntimePanel panel
			{
				get
				{
					bool flag = this.m_RuntimePanel == null;
					if (flag)
					{
						this.m_RuntimePanel = this.CreateRelatedRuntimePanel();
						this.m_RuntimePanel.sortingPriority = this.m_Settings.m_SortingOrder;
						this.m_RuntimePanel.targetDisplay = this.m_Settings.m_TargetDisplay;
						VisualElement visualTree = this.m_RuntimePanel.visualTree;
						visualTree.name = this.m_Settings.name;
						this.m_Settings.ApplyThemeStyleSheet(visualTree);
						bool flag2 = this.m_Settings.m_TargetTexture != null;
						if (flag2)
						{
							this.m_RuntimePanel.targetTexture = this.m_Settings.m_TargetTexture;
						}
						bool flag3 = this.m_Settings.m_AssignedScreenToPanel != null;
						if (flag3)
						{
							this.m_Settings.SetScreenToPanelSpaceFunction(this.m_Settings.m_AssignedScreenToPanel);
						}
					}
					return this.m_RuntimePanel;
				}
			}

			// Token: 0x06000D90 RID: 3472 RVA: 0x00036BA0 File Offset: 0x00034DA0
			internal void DisposePanel()
			{
				bool flag = this.m_RuntimePanel != null;
				if (flag)
				{
					this.DisposeRelatedPanel();
					this.m_RuntimePanel = null;
				}
			}

			// Token: 0x06000D91 RID: 3473 RVA: 0x00036BCC File Offset: 0x00034DCC
			internal void SetTargetTexture()
			{
				bool flag = this.m_RuntimePanel != null;
				if (flag)
				{
					this.m_RuntimePanel.targetTexture = this.m_Settings.targetTexture;
				}
			}

			// Token: 0x06000D92 RID: 3474 RVA: 0x00036C00 File Offset: 0x00034E00
			internal void SetSortingPriority()
			{
				bool flag = this.m_RuntimePanel != null;
				if (flag)
				{
					this.m_RuntimePanel.sortingPriority = this.m_Settings.m_SortingOrder;
				}
			}

			// Token: 0x06000D93 RID: 3475 RVA: 0x00036C34 File Offset: 0x00034E34
			internal void SetTargetDisplay()
			{
				bool flag = this.m_RuntimePanel != null;
				if (flag)
				{
					this.m_RuntimePanel.targetDisplay = this.m_Settings.m_TargetDisplay;
				}
			}

			// Token: 0x06000D94 RID: 3476 RVA: 0x00036C68 File Offset: 0x00034E68
			private BaseRuntimePanel CreateRelatedRuntimePanel()
			{
				return (RuntimePanel)UIElementsRuntimeUtility.FindOrCreateRuntimePanel(this.m_Settings, new UIElementsRuntimeUtility.CreateRuntimePanelDelegate(RuntimePanel.Create));
			}

			// Token: 0x06000D95 RID: 3477 RVA: 0x00036C98 File Offset: 0x00034E98
			private void DisposeRelatedPanel()
			{
				UIElementsRuntimeUtility.DisposeRuntimePanel(this.m_Settings);
			}

			// Token: 0x06000D96 RID: 3478 RVA: 0x00036CA7 File Offset: 0x00034EA7
			internal void MarkPotentiallyEmpty()
			{
				UIElementsRuntimeUtility.MarkPotentiallyEmpty(this.m_Settings);
			}

			// Token: 0x040006B9 RID: 1721
			private readonly PanelSettings m_Settings;

			// Token: 0x040006BA RID: 1722
			private BaseRuntimePanel m_RuntimePanel;
		}
	}
}
