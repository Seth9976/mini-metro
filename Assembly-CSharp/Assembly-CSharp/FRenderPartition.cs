using System;
using System.Collections.Generic;

// Token: 0x02000020 RID: 32
public class FRenderPartition
{
	// Token: 0x17000021 RID: 33
	// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005DAC File Offset: 0x00003FAC
	// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005DB4 File Offset: 0x00003FB4
	public int Id { get; private set; }

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x060000DA RID: 218 RVA: 0x00005DBD File Offset: 0x00003FBD
	// (set) Token: 0x060000DB RID: 219 RVA: 0x00005DC5 File Offset: 0x00003FC5
	public string Name { get; private set; }

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x060000DC RID: 220 RVA: 0x00005DCE File Offset: 0x00003FCE
	public FRenderer Renderer
	{
		get
		{
			return this.renderer;
		}
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x060000DD RID: 221 RVA: 0x00005DD6 File Offset: 0x00003FD6
	public FStage Stage
	{
		get
		{
			return this.renderer.stage;
		}
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00005DE4 File Offset: 0x00003FE4
	public FRenderPartition(int id, string name, bool isDynamic, FRenderer renderer)
	{
		this.Id = id;
		this.Name = name;
		this.isDynamic = isDynamic;
		this.renderer = renderer;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00005E64 File Offset: 0x00004064
	public void Clear()
	{
		for (int i = 0; i < this.allLayers.Count; i++)
		{
			this.allLayers[i].Destroy();
		}
		this.allLayers.Clear();
		this.liveLayers.Clear();
		this.previousLiveLayers.Clear();
		this.cachedLayers.Clear();
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00005EC4 File Offset: 0x000040C4
	public void Rebuild(FFacetRenderContext context)
	{
		if (!this.IsRebuildingContext(context))
		{
			this.rebuildingContexts.Add(context);
		}
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00005EDC File Offset: 0x000040DC
	public bool IsRebuildingContext(FFacetRenderContext context)
	{
		int count = this.rebuildingContexts.Count;
		for (int i = 0; i < count; i++)
		{
			if (this.rebuildingContexts[i] == context)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00005F18 File Offset: 0x00004118
	public void RegisterNode(FFacetNode node)
	{
		if (this._lastNode != null)
		{
			this._lastNode.nextFacet = node;
			node.previousFacet = this._lastNode;
		}
		else
		{
			this._firstNode = node;
			this._lastNode = node;
		}
		this._lastNode = node;
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00005F54 File Offset: 0x00004154
	public void DeregisterNode(FFacetNode node)
	{
		FFacetNode previousFacet = node.previousFacet;
		FFacetNode nextFacet = node.nextFacet;
		if (previousFacet != null)
		{
			previousFacet.nextFacet = nextFacet;
		}
		if (nextFacet != null)
		{
			nextFacet.previousFacet = previousFacet;
		}
		if (this._firstNode == node)
		{
			this._firstNode = nextFacet;
		}
		if (this._lastNode == node)
		{
			this._lastNode = previousFacet;
		}
		node.previousFacet = null;
		node.nextFacet = null;
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00005FB4 File Offset: 0x000041B4
	public int Update(int depth)
	{
		int num = 0;
		for (int i = 0; i < this.liveLayers.Count; i++)
		{
			this.liveLayers[i].Update(this, depth + num);
			num++;
		}
		for (int j = 0; j < this.looseLayers.Count; j++)
		{
			this.looseLayers[j].Update(this, depth + num);
			num++;
		}
		return num;
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00006024 File Offset: 0x00004224
	public void StartRender()
	{
		if (this.rebuildingContexts.Count == 0)
		{
			return;
		}
		int i = 0;
		while (i < this.liveLayers.Count)
		{
			FFacetRenderLayer ffacetRenderLayer = this.liveLayers[i];
			if (this.IsRebuildingContext(ffacetRenderLayer.Context))
			{
				ffacetRenderLayer.FreeFacets();
				this.liveLayers.RemoveAt(i);
				this.previousLiveLayers.Add(ffacetRenderLayer);
			}
			else
			{
				i++;
			}
		}
		for (FFacetNode ffacetNode = this._firstNode; ffacetNode != null; ffacetNode = ffacetNode.nextFacet)
		{
			if (!ffacetNode.NeedsRedraw && this.IsRebuildingContext(ffacetNode.context))
			{
				ffacetNode.NeedsRedraw = true;
			}
		}
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000060C0 File Offset: 0x000042C0
	public void AllocateFacets()
	{
		if (this.newLayers.Count == 0)
		{
			return;
		}
		for (int i = 0; i < this.newLayers.Count; i++)
		{
			this.newLayers[i].AllocateFacets();
		}
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00006104 File Offset: 0x00004304
	public void EndRender()
	{
		if (this.rebuildingContexts.Count == 0)
		{
			return;
		}
		for (int i = 0; i < this.previousLiveLayers.Count; i++)
		{
			this.previousLiveLayers[i].RemoveFromWorld();
			this.cachedLayers.Add(this.previousLiveLayers[i]);
		}
		this.previousLiveLayers.Clear();
		for (int j = 0; j < this.newLayers.Count; j++)
		{
			FFacetRenderLayer ffacetRenderLayer = this.newLayers[j];
			ffacetRenderLayer.Close();
			this.liveLayers.Add(ffacetRenderLayer);
		}
		this.newLayers.Clear();
		this.rebuildingContexts.Clear();
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x000061B4 File Offset: 0x000043B4
	public bool AddLooseLayer(FRenderableLayerInterface looseLayer)
	{
		int num = this.looseLayers.Count;
		while (num > 0 && this.looseLayers[num - 1].SortOrder < looseLayer.SortOrder)
		{
			num--;
		}
		this.looseLayers.Insert(num, looseLayer);
		return true;
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00006200 File Offset: 0x00004400
	public bool RemoveLooseLayer(FRenderableLayerInterface looseLayer)
	{
		this.looseLayers.Remove(looseLayer);
		return true;
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00006210 File Offset: 0x00004410
	public bool GetFacetRenderLayer(out FFacetRenderLayer renderLayer, out int firstFacetIndex, FFacetRenderContext context, int facetCount)
	{
		renderLayer = null;
		firstFacetIndex = -1;
		for (int i = 0; i < this.newLayers.Count; i++)
		{
			FFacetRenderLayer ffacetRenderLayer = this.newLayers[i];
			if (ffacetRenderLayer.Context == context && ffacetRenderLayer.CanFitFacets(facetCount))
			{
				renderLayer = ffacetRenderLayer;
				break;
			}
		}
		if (renderLayer == null)
		{
			renderLayer = this.CreateFacetRenderLayer(context);
			renderLayer.Open();
		}
		if (renderLayer != null)
		{
			firstFacetIndex = renderLayer.GetNextFacetIndex(facetCount);
			return true;
		}
		return false;
	}

	// Token: 0x060000EB RID: 235 RVA: 0x0000628C File Offset: 0x0000448C
	private FFacetRenderLayer CreateFacetRenderLayer(FFacetRenderContext context)
	{
		for (int i = 0; i < this.previousLiveLayers.Count; i++)
		{
			FFacetRenderLayer ffacetRenderLayer = this.previousLiveLayers[i];
			if (ffacetRenderLayer.Context == context)
			{
				this.previousLiveLayers.RemoveAt(i);
				this.newLayers.Add(ffacetRenderLayer);
				return ffacetRenderLayer;
			}
		}
		for (int j = 0; j < this.cachedLayers.Count; j++)
		{
			FFacetRenderLayer ffacetRenderLayer2 = this.cachedLayers[j];
			if (ffacetRenderLayer2.Context == context)
			{
				this.cachedLayers.RemoveAt(j);
				ffacetRenderLayer2.AddToWorld();
				this.newLayers.Add(ffacetRenderLayer2);
				return ffacetRenderLayer2;
			}
		}
		FFacetRenderLayer ffacetRenderLayer3 = context.facetType.createRenderLayer(this, context, this.isDynamic);
		this.newLayers.Add(ffacetRenderLayer3);
		this.allLayers.Add(ffacetRenderLayer3);
		ffacetRenderLayer3.AddToWorld();
		return ffacetRenderLayer3;
	}

	// Token: 0x04000098 RID: 152
	private bool isDynamic;

	// Token: 0x04000099 RID: 153
	private FRenderer renderer;

	// Token: 0x0400009A RID: 154
	private List<FFacetRenderLayer> allLayers = new List<FFacetRenderLayer>();

	// Token: 0x0400009B RID: 155
	private List<FFacetRenderLayer> liveLayers = new List<FFacetRenderLayer>();

	// Token: 0x0400009C RID: 156
	private List<FFacetRenderLayer> previousLiveLayers = new List<FFacetRenderLayer>();

	// Token: 0x0400009D RID: 157
	private List<FFacetRenderLayer> newLayers = new List<FFacetRenderLayer>();

	// Token: 0x0400009E RID: 158
	private List<FFacetRenderLayer> cachedLayers = new List<FFacetRenderLayer>();

	// Token: 0x0400009F RID: 159
	private List<FRenderableLayerInterface> looseLayers = new List<FRenderableLayerInterface>();

	// Token: 0x040000A0 RID: 160
	private List<FFacetRenderContext> rebuildingContexts = new List<FFacetRenderContext>();

	// Token: 0x040000A1 RID: 161
	private FFacetNode _firstNode;

	// Token: 0x040000A2 RID: 162
	private FFacetNode _lastNode;
}
