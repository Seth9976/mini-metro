using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x02000190 RID: 400
public class FGeoSprite : FFacetNode
{
	// Token: 0x060011B6 RID: 4534 RVA: 0x00066314 File Offset: 0x00064514
	public FGeoSprite(FGeo geo, int partitionId, int layer = 0, FShader shader = null, int subPartitionId = -1, FNode transform = null)
	{
		geo.Build();
		this._geo = geo;
		this.Init(partitionId, new FFacetRenderContext(this._geo.facetType, (shader == null) ? FShader.AlphaFringe : shader, Futile.whiteElement.atlas, layer, subPartitionId, transform), this._geo.numFacets);
		this._isAlphaDirty = true;
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x00066398 File Offset: 0x00064598
	public override void ReserveFacets()
	{
		if (base.IsPartitionRebuilding)
		{
			FFacetRenderLayer renderLayer = this._renderLayer;
			int firstFacetIndex = this.firstFacetIndex;
			base.UpdateFacets();
			if (this._renderLayer != renderLayer || firstFacetIndex != this.firstFacetIndex)
			{
				this._isMeshDirty = true;
			}
		}
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x000663DC File Offset: 0x000645DC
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
		if (flag || this._isMeshDirty)
		{
			this._color.ApplyMultipliedAlpha(ref this._alphaColor, this._concatenatedAlpha);
			bool flag2 = !this._isMeshDirty;
			this.PopulateRenderLayer(flag2);
		}
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0006647C File Offset: 0x0006467C
	public void PopulateRenderLayer(bool onlyColor)
	{
		if (this._isOnStage && this._firstFacetIndex != -1)
		{
			this._isMeshDirty = false;
			Vector3[] vertices = this._renderLayer.vertices;
			Vector3[] normals = this._renderLayer.normals;
			Color32[] colors = this._renderLayer.colors;
			int num = this._firstFacetIndex * this._geo.numVerticesPerFacet;
			Vector2[] vertices2 = this._geo.vertices;
			object fringeNormals = this._geo.fringeNormals;
			int[] alphas = this._geo.alphas;
			int[] indices = this._geo.indices;
			float num2 = 1f;
			if (this._context.transform == null)
			{
				num2 = 1f / (base.worldScale / this._renderLayer.stage.worldScale);
			}
			GCHandle gchandle = GCHandle.Alloc(vertices, GCHandleType.Pinned);
			GCHandle gchandle2 = GCHandle.Alloc(normals, GCHandleType.Pinned);
			GCHandle gchandle3 = GCHandle.Alloc(colors, GCHandleType.Pinned);
			GCHandle gchandle4 = GCHandle.Alloc(vertices2, GCHandleType.Pinned);
			GCHandle gchandle5 = GCHandle.Alloc(fringeNormals, GCHandleType.Pinned);
			GCHandle gchandle6 = GCHandle.Alloc(alphas, GCHandleType.Pinned);
			GCHandle gchandle7 = GCHandle.Alloc(indices, GCHandleType.Pinned);
			NativeExtensions.transformGeoSprite(gchandle.AddrOfPinnedObject(), gchandle2.AddrOfPinnedObject(), gchandle3.AddrOfPinnedObject(), num, gchandle4.AddrOfPinnedObject(), gchandle5.AddrOfPinnedObject(), gchandle6.AddrOfPinnedObject(), vertices2.Length, gchandle7.AddrOfPinnedObject(), indices.Length, this._concatenatedMatrix.a, this._concatenatedMatrix.b, this._concatenatedMatrix.c, this._concatenatedMatrix.d, this._concatenatedMatrix.tx, this._concatenatedMatrix.ty, num2, this._alphaColor.r, this._alphaColor.g, this._alphaColor.b, this._alphaColor.a);
			gchandle.Free();
			gchandle2.Free();
			gchandle3.Free();
			gchandle4.Free();
			gchandle5.Free();
			gchandle6.Free();
			gchandle7.Free();
			if (onlyColor)
			{
				this._renderLayer.HandleColorsChange();
				return;
			}
			this._renderLayer.HandleVertsChange();
		}
	}

	// Token: 0x17000505 RID: 1285
	// (get) Token: 0x060011BA RID: 4538 RVA: 0x0006667E File Offset: 0x0006487E
	public virtual Rect localRect
	{
		get
		{
			return this._geo.rect;
		}
	}

	// Token: 0x17000506 RID: 1286
	// (get) Token: 0x060011BB RID: 4539 RVA: 0x0006668B File Offset: 0x0006488B
	// (set) Token: 0x060011BC RID: 4540 RVA: 0x00066694 File Offset: 0x00064894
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

	// Token: 0x17000507 RID: 1287
	// (get) Token: 0x060011BD RID: 4541 RVA: 0x00066704 File Offset: 0x00064904
	// (set) Token: 0x060011BE RID: 4542 RVA: 0x0006672C File Offset: 0x0006492C
	public float width
	{
		get
		{
			return this._scaleX * this._geo.rect.width;
		}
		set
		{
			this._scaleX = value / this._geo.rect.width;
			this._isMatrixDirty = true;
		}
	}

	// Token: 0x17000508 RID: 1288
	// (get) Token: 0x060011BF RID: 4543 RVA: 0x0006675C File Offset: 0x0006495C
	// (set) Token: 0x060011C0 RID: 4544 RVA: 0x00066784 File Offset: 0x00064984
	public float height
	{
		get
		{
			return this._scaleY * this._geo.rect.height;
		}
		set
		{
			this._scaleY = value / this._geo.rect.height;
			this._isMatrixDirty = true;
		}
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x000667B3 File Offset: 0x000649B3
	public void dirtyMesh()
	{
		this._isMeshDirty = true;
	}

	// Token: 0x17000509 RID: 1289
	// (get) Token: 0x060011C2 RID: 4546 RVA: 0x000667BC File Offset: 0x000649BC
	public FGeo geo
	{
		get
		{
			return this._geo;
		}
	}

	// Token: 0x04000A3D RID: 2621
	protected Color32 _color = Futile.white;

	// Token: 0x04000A3E RID: 2622
	protected Color32 _alphaColor = Futile.white;

	// Token: 0x04000A3F RID: 2623
	protected FGeo _geo;

	// Token: 0x04000A40 RID: 2624
	protected bool _isMeshDirty = true;
}
