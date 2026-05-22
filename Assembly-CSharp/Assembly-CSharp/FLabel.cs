using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class FLabel : FFacetElementNode
{
	// Token: 0x0600015E RID: 350 RVA: 0x00009357 File Offset: 0x00007557
	public FLabel(FFont font, string text, TextDirection direction, int partitionId, int layer = 0, FNode transform = null)
		: this(font, text, FLabel._defaultTextParams, direction, partitionId, layer, transform)
	{
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00009370 File Offset: 0x00007570
	public FLabel(FFont font, string text, FTextParams textParams, TextDirection direction, int partitionId, int layer = 0, FNode transform = null)
	{
		this._text = text;
		this._direction = direction;
		this._font = font;
		this._textParams = textParams;
		if (this._font != null)
		{
			base.Init(partitionId, new FFacetRenderContext(FFacetType.Quad, FShader.defaultShader, this._font.element.atlas, layer, -1, transform), this._font.element, 0);
			this.CreateTextQuads();
			return;
		}
		this._partitionId = partitionId;
		this._context = new FFacetRenderContext(FFacetType.Quad, FShader.defaultShader, null, layer, -1, transform);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00009438 File Offset: 0x00007638
	public virtual void CreateTextQuads()
	{
		this._doesTextNeedUpdate = false;
		int facetCount = this._facetCount;
		this._letterQuadLines = this._font.GetQuadInfoForText(this._text, this._textParams, this._direction);
		this._facetCount = 0;
		int num = this._letterQuadLines.Length;
		for (int i = 0; i < num; i++)
		{
			this._facetCount += this._letterQuadLines[i].letterCount;
		}
		if (this._isOnStage && this._facetCount - facetCount != 0)
		{
			this._stage.HandleFacetsChanged(this._partitionId, this._context);
		}
		this.UpdateLocalPosition();
	}

	// Token: 0x06000161 RID: 353 RVA: 0x000094E0 File Offset: 0x000076E0
	public void UpdateLocalPosition()
	{
		this._doesLocalPositionNeedUpdate = false;
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		int num5 = this._letterQuadLines.Length;
		for (int i = 0; i < num5; i++)
		{
			FLetterQuadLine fletterQuadLine = this._letterQuadLines[i];
			num = Math.Min(fletterQuadLine.bounds.yMin, num);
			num2 = Math.Max(fletterQuadLine.bounds.yMax, num2);
		}
		float num6 = -(num + (num2 - num) * this._anchorY);
		for (int j = 0; j < num5; j++)
		{
			FLetterQuadLine fletterQuadLine2 = this._letterQuadLines[j];
			float num7 = -fletterQuadLine2.bounds.width * this._anchorX;
			num3 = Math.Min(num7, num3);
			num4 = Math.Max(num7 + fletterQuadLine2.bounds.width, num4);
			int letterCount = fletterQuadLine2.letterCount;
			for (int k = 0; k < letterCount; k++)
			{
				fletterQuadLine2.quads[k].CalculateVectors(num7, num6);
			}
		}
		this._textRect.x = num3;
		this._textRect.y = num + num6;
		this._textRect.width = num4 - num3;
		this._textRect.height = num2 - num;
		this._isMeshDirty = true;
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00009632 File Offset: 0x00007832
	public override void ReserveFacets()
	{
		if (base.IsPartitionRebuilding)
		{
			base.UpdateFacets();
		}
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00009644 File Offset: 0x00007844
	public override void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		if (!this._needsRedraw)
		{
			return;
		}
		this._needsRedraw = false;
		bool isMatrixDirty = this._isMatrixDirty;
		bool flag = this._isAlphaDirty || shouldUpdateAlpha;
		this.UpdateDepthMatrixAlpha(shouldForceDirty, shouldUpdateDepth, shouldUpdateAlpha);
		if (this._context.transform == null)
		{
			this._isMeshDirty = this._isMeshDirty || isMatrixDirty || shouldForceDirty || base.IsPartitionRebuilding;
		}
		else
		{
			this._isMeshDirty = base.IsPartitionRebuilding;
		}
		if (flag || (shouldForceDirty && this._context.transform == null))
		{
			this._isMeshDirty = true;
			this._alphaColor = this._color.CloneWithMultipliedAlpha(this._concatenatedAlpha);
		}
		if (this._doesLocalPositionNeedUpdate)
		{
			this.UpdateLocalPosition();
		}
		if (this._isMeshDirty)
		{
			this.PopulateRenderLayer();
		}
	}

	// Token: 0x06000164 RID: 356 RVA: 0x000096FC File Offset: 0x000078FC
	public void PopulateRenderLayer()
	{
		if (this._isOnStage && this._firstFacetIndex != -1)
		{
			this._isMeshDirty = false;
			Vector3[] vertices = this._renderLayer.vertices;
			Vector2[] uvs = this._renderLayer.uvs;
			Color32[] colors = this._renderLayer.colors;
			int num = this._firstFacetIndex * 4;
			int num2 = num + 1;
			int num3 = num + 2;
			int num4 = num + 3;
			Vector3 vector = new Vector3(0f, 0f, 0f);
			Vector2 vector2 = new Vector2(1f / this._font.element.atlas.textureSize.x, 1f / this._font.element.atlas.textureSize.y);
			FMatrix fmatrix;
			if (this._context.transform == null)
			{
				fmatrix = this._concatenatedMatrix;
			}
			else
			{
				fmatrix = this._matrix;
			}
			int num5 = this._letterQuadLines.Length;
			for (int i = 0; i < num5; i++)
			{
				FLetterQuad[] quads = this._letterQuadLines[i].quads;
				int letterCount = this._letterQuadLines[i].letterCount;
				for (int j = 0; j < letterCount; j++)
				{
					FLetterQuad fletterQuad = quads[j];
					FCharInfo charInfo = fletterQuad.charInfo;
					fmatrix.ApplyVector3FromLocalVector2(ref vertices[num], fletterQuad.topLeft + new Vector2(-1f, 1f), 0f);
					fmatrix.ApplyVector3FromLocalVector2(ref vertices[num2], fletterQuad.topRight + new Vector2(1f, 1f), 0f);
					fmatrix.ApplyVector3FromLocalVector2(ref vertices[num3], fletterQuad.bottomRight + new Vector2(1f, -1f), 0f);
					fmatrix.ApplyVector3FromLocalVector2(ref vertices[num4], fletterQuad.bottomLeft + new Vector2(-1f, -1f), 0f);
					if (j == 0 && this._alignToPixel && this._context.transform != null)
					{
						vector.x = Mathf.Round(vertices[num].x * Futile.displayScale) * Futile.displayScaleInverse - vertices[num].x;
						vector.y = Mathf.Round(vertices[num].y * Futile.displayScale) * Futile.displayScaleInverse - vertices[num].y;
					}
					vertices[num] += vector;
					vertices[num2] += vector;
					vertices[num3] += vector;
					vertices[num4] += vector;
					uvs[num] = charInfo.uvTopLeft + new Vector2(-vector2.x, vector2.y);
					uvs[num2] = charInfo.uvTopRight + new Vector2(vector2.x, vector2.y);
					uvs[num3] = charInfo.uvBottomRight + new Vector2(vector2.x, -vector2.y);
					uvs[num4] = charInfo.uvBottomLeft + new Vector2(-vector2.x, -vector2.y);
					colors[num] = this._alphaColor;
					colors[num2] = this._alphaColor;
					colors[num3] = this._alphaColor;
					colors[num4] = this._alphaColor;
					num += 4;
					num2 += 4;
					num3 += 4;
					num4 += 4;
				}
			}
			this._renderLayer.HandleVertsChange();
		}
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00009AE9 File Offset: 0x00007CE9
	public override string ToString()
	{
		return string.Format("[FLabel Text={0}]", this._text);
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000166 RID: 358 RVA: 0x00009AFB File Offset: 0x00007CFB
	// (set) Token: 0x06000167 RID: 359 RVA: 0x00009B2B File Offset: 0x00007D2B
	public FLabelAlignment alignment
	{
		get
		{
			if (this._anchorX == 0.5f)
			{
				return FLabelAlignment.Center;
			}
			if (this._anchorX == 0f)
			{
				return FLabelAlignment.Left;
			}
			if (this._anchorX == 1f)
			{
				return FLabelAlignment.Right;
			}
			return FLabelAlignment.Custom;
		}
		set
		{
			if (value == FLabelAlignment.Center)
			{
				this.anchorX = 0.5f;
				return;
			}
			if (value == FLabelAlignment.Left)
			{
				this.anchorX = 0f;
				return;
			}
			if (value == FLabelAlignment.Right)
			{
				this.anchorX = 1f;
			}
		}
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00009B5B File Offset: 0x00007D5B
	public virtual string GetText()
	{
		return this._text;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00009B63 File Offset: 0x00007D63
	public virtual void SetText(LocalizedString text)
	{
		this.SetText(text.localString, text.locale.TextDirection);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00009B7C File Offset: 0x00007D7C
	public virtual void SetText(string text, TextDirection direction)
	{
		if (this._text != text && this._font != null)
		{
			this._font.HandleLabelChanged(this);
		}
		if (this._text != text || this._direction != direction || this._letterQuadLines == null)
		{
			this._text = text;
			this._direction = direction;
			this._doesTextNeedUpdate = true;
			this.NeedsRedraw = true;
			this.CreateTextQuads();
		}
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00009BEC File Offset: 0x00007DEC
	public virtual TextDirection GetDirection()
	{
		return this._direction;
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x0600016C RID: 364 RVA: 0x00009BF4 File Offset: 0x00007DF4
	// (set) Token: 0x0600016D RID: 365 RVA: 0x00009BFC File Offset: 0x00007DFC
	public float anchorX
	{
		get
		{
			return this._anchorX;
		}
		set
		{
			if (this._anchorX != value)
			{
				this._anchorX = value;
				this._doesLocalPositionNeedUpdate = true;
				this.NeedsRedraw = true;
			}
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x0600016E RID: 366 RVA: 0x00009C1C File Offset: 0x00007E1C
	// (set) Token: 0x0600016F RID: 367 RVA: 0x00009C24 File Offset: 0x00007E24
	public float anchorY
	{
		get
		{
			return this._anchorY;
		}
		set
		{
			if (this._anchorY != value)
			{
				this._anchorY = value;
				this._doesLocalPositionNeedUpdate = true;
				this.NeedsRedraw = true;
			}
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000170 RID: 368 RVA: 0x00009C44 File Offset: 0x00007E44
	// (set) Token: 0x06000171 RID: 369 RVA: 0x00009C4C File Offset: 0x00007E4C
	public virtual Color32 color
	{
		get
		{
			return this._color;
		}
		set
		{
			if (this._color.r != value.r || this._color.g != value.g || this._color.b != value.b || this._color.a != value.a)
			{
				this._color = value;
				this._isAlphaDirty = true;
				this.NeedsRedraw = true;
			}
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000172 RID: 370 RVA: 0x00009CBA File Offset: 0x00007EBA
	public virtual Rect textRect
	{
		get
		{
			if (this._doesTextNeedUpdate)
			{
				this.CreateTextQuads();
			}
			if (this._doesLocalPositionNeedUpdate)
			{
				this.UpdateLocalPosition();
			}
			return this._textRect;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000173 RID: 371 RVA: 0x00009CDE File Offset: 0x00007EDE
	[Obsolete("FLabel's boundsRect is obsolete, use textRect instead")]
	public Rect boundsRect
	{
		get
		{
			throw new NotSupportedException("boundsRect is obsolete! Use textRect instead");
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x06000174 RID: 372 RVA: 0x00009CEA File Offset: 0x00007EEA
	// (set) Token: 0x06000175 RID: 373 RVA: 0x00009CF4 File Offset: 0x00007EF4
	public FFont font
	{
		get
		{
			return this._font;
		}
		set
		{
			if (this._font == value)
			{
				return;
			}
			if (this._isOnStage && this._font != null)
			{
				this._font.RemoveLabel(this);
				if (this._font.element.atlas != value.element.atlas)
				{
					this._stage.renderer.RebuildPartition(this._partitionId, this._context);
				}
			}
			this._font = value;
			this.Init(this._partitionId, new FFacetRenderContext(FFacetType.Quad, FShader.defaultShader, this._font.element.atlas, this._context.layer, -1, this._context.transform), 0);
			this._text = null;
			if (this._isOnStage && this._font != null)
			{
				this._font.AddLabel(this);
			}
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x06000176 RID: 374 RVA: 0x00009DCD File Offset: 0x00007FCD
	public FLetterQuadLine[] letterQuadLines
	{
		get
		{
			return this._letterQuadLines;
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00009DD5 File Offset: 0x00007FD5
	public void SetAnchor(float newX, float newY)
	{
		this.anchorX = newX;
		this.anchorY = newY;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00009DE5 File Offset: 0x00007FE5
	public void SetAnchor(Vector2 newAnchor)
	{
		this.anchorX = newAnchor.x;
		this.anchorY = newAnchor.y;
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00009DFF File Offset: 0x00007FFF
	public Vector2 GetAnchor()
	{
		return new Vector2(this._anchorX, this._anchorY);
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x0600017B RID: 379 RVA: 0x00009E1B File Offset: 0x0000801B
	// (set) Token: 0x0600017A RID: 378 RVA: 0x00009E12 File Offset: 0x00008012
	public bool alignToPixel
	{
		get
		{
			return this._alignToPixel;
		}
		set
		{
			this._alignToPixel = value;
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00009E23 File Offset: 0x00008023
	public override void HandleAddedToStage()
	{
		base.HandleAddedToStage();
		if (this._font != null)
		{
			this._font.AddLabel(this);
		}
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00009E3F File Offset: 0x0000803F
	public override void HandleRemovedFromStage()
	{
		base.HandleRemovedFromStage();
		if (this._font != null)
		{
			this._font.RemoveLabel(this);
		}
	}

	// Token: 0x0400010C RID: 268
	public static float defaultAnchorX = 0.5f;

	// Token: 0x0400010D RID: 269
	public static float defaultAnchorY = 0.5f;

	// Token: 0x0400010E RID: 270
	private const int GlyphPadding = 1;

	// Token: 0x0400010F RID: 271
	protected FFont _font;

	// Token: 0x04000110 RID: 272
	protected string _text;

	// Token: 0x04000111 RID: 273
	protected TextDirection _direction;

	// Token: 0x04000112 RID: 274
	protected Color32 _color = Futile.white;

	// Token: 0x04000113 RID: 275
	protected Color32 _alphaColor = Futile.white;

	// Token: 0x04000114 RID: 276
	protected FLetterQuadLine[] _letterQuadLines;

	// Token: 0x04000115 RID: 277
	protected bool _isMeshDirty;

	// Token: 0x04000116 RID: 278
	protected float _anchorX = FLabel.defaultAnchorX;

	// Token: 0x04000117 RID: 279
	protected float _anchorY = FLabel.defaultAnchorY;

	// Token: 0x04000118 RID: 280
	protected bool _doesTextNeedUpdate;

	// Token: 0x04000119 RID: 281
	protected bool _doesLocalPositionNeedUpdate;

	// Token: 0x0400011A RID: 282
	protected bool _doQuadsNeedUpdate;

	// Token: 0x0400011B RID: 283
	protected bool _alignToPixel;

	// Token: 0x0400011C RID: 284
	protected Rect _textRect;

	// Token: 0x0400011D RID: 285
	protected FTextParams _textParams;

	// Token: 0x0400011E RID: 286
	private static FTextParams _defaultTextParams = new FTextParams(0f, 0f);
}
