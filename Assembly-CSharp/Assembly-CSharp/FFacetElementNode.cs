using System;

// Token: 0x02000035 RID: 53
public class FFacetElementNode : FFacetNode
{
	// Token: 0x06000158 RID: 344 RVA: 0x00009289 File Offset: 0x00007489
	protected void Init(int partitionId, FFacetRenderContext context, FAtlasElement element, int facetCount)
	{
		this._element = element;
		base.Init(partitionId, context, facetCount);
		this.HandleElementChanged();
	}

	// Token: 0x06000159 RID: 345 RVA: 0x000092A2 File Offset: 0x000074A2
	public void SetElementByName(string elementName)
	{
		this.element = Futile.atlasManager.GetElementWithName(elementName);
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600015A RID: 346 RVA: 0x000092B5 File Offset: 0x000074B5
	// (set) Token: 0x0600015B RID: 347 RVA: 0x000092C0 File Offset: 0x000074C0
	public FAtlasElement element
	{
		get
		{
			return this._element;
		}
		set
		{
			if (this._element != value)
			{
				this._element = value;
				if (this._element.atlas != this._context.atlas)
				{
					if (this._isOnStage)
					{
						this._stage.HandleFacetsChanged(this._partitionId, this._context);
					}
					this._context.atlas = this._element.atlas;
					if (this._isOnStage)
					{
						this._stage.HandleFacetsChanged(this._partitionId, this._context);
					}
				}
				this.HandleElementChanged();
			}
		}
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void HandleElementChanged()
	{
	}

	// Token: 0x0400010B RID: 267
	protected FAtlasElement _element;
}
