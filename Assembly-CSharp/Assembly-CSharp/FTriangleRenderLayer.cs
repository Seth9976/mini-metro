using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200000A RID: 10
public class FTriangleRenderLayer : FFacetRenderLayer
{
	// Token: 0x0600005E RID: 94 RVA: 0x0000403B File Offset: 0x0000223B
	public FTriangleRenderLayer(FRenderPartition partition, FFacetRenderContext context, bool isDynamic)
		: base(partition, context, isDynamic)
	{
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000043CC File Offset: 0x000025CC
	protected override void FillUnusedFacetsWithZeroes()
	{
		this._localMesh.DegenerateFacets(this._maxFacetCount * 3);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x000043E4 File Offset: 0x000025E4
	public override void AllocateFacets()
	{
		if (this._localMesh != null)
		{
			return;
		}
		int meshSize = this.GetMeshSize(this._maxFacetCount);
		for (int i = 0; i < FTriangleRenderLayer.meshPool.Count; i++)
		{
			if (FTriangleRenderLayer.meshPool[i].VertexCount == meshSize * 3)
			{
				this._localMesh = FTriangleRenderLayer.meshPool[i];
				FTriangleRenderLayer.meshPool.RemoveAt(i);
				break;
			}
		}
		if (this._localMesh == null)
		{
			this._localMesh = new FFacetRenderLayer.FFacetMesh(meshSize * 3, meshSize);
			for (int j = 0; j < meshSize; j++)
			{
				this._localMesh._indices[j * 3] = j * 3;
				this._localMesh._indices[j * 3 + 1] = j * 3 + 1;
				this._localMesh._indices[j * 3 + 2] = j * 3 + 2;
			}
			FTriangleRenderLayer.newMeshCount++;
			FTriangleRenderLayer.newVertexCount += this._localMesh.VertexCount;
		}
		this._didVertCountChange = true;
		this._didVertsChange = true;
		this._didUVsChange = true;
		this._didColorsChange = true;
		this._isMeshDirty = true;
	}

	// Token: 0x06000061 RID: 97 RVA: 0x000044F5 File Offset: 0x000026F5
	public override void FreeFacets()
	{
		if (this._localMesh != null)
		{
			this._localMesh.LastUsedFrame = Time.frameCount;
			FTriangleRenderLayer.meshPool.Add(this._localMesh);
			this._localMesh = null;
		}
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00004528 File Offset: 0x00002728
	public static void PruneMeshPool()
	{
		int num = 0;
		for (int i = 0; i < FTriangleRenderLayer.meshPool.Count; i++)
		{
			num += FTriangleRenderLayer.meshPool[i].VertexCount;
		}
		int num2 = 0;
		int num3 = 0;
		if (num > 262144)
		{
			int frameCount = Time.frameCount;
			int j = 0;
			while (j < FTriangleRenderLayer.meshPool.Count)
			{
				FFacetRenderLayer.FFacetMesh ffacetMesh = FTriangleRenderLayer.meshPool[j];
				if (frameCount - ffacetMesh.LastUsedFrame > 3600)
				{
					num2++;
					num3 += ffacetMesh.VertexCount;
					ffacetMesh.Release();
					FTriangleRenderLayer.meshPool.RemoveAt(j);
				}
				else
				{
					j++;
				}
			}
		}
		int num4 = 0;
		for (int k = 0; k < FTriangleRenderLayer.meshPool.Count; k++)
		{
			num4 += FTriangleRenderLayer.meshPool[k].VertexCount;
		}
		global::Metro.Debug.Log("FTriangleLayer: {0} unused meshes ({1} vertices).\n                allocated {2} meshes ({3} vertices)\n                released {4} meshes ({5} vertices).", new object[]
		{
			FTriangleRenderLayer.meshPool.Count,
			num4,
			FTriangleRenderLayer.newMeshCount,
			FTriangleRenderLayer.newVertexCount,
			num2,
			num3
		});
		FTriangleRenderLayer.newMeshCount = 0;
		FTriangleRenderLayer.newVertexCount = 0;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00004664 File Offset: 0x00002864
	private int GetMeshSize(int facetCount)
	{
		int num;
		if (facetCount > 20000)
		{
			num = 21666;
		}
		else if (facetCount > 15000)
		{
			num = 20000;
		}
		else if (facetCount > 10000)
		{
			num = 15000;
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

	// Token: 0x04000047 RID: 71
	private static List<FFacetRenderLayer.FFacetMesh> meshPool = new List<FFacetRenderLayer.FFacetMesh>();

	// Token: 0x04000048 RID: 72
	private static int newMeshCount;

	// Token: 0x04000049 RID: 73
	private static int newVertexCount;
}
