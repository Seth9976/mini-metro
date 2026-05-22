using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000009 RID: 9
public class FQuadRenderLayer : FFacetRenderLayer
{
	// Token: 0x06000057 RID: 87 RVA: 0x0000403B File Offset: 0x0000223B
	public FQuadRenderLayer(FRenderPartition partition, FFacetRenderContext context, bool isDynamic)
		: base(partition, context, isDynamic)
	{
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00004046 File Offset: 0x00002246
	protected override void FillUnusedFacetsWithZeroes()
	{
		this._localMesh.DegenerateFacets(this._maxFacetCount * 4);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x0000405C File Offset: 0x0000225C
	public override void AllocateFacets()
	{
		int meshSize = this.GetMeshSize(this._maxFacetCount);
		for (int i = 0; i < FQuadRenderLayer.meshPool.Count; i++)
		{
			if (FQuadRenderLayer.meshPool[i].VertexCount == meshSize * 4)
			{
				this._localMesh = FQuadRenderLayer.meshPool[i];
				FQuadRenderLayer.meshPool.RemoveAt(i);
				break;
			}
		}
		if (this._localMesh == null)
		{
			this._localMesh = new FFacetRenderLayer.FFacetMesh(meshSize * 4, meshSize * 2);
			for (int j = 0; j < meshSize; j++)
			{
				this._localMesh._indices[j * 6] = j * 4;
				this._localMesh._indices[j * 6 + 1] = j * 4 + 1;
				this._localMesh._indices[j * 6 + 2] = j * 4 + 2;
				this._localMesh._indices[j * 6 + 3] = j * 4;
				this._localMesh._indices[j * 6 + 4] = j * 4 + 2;
				this._localMesh._indices[j * 6 + 5] = j * 4 + 3;
			}
			FQuadRenderLayer.newMeshCount++;
			FQuadRenderLayer.newVertexCount += this._localMesh.VertexCount;
		}
		this._didVertCountChange = true;
		this._didVertsChange = true;
		this._didUVsChange = true;
		this._didColorsChange = true;
		this._isMeshDirty = true;
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000041AF File Offset: 0x000023AF
	public override void FreeFacets()
	{
		if (this._localMesh != null)
		{
			this._localMesh.LastUsedFrame = Time.frameCount;
			FQuadRenderLayer.meshPool.Add(this._localMesh);
			this._localMesh = null;
		}
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000041E0 File Offset: 0x000023E0
	public static void PruneMeshPool()
	{
		int num = 0;
		for (int i = 0; i < FQuadRenderLayer.meshPool.Count; i++)
		{
			num += FQuadRenderLayer.meshPool[i].VertexCount;
		}
		int num2 = 0;
		int num3 = 0;
		if (num > 10240)
		{
			int frameCount = Time.frameCount;
			int j = 0;
			while (j < FQuadRenderLayer.meshPool.Count)
			{
				FFacetRenderLayer.FFacetMesh ffacetMesh = FQuadRenderLayer.meshPool[j];
				if (frameCount - ffacetMesh.LastUsedFrame > 3600)
				{
					num2++;
					num3 += ffacetMesh.VertexCount;
					ffacetMesh.Release();
					FQuadRenderLayer.meshPool.RemoveAt(j);
				}
				else
				{
					j++;
				}
			}
		}
		int num4 = 0;
		for (int k = 0; k < FQuadRenderLayer.meshPool.Count; k++)
		{
			num4 += FQuadRenderLayer.meshPool[k].VertexCount;
		}
		global::Metro.Debug.Log("FQuadLayer: {0} unused meshes ({1} vertices).\n            allocated {2} meshes ({3} vertices)\n            released {4} meshes ({5} vertices).", new object[]
		{
			FQuadRenderLayer.meshPool.Count,
			num4,
			FQuadRenderLayer.newMeshCount,
			FQuadRenderLayer.newVertexCount,
			num2,
			num3
		});
		FQuadRenderLayer.newMeshCount = 0;
		FQuadRenderLayer.newVertexCount = 0;
	}

	// Token: 0x0600005C RID: 92 RVA: 0x0000431C File Offset: 0x0000251C
	private int GetMeshSize(int facetCount)
	{
		int num;
		if (facetCount > 10000)
		{
			num = 10833;
		}
		else if (facetCount > 5000)
		{
			num = 10000;
		}
		else if (facetCount > 4000)
		{
			num = 5000;
		}
		else if (facetCount > 3000)
		{
			num = 4000;
		}
		else if (facetCount > 2000)
		{
			num = 3000;
		}
		else if (facetCount > 1000)
		{
			num = 2000;
		}
		else if (facetCount > 500)
		{
			num = 1000;
		}
		else if (facetCount > 100)
		{
			num = 500;
		}
		else if (facetCount > 1)
		{
			num = 100;
		}
		else
		{
			num = 1;
		}
		global::Metro.Debug.Assert(num >= facetCount);
		return num;
	}

	// Token: 0x04000044 RID: 68
	private static List<FFacetRenderLayer.FFacetMesh> meshPool = new List<FFacetRenderLayer.FFacetMesh>();

	// Token: 0x04000045 RID: 69
	private static int newMeshCount;

	// Token: 0x04000046 RID: 70
	private static int newVertexCount;
}
