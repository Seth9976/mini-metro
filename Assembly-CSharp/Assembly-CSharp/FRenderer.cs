using System;
using System.Collections.Generic;
using Metro;

// Token: 0x0200001E RID: 30
public class FRenderer
{
	// Token: 0x060000C7 RID: 199 RVA: 0x00005A73 File Offset: 0x00003C73
	public FRenderer(FStage stage)
	{
		this._stage = stage;
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00005A98 File Offset: 0x00003C98
	public void Clear()
	{
		for (int i = 0; i < this._partitions.Count; i++)
		{
			this._partitions[i].Clear();
		}
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00005ACC File Offset: 0x00003CCC
	public int AddPartition(string name, bool isDynamic, int id = -1)
	{
		if (id == -1)
		{
			id = this._nextPartitionId;
			this._nextPartitionId++;
		}
		else
		{
			this._nextPartitionId = id + 1;
		}
		Debug.Assert(this._partitions.Count == 0 || id > this._partitions[this._partitions.Count - 1].Id);
		FRenderPartition frenderPartition = new FRenderPartition(id, name, isDynamic, this);
		this._partitions.Add(frenderPartition);
		int num = this._partitions.Count - 1;
		while (id >= this._partitionIndex.Count)
		{
			this._partitionIndex.Add(-1);
		}
		this._partitionIndex[id] = num;
		return id;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00005B84 File Offset: 0x00003D84
	public void RebuildPartition(int partitionId, FFacetRenderContext context)
	{
		int num = this._partitionIndex[partitionId];
		this._partitions[num].Rebuild(context);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00005BB0 File Offset: 0x00003DB0
	public bool IsPartitionRebuilding(int partitionId, FFacetRenderContext context)
	{
		int num = this._partitionIndex[partitionId];
		return this._partitions[num].IsRebuildingContext(context);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00005BDC File Offset: 0x00003DDC
	public void RegisterNode(FFacetNode node, int partitionId)
	{
		int num = this._partitionIndex[partitionId];
		this._partitions[num].RegisterNode(node);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00005C08 File Offset: 0x00003E08
	public void DeregisterNode(FFacetNode node, int partitionId)
	{
		int num = this._partitionIndex[partitionId];
		this._partitions[num].DeregisterNode(node);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00005C34 File Offset: 0x00003E34
	public void StartRender()
	{
		int count = this._partitions.Count;
		for (int i = 0; i < count; i++)
		{
			this._partitions[i].StartRender();
		}
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00005C6C File Offset: 0x00003E6C
	public void AllocateFacets()
	{
		int count = this._partitions.Count;
		for (int i = 0; i < count; i++)
		{
			this._partitions[i].AllocateFacets();
		}
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00005CA4 File Offset: 0x00003EA4
	public void EndRender()
	{
		int count = this._partitions.Count;
		for (int i = 0; i < count; i++)
		{
			this._partitions[i].EndRender();
		}
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00005CDC File Offset: 0x00003EDC
	public bool GetFacetRenderLayer(out FFacetRenderLayer renderLayer, out int firstFacetIndex, int partitionId, FFacetRenderContext context, int facetCount)
	{
		int num = this._partitionIndex[partitionId];
		return this._partitions[num].GetFacetRenderLayer(out renderLayer, out firstFacetIndex, context, facetCount);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00005D10 File Offset: 0x00003F10
	public bool AddRenderableLayer(int partitionId, FRenderableLayerInterface renderLayer)
	{
		int num = this._partitionIndex[partitionId];
		return this._partitions[num].AddLooseLayer(renderLayer);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00005D3C File Offset: 0x00003F3C
	public bool RemoveRenderableLayer(int partitionId, FRenderableLayerInterface renderLayer)
	{
		int num = this._partitionIndex[partitionId];
		return this._partitions[num].RemoveLooseLayer(renderLayer);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00005D68 File Offset: 0x00003F68
	public void Update(int baseDepth)
	{
		int num = baseDepth;
		int count = this._partitions.Count;
		for (int i = 0; i < count; i++)
		{
			num += this._partitions[i].Update(num);
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005DA4 File Offset: 0x00003FA4
	public FStage stage
	{
		get
		{
			return this._stage;
		}
	}

	// Token: 0x04000092 RID: 146
	private int _nextPartitionId;

	// Token: 0x04000093 RID: 147
	private List<int> _partitionIndex = new List<int>();

	// Token: 0x04000094 RID: 148
	private List<FRenderPartition> _partitions = new List<FRenderPartition>();

	// Token: 0x04000095 RID: 149
	private FStage _stage;
}
