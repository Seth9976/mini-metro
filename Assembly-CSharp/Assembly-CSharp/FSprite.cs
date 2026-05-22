using System;
using UnityEngine;

// Token: 0x0200003B RID: 59
public class FSprite : FFacetElementNode
{
	// Token: 0x060001DC RID: 476 RVA: 0x0000AB89 File Offset: 0x00008D89
	protected FSprite()
	{
		this._localVertices = new Vector2[4];
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000ABC9 File Offset: 0x00008DC9
	public FSprite(string elementName, int partitionId, int layer = 0)
		: this(elementName, FShader.defaultShader, partitionId, layer)
	{
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000ABD9 File Offset: 0x00008DD9
	public FSprite(string elementName, FShader shader, int partitionId, int layer = 0)
		: this(Futile.atlasManager.GetElementWithName(elementName), shader, partitionId, layer)
	{
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000ABF0 File Offset: 0x00008DF0
	public FSprite(FAtlasElement element, int partitionId, int layer = 0)
		: this(element, FShader.defaultShader, partitionId, layer)
	{
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000AC00 File Offset: 0x00008E00
	public FSprite(FAtlasElement element, FShader shader, int partitionId, int layer = 0)
	{
		this._localVertices = new Vector2[4];
		base.Init(partitionId, new FFacetRenderContext(FFacetType.Quad, shader, element.atlas, layer, -1, null), element, 1);
		this._isAlphaDirty = true;
		this.UpdateLocalVertices();
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000AC76 File Offset: 0x00008E76
	public override void HandleElementChanged()
	{
		this._areLocalVerticesDirty = true;
		this.UpdateLocalVertices();
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00009632 File Offset: 0x00007832
	public override void ReserveFacets()
	{
		if (base.IsPartitionRebuilding)
		{
			base.UpdateFacets();
		}
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000AC88 File Offset: 0x00008E88
	public override void Redraw(bool shouldForceDirty, bool shouldUpdateDepth, bool shouldUpdateAlpha)
	{
		bool isMatrixDirty = this._isMatrixDirty;
		bool flag = this._isAlphaDirty || shouldUpdateAlpha;
		this.UpdateDepthMatrixAlpha(shouldForceDirty, shouldUpdateDepth, shouldUpdateAlpha);
		this._isMeshDirty = this._isMeshDirty || isMatrixDirty || shouldForceDirty || base.IsPartitionRebuilding;
		if (flag || shouldForceDirty)
		{
			this._isMeshDirty = true;
			this._color.ApplyMultipliedAlpha(ref this._alphaColor, this._concatenatedAlpha);
		}
		if (this._areLocalVerticesDirty)
		{
			this.UpdateLocalVertices();
		}
		if (this._isMeshDirty)
		{
			this.PopulateRenderLayer();
		}
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000AD06 File Offset: 0x00008F06
	public void Destroy()
	{
		base.RemoveFromContainer();
		base.element.atlas.DestroyTexture();
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000AD20 File Offset: 0x00008F20
	public virtual void UpdateLocalVertices()
	{
		this._areLocalVerticesDirty = false;
		this._textureRect.width = this._element.sourceSize.x;
		this._textureRect.height = this._element.sourceSize.y;
		this._textureRect.x = -this._anchorX * this._textureRect.width;
		this._textureRect.y = -this._anchorY * this._textureRect.height;
		float width = this._element.sourceRect.width;
		float height = this._element.sourceRect.height;
		float num = this._textureRect.x + this._element.sourceRect.x;
		float num2 = this._textureRect.y + (this._textureRect.height - this._element.sourceRect.y - this._element.sourceRect.height);
		this._localRect.x = num;
		this._localRect.y = num2;
		this._localRect.width = width;
		this._localRect.height = height;
		this._localVertices[0].Set(num, num2 + height);
		this._localVertices[1].Set(num + width, num2 + height);
		this._localVertices[2].Set(num + width, num2);
		this._localVertices[3].Set(num, num2);
		this._isMeshDirty = true;
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000AEAC File Offset: 0x000090AC
	public void PopulateRenderLayer()
	{
		if (this._isOnStage && this._firstFacetIndex != -1)
		{
			this._isMeshDirty = false;
			int num = this._firstFacetIndex * 4;
			int num2 = num + 1;
			int num3 = num + 2;
			int num4 = num + 3;
			Vector3[] vertices = this._renderLayer.vertices;
			Vector2[] uvs = this._renderLayer.uvs;
			Color32[] colors = this._renderLayer.colors;
			this._concatenatedMatrix.ApplyVector3FromLocalVector2(ref vertices[num], this._localVertices[0], 0f);
			this._concatenatedMatrix.ApplyVector3FromLocalVector2(ref vertices[num2], this._localVertices[1], 0f);
			this._concatenatedMatrix.ApplyVector3FromLocalVector2(ref vertices[num3], this._localVertices[2], 0f);
			this._concatenatedMatrix.ApplyVector3FromLocalVector2(ref vertices[num4], this._localVertices[3], 0f);
			uvs[num] = this._element.uvTopLeft;
			uvs[num2] = this._element.uvTopRight;
			uvs[num3] = this._element.uvBottomRight;
			uvs[num4] = this._element.uvBottomLeft;
			colors[num] = this._alphaColor;
			colors[num2] = this._alphaColor;
			colors[num3] = this._alphaColor;
			colors[num4] = this._alphaColor;
			this._renderLayer.HandleVertsChange();
		}
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000B02B File Offset: 0x0000922B
	public Rect GetTextureRectRelativeToContainer()
	{
		return this._textureRect.CloneAndScaleThenOffset(this._scaleX, this._scaleY, this._x, this._y);
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B050 File Offset: 0x00009250
	public virtual Rect textureRect
	{
		get
		{
			return this._textureRect;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000B058 File Offset: 0x00009258
	[Obsolete("FSprite's boundsRect is obsolete, use textureRect instead")]
	public Rect boundsRect
	{
		get
		{
			throw new NotSupportedException("boundsRect is obsolete! Use textureRect instead");
		}
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B064 File Offset: 0x00009264
	public virtual Rect localRect
	{
		get
		{
			return this._localRect;
		}
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x060001EB RID: 491 RVA: 0x0000B06C File Offset: 0x0000926C
	// (set) Token: 0x060001EC RID: 492 RVA: 0x0000B074 File Offset: 0x00009274
	public virtual Color32 color
	{
		get
		{
			return this._color;
		}
		set
		{
			if (!this._color.Equals(value))
			{
				this._color = value;
				this._isAlphaDirty = true;
			}
		}
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x060001ED RID: 493 RVA: 0x0000B09D File Offset: 0x0000929D
	// (set) Token: 0x060001EE RID: 494 RVA: 0x0000B0B1 File Offset: 0x000092B1
	public virtual float width
	{
		get
		{
			return this._scaleX * this._textureRect.width;
		}
		set
		{
			this._scaleX = value / this._textureRect.width;
			this._isMatrixDirty = true;
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x060001EF RID: 495 RVA: 0x0000B0CD File Offset: 0x000092CD
	// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000B0E1 File Offset: 0x000092E1
	public virtual float height
	{
		get
		{
			return this._scaleY * this._textureRect.height;
		}
		set
		{
			this._scaleY = value / this._textureRect.height;
			this._isMatrixDirty = true;
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000B0FD File Offset: 0x000092FD
	// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000B105 File Offset: 0x00009305
	public virtual float anchorX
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
				this._areLocalVerticesDirty = true;
			}
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000B11E File Offset: 0x0000931E
	// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000B126 File Offset: 0x00009326
	public virtual float anchorY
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
				this._areLocalVerticesDirty = true;
			}
		}
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000B13F File Offset: 0x0000933F
	public void SetAnchor(float newX, float newY)
	{
		this.anchorX = newX;
		this.anchorY = newY;
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000B14F File Offset: 0x0000934F
	public void SetAnchor(Vector2 newAnchor)
	{
		this.anchorX = newAnchor.x;
		this.anchorY = newAnchor.y;
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000B169 File Offset: 0x00009369
	public Vector2 GetAnchor()
	{
		return new Vector2(this._anchorX, this._anchorY);
	}

	// Token: 0x04000141 RID: 321
	public static float defaultAnchorX = 0.5f;

	// Token: 0x04000142 RID: 322
	public static float defaultAnchorY = 0.5f;

	// Token: 0x04000143 RID: 323
	protected Color32 _color = Futile.white;

	// Token: 0x04000144 RID: 324
	protected Color32 _alphaColor = Futile.white;

	// Token: 0x04000145 RID: 325
	protected Vector2[] _localVertices;

	// Token: 0x04000146 RID: 326
	protected float _anchorX = FSprite.defaultAnchorX;

	// Token: 0x04000147 RID: 327
	protected float _anchorY = FSprite.defaultAnchorY;

	// Token: 0x04000148 RID: 328
	protected Rect _localRect;

	// Token: 0x04000149 RID: 329
	protected Rect _textureRect;

	// Token: 0x0400014A RID: 330
	protected bool _isMeshDirty;

	// Token: 0x0400014B RID: 331
	protected bool _areLocalVerticesDirty;
}
