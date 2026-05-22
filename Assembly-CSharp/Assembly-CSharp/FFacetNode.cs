using System;

// Token: 0x02000034 RID: 52
public class FFacetNode : FNode
{
	// Token: 0x0600014B RID: 331 RVA: 0x0000909D File Offset: 0x0000729D
	protected virtual void Init(int partitionId, FFacetRenderContext context, int facetCount)
	{
		this._partitionId = partitionId;
		this._context = context;
		this._facetCount = facetCount;
		this._hasInited = true;
	}

	// Token: 0x0600014C RID: 332 RVA: 0x000090BB File Offset: 0x000072BB
	protected void UpdateFacets()
	{
		if (!this._hasInited)
		{
			return;
		}
		this._stage.renderer.GetFacetRenderLayer(out this._renderLayer, out this._firstFacetIndex, this._partitionId, this._context, this._facetCount);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x000090F5 File Offset: 0x000072F5
	public void Rebuild()
	{
		if (this._stage != null && this._stage.renderer != null)
		{
			this._stage.HandleFacetsChanged(this._partitionId, this._context);
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x0600014E RID: 334 RVA: 0x00009123 File Offset: 0x00007323
	protected bool IsPartitionRebuilding
	{
		get
		{
			return this._stage.renderer.IsPartitionRebuilding(this._partitionId, this._context);
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600014F RID: 335 RVA: 0x00009141 File Offset: 0x00007341
	public FFacetRenderContext context
	{
		get
		{
			return this._context;
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x06000150 RID: 336 RVA: 0x00009149 File Offset: 0x00007349
	public virtual int firstFacetIndex
	{
		get
		{
			return this._firstFacetIndex;
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00009151 File Offset: 0x00007351
	public override void HandleAddedToStage()
	{
		if (!this._isOnStage)
		{
			base.HandleAddedToStage();
			this._stage.HandleFacetsChanged(this._partitionId, this._context);
			this._stage.renderer.RegisterNode(this, this._partitionId);
		}
	}

	// Token: 0x06000152 RID: 338 RVA: 0x0000918F File Offset: 0x0000738F
	public override void HandleRemovedFromStage()
	{
		if (this._isOnStage)
		{
			base.HandleRemovedFromStage();
			this._stage.HandleFacetsChanged(this._partitionId, this._context);
			this._stage.renderer.DeregisterNode(this, this._partitionId);
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000153 RID: 339 RVA: 0x000091CD File Offset: 0x000073CD
	// (set) Token: 0x06000154 RID: 340 RVA: 0x000091D8 File Offset: 0x000073D8
	public int partitionId
	{
		get
		{
			return this._partitionId;
		}
		set
		{
			if (this._partitionId == value)
			{
				return;
			}
			if (this._isOnStage)
			{
				this._stage.HandleFacetsChanged(this._partitionId, this._context);
				this._stage.renderer.DeregisterNode(this, this._partitionId);
				this._partitionId = value;
				this._stage.HandleFacetsChanged(this._partitionId, this._context);
				this._stage.renderer.RegisterNode(this, this._partitionId);
				return;
			}
			this._partitionId = value;
		}
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000155 RID: 341 RVA: 0x00009262 File Offset: 0x00007462
	public int layer
	{
		get
		{
			return this._context.layer;
		}
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000156 RID: 342 RVA: 0x0000926F File Offset: 0x0000746F
	public FShader shader
	{
		get
		{
			return this._context.shader;
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000157 RID: 343 RVA: 0x0000927C File Offset: 0x0000747C
	public FFacetType facetType
	{
		get
		{
			return this._context.facetType;
		}
	}

	// Token: 0x04000103 RID: 259
	public FFacetNode previousFacet;

	// Token: 0x04000104 RID: 260
	public FFacetNode nextFacet;

	// Token: 0x04000105 RID: 261
	protected int _partitionId;

	// Token: 0x04000106 RID: 262
	protected FFacetRenderContext _context;

	// Token: 0x04000107 RID: 263
	protected int _firstFacetIndex = -1;

	// Token: 0x04000108 RID: 264
	protected int _facetCount;

	// Token: 0x04000109 RID: 265
	protected FFacetRenderLayer _renderLayer;

	// Token: 0x0400010A RID: 266
	private bool _hasInited;
}
