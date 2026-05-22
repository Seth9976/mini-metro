using System;
using System.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x02000067 RID: 103
	[AddComponentMenu("UI/Legacy/Text", 100)]
	[RequireComponent(typeof(CanvasRenderer))]
	public class Text : MaskableGraphic, ILayoutElement
	{
		// Token: 0x0600046A RID: 1130 RVA: 0x00013F88 File Offset: 0x00012188
		protected Text()
		{
			base.useLegacyMeshGeneration = false;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00013FBC File Offset: 0x000121BC
		public TextGenerator cachedTextGenerator
		{
			get
			{
				TextGenerator textGenerator;
				if ((textGenerator = this.m_TextCache) == null)
				{
					textGenerator = (this.m_TextCache = ((this.m_Text.Length != 0) ? new TextGenerator(this.m_Text.Length) : new TextGenerator()));
				}
				return textGenerator;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00014000 File Offset: 0x00012200
		public TextGenerator cachedTextGeneratorForLayout
		{
			get
			{
				TextGenerator textGenerator;
				if ((textGenerator = this.m_TextCacheForLayout) == null)
				{
					textGenerator = (this.m_TextCacheForLayout = new TextGenerator());
				}
				return textGenerator;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00014028 File Offset: 0x00012228
		public override Texture mainTexture
		{
			get
			{
				if (this.font != null && this.font.material != null && this.font.material.mainTexture != null)
				{
					return this.font.material.mainTexture;
				}
				if (this.m_Material != null)
				{
					return this.m_Material.mainTexture;
				}
				return base.mainTexture;
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000140A0 File Offset: 0x000122A0
		public void FontTextureChanged()
		{
			if (!this)
			{
				return;
			}
			if (this.m_DisableFontTextureRebuiltCallback)
			{
				return;
			}
			this.cachedTextGenerator.Invalidate();
			if (!this.IsActive())
			{
				return;
			}
			if (CanvasUpdateRegistry.IsRebuildingGraphics() || CanvasUpdateRegistry.IsRebuildingLayout())
			{
				this.UpdateGeometry();
				return;
			}
			this.SetAllDirty();
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x000140EE File Offset: 0x000122EE
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x000140FC File Offset: 0x000122FC
		public Font font
		{
			get
			{
				return this.m_FontData.font;
			}
			set
			{
				if (this.m_FontData.font == value)
				{
					return;
				}
				if (base.isActiveAndEnabled)
				{
					FontUpdateTracker.UntrackText(this);
				}
				this.m_FontData.font = value;
				if (base.isActiveAndEnabled)
				{
					FontUpdateTracker.TrackText(this);
				}
				this.SetAllDirty();
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0001414B File Offset: 0x0001234B
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00014154 File Offset: 0x00012354
		public virtual string text
		{
			get
			{
				return this.m_Text;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (this.m_Text != value)
					{
						this.m_Text = value;
						this.SetVerticesDirty();
						this.SetLayoutDirty();
					}
					return;
				}
				if (string.IsNullOrEmpty(this.m_Text))
				{
					return;
				}
				this.m_Text = "";
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x000141AA File Offset: 0x000123AA
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x000141B7 File Offset: 0x000123B7
		public bool supportRichText
		{
			get
			{
				return this.m_FontData.richText;
			}
			set
			{
				if (this.m_FontData.richText == value)
				{
					return;
				}
				this.m_FontData.richText = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x000141E0 File Offset: 0x000123E0
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x000141ED File Offset: 0x000123ED
		public bool resizeTextForBestFit
		{
			get
			{
				return this.m_FontData.bestFit;
			}
			set
			{
				if (this.m_FontData.bestFit == value)
				{
					return;
				}
				this.m_FontData.bestFit = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00014216 File Offset: 0x00012416
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00014223 File Offset: 0x00012423
		public int resizeTextMinSize
		{
			get
			{
				return this.m_FontData.minSize;
			}
			set
			{
				if (this.m_FontData.minSize == value)
				{
					return;
				}
				this.m_FontData.minSize = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0001424C File Offset: 0x0001244C
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00014259 File Offset: 0x00012459
		public int resizeTextMaxSize
		{
			get
			{
				return this.m_FontData.maxSize;
			}
			set
			{
				if (this.m_FontData.maxSize == value)
				{
					return;
				}
				this.m_FontData.maxSize = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00014282 File Offset: 0x00012482
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0001428F File Offset: 0x0001248F
		public TextAnchor alignment
		{
			get
			{
				return this.m_FontData.alignment;
			}
			set
			{
				if (this.m_FontData.alignment == value)
				{
					return;
				}
				this.m_FontData.alignment = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x000142B8 File Offset: 0x000124B8
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x000142C5 File Offset: 0x000124C5
		public bool alignByGeometry
		{
			get
			{
				return this.m_FontData.alignByGeometry;
			}
			set
			{
				if (this.m_FontData.alignByGeometry == value)
				{
					return;
				}
				this.m_FontData.alignByGeometry = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x000142E8 File Offset: 0x000124E8
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x000142F5 File Offset: 0x000124F5
		public int fontSize
		{
			get
			{
				return this.m_FontData.fontSize;
			}
			set
			{
				if (this.m_FontData.fontSize == value)
				{
					return;
				}
				this.m_FontData.fontSize = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0001431E File Offset: 0x0001251E
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0001432B File Offset: 0x0001252B
		public HorizontalWrapMode horizontalOverflow
		{
			get
			{
				return this.m_FontData.horizontalOverflow;
			}
			set
			{
				if (this.m_FontData.horizontalOverflow == value)
				{
					return;
				}
				this.m_FontData.horizontalOverflow = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00014354 File Offset: 0x00012554
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00014361 File Offset: 0x00012561
		public VerticalWrapMode verticalOverflow
		{
			get
			{
				return this.m_FontData.verticalOverflow;
			}
			set
			{
				if (this.m_FontData.verticalOverflow == value)
				{
					return;
				}
				this.m_FontData.verticalOverflow = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0001438A File Offset: 0x0001258A
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00014397 File Offset: 0x00012597
		public float lineSpacing
		{
			get
			{
				return this.m_FontData.lineSpacing;
			}
			set
			{
				if (this.m_FontData.lineSpacing == value)
				{
					return;
				}
				this.m_FontData.lineSpacing = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x000143C0 File Offset: 0x000125C0
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x000143CD File Offset: 0x000125CD
		public FontStyle fontStyle
		{
			get
			{
				return this.m_FontData.fontStyle;
			}
			set
			{
				if (this.m_FontData.fontStyle == value)
				{
					return;
				}
				this.m_FontData.fontStyle = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x000143F8 File Offset: 0x000125F8
		public float pixelsPerUnit
		{
			get
			{
				Canvas canvas = base.canvas;
				if (!canvas)
				{
					return 1f;
				}
				if (!this.font || this.font.dynamic)
				{
					return canvas.scaleFactor;
				}
				if (this.m_FontData.fontSize <= 0 || this.font.fontSize <= 0)
				{
					return 1f;
				}
				return (float)this.font.fontSize / (float)this.m_FontData.fontSize;
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00014476 File Offset: 0x00012676
		protected override void OnEnable()
		{
			base.OnEnable();
			this.cachedTextGenerator.Invalidate();
			FontUpdateTracker.TrackText(this);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001448F File Offset: 0x0001268F
		protected override void OnDisable()
		{
			FontUpdateTracker.UntrackText(this);
			base.OnDisable();
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001449D File Offset: 0x0001269D
		protected override void UpdateGeometry()
		{
			if (this.font != null)
			{
				base.UpdateGeometry();
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x000144B3 File Offset: 0x000126B3
		internal void AssignDefaultFont()
		{
			this.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000144C5 File Offset: 0x000126C5
		internal void AssignDefaultFontIfNecessary()
		{
			if (this.font == null)
			{
				this.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000144E8 File Offset: 0x000126E8
		public TextGenerationSettings GetGenerationSettings(Vector2 extents)
		{
			TextGenerationSettings textGenerationSettings = default(TextGenerationSettings);
			textGenerationSettings.generationExtents = extents;
			if (this.font != null && this.font.dynamic)
			{
				textGenerationSettings.fontSize = this.m_FontData.fontSize;
				textGenerationSettings.resizeTextMinSize = this.m_FontData.minSize;
				textGenerationSettings.resizeTextMaxSize = this.m_FontData.maxSize;
			}
			textGenerationSettings.textAnchor = this.m_FontData.alignment;
			textGenerationSettings.alignByGeometry = this.m_FontData.alignByGeometry;
			textGenerationSettings.scaleFactor = this.pixelsPerUnit;
			textGenerationSettings.color = this.color;
			textGenerationSettings.font = this.font;
			textGenerationSettings.pivot = base.rectTransform.pivot;
			textGenerationSettings.richText = this.m_FontData.richText;
			textGenerationSettings.lineSpacing = this.m_FontData.lineSpacing;
			textGenerationSettings.fontStyle = this.m_FontData.fontStyle;
			textGenerationSettings.resizeTextForBestFit = this.m_FontData.bestFit;
			textGenerationSettings.updateBounds = false;
			textGenerationSettings.horizontalOverflow = this.m_FontData.horizontalOverflow;
			textGenerationSettings.verticalOverflow = this.m_FontData.verticalOverflow;
			return textGenerationSettings;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00014628 File Offset: 0x00012828
		public static Vector2 GetTextAnchorPivot(TextAnchor anchor)
		{
			switch (anchor)
			{
			case TextAnchor.UpperLeft:
				return new Vector2(0f, 1f);
			case TextAnchor.UpperCenter:
				return new Vector2(0.5f, 1f);
			case TextAnchor.UpperRight:
				return new Vector2(1f, 1f);
			case TextAnchor.MiddleLeft:
				return new Vector2(0f, 0.5f);
			case TextAnchor.MiddleCenter:
				return new Vector2(0.5f, 0.5f);
			case TextAnchor.MiddleRight:
				return new Vector2(1f, 0.5f);
			case TextAnchor.LowerLeft:
				return new Vector2(0f, 0f);
			case TextAnchor.LowerCenter:
				return new Vector2(0.5f, 0f);
			case TextAnchor.LowerRight:
				return new Vector2(1f, 0f);
			default:
				return Vector2.zero;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x000146FC File Offset: 0x000128FC
		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			if (this.font == null)
			{
				return;
			}
			this.m_DisableFontTextureRebuiltCallback = true;
			Vector2 size = base.rectTransform.rect.size;
			TextGenerationSettings generationSettings = this.GetGenerationSettings(size);
			this.cachedTextGenerator.PopulateWithErrors(this.text, generationSettings, base.gameObject);
			IList<UIVertex> verts = this.cachedTextGenerator.verts;
			float num = 1f / this.pixelsPerUnit;
			int count = verts.Count;
			if (count <= 0)
			{
				toFill.Clear();
				return;
			}
			Vector2 vector = new Vector2(verts[0].position.x, verts[0].position.y) * num;
			vector = base.PixelAdjustPoint(vector) - vector;
			toFill.Clear();
			if (vector != Vector2.zero)
			{
				for (int i = 0; i < count; i++)
				{
					int num2 = i & 3;
					this.m_TempVerts[num2] = verts[i];
					UIVertex[] tempVerts = this.m_TempVerts;
					int num3 = num2;
					tempVerts[num3].position = tempVerts[num3].position * num;
					UIVertex[] tempVerts2 = this.m_TempVerts;
					int num4 = num2;
					tempVerts2[num4].position.x = tempVerts2[num4].position.x + vector.x;
					UIVertex[] tempVerts3 = this.m_TempVerts;
					int num5 = num2;
					tempVerts3[num5].position.y = tempVerts3[num5].position.y + vector.y;
					if (num2 == 3)
					{
						toFill.AddUIVertexQuad(this.m_TempVerts);
					}
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					int num6 = j & 3;
					this.m_TempVerts[num6] = verts[j];
					UIVertex[] tempVerts4 = this.m_TempVerts;
					int num7 = num6;
					tempVerts4[num7].position = tempVerts4[num7].position * num;
					if (num6 == 3)
					{
						toFill.AddUIVertexQuad(this.m_TempVerts);
					}
				}
			}
			this.m_DisableFontTextureRebuiltCallback = false;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00007D8E File Offset: 0x00005F8E
		public virtual float minWidth
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x000148EC File Offset: 0x00012AEC
		public virtual float preferredWidth
		{
			get
			{
				TextGenerationSettings generationSettings = this.GetGenerationSettings(Vector2.zero);
				return this.cachedTextGeneratorForLayout.GetPreferredWidth(this.m_Text, generationSettings) / this.pixelsPerUnit;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00007E02 File Offset: 0x00006002
		public virtual float flexibleWidth
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00007D8E File Offset: 0x00005F8E
		public virtual float minHeight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00014920 File Offset: 0x00012B20
		public virtual float preferredHeight
		{
			get
			{
				TextGenerationSettings generationSettings = this.GetGenerationSettings(new Vector2(base.GetPixelAdjustedRect().size.x, 0f));
				return this.cachedTextGeneratorForLayout.GetPreferredHeight(this.m_Text, generationSettings) / this.pixelsPerUnit;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00007E02 File Offset: 0x00006002
		public virtual float flexibleHeight
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00007E76 File Offset: 0x00006076
		public virtual int layoutPriority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0400021A RID: 538
		[SerializeField]
		private FontData m_FontData = FontData.defaultFontData;

		// Token: 0x0400021B RID: 539
		[SerializeField]
		[TextArea(3, 10)]
		protected string m_Text = string.Empty;

		// Token: 0x0400021C RID: 540
		private TextGenerator m_TextCache;

		// Token: 0x0400021D RID: 541
		private TextGenerator m_TextCacheForLayout;

		// Token: 0x0400021E RID: 542
		protected static Material s_DefaultText;

		// Token: 0x0400021F RID: 543
		[NonSerialized]
		protected bool m_DisableFontTextureRebuiltCallback;

		// Token: 0x04000220 RID: 544
		private readonly UIVertex[] m_TempVerts = new UIVertex[4];
	}
}
