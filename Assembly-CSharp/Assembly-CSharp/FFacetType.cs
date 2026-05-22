using System;
using System.Collections.Generic;

// Token: 0x0200000B RID: 11
public class FFacetType
{
	// Token: 0x06000065 RID: 101 RVA: 0x0000473A File Offset: 0x0000293A
	private FFacetType(string name, int index, int vertexCount, int initialAmount, int expansionAmount, int maxEmptyAmount, FFacetType.CreateRenderLayerDelegate createRenderLayer)
	{
		this.index = index;
		this.name = name;
		this.vertexCount = vertexCount;
		this.initialAmount = initialAmount;
		this.expansionAmount = expansionAmount;
		this.maxEmptyAmount = maxEmptyAmount;
		this.createRenderLayer = createRenderLayer;
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00004778 File Offset: 0x00002978
	public static void Init()
	{
		FFacetType.Quad = FFacetType.CreateFacetType("Quad", 4, 10, 10, 60, new FFacetType.CreateRenderLayerDelegate(FFacetType.CreateQuadLayer));
		FFacetType.Triangle = FFacetType.CreateFacetType("Triangle", 3, 16, 16, 64, new FFacetType.CreateRenderLayerDelegate(FFacetType.CreateTriLayer));
		FFacetType.defaultFacetType = FFacetType.Quad;
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000047D4 File Offset: 0x000029D4
	public static FFacetType CreateFacetType(string facetTypeShortName, int vertexCount, int initialAmount, int expansionAmount, int maxEmptyAmount, FFacetType.CreateRenderLayerDelegate createRenderLayer)
	{
		for (int i = 0; i < FFacetType._facetTypes.Count; i++)
		{
			if (FFacetType._facetTypes[i].name == facetTypeShortName)
			{
				return FFacetType._facetTypes[i];
			}
		}
		FFacetType ffacetType = new FFacetType(facetTypeShortName, FFacetType._nextFacetTypeIndex++, vertexCount, initialAmount, expansionAmount, maxEmptyAmount, createRenderLayer);
		FFacetType._facetTypes.Add(ffacetType);
		return ffacetType;
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00004841 File Offset: 0x00002A41
	private static FFacetRenderLayer CreateQuadLayer(FRenderPartition partition, FFacetRenderContext context, bool isDynamic)
	{
		return new FQuadRenderLayer(partition, context, isDynamic);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x0000484B File Offset: 0x00002A4B
	private static FFacetRenderLayer CreateTriLayer(FRenderPartition partition, FFacetRenderContext context, bool isDynamic)
	{
		return new FTriangleRenderLayer(partition, context, isDynamic);
	}

	// Token: 0x0400004A RID: 74
	public static FFacetType defaultFacetType;

	// Token: 0x0400004B RID: 75
	public static FFacetType Quad;

	// Token: 0x0400004C RID: 76
	public static FFacetType Triangle;

	// Token: 0x0400004D RID: 77
	private static int _nextFacetTypeIndex = 0;

	// Token: 0x0400004E RID: 78
	private static List<FFacetType> _facetTypes = new List<FFacetType>();

	// Token: 0x0400004F RID: 79
	public int index;

	// Token: 0x04000050 RID: 80
	public string name;

	// Token: 0x04000051 RID: 81
	public int vertexCount;

	// Token: 0x04000052 RID: 82
	public int initialAmount;

	// Token: 0x04000053 RID: 83
	public int expansionAmount;

	// Token: 0x04000054 RID: 84
	public int maxEmptyAmount;

	// Token: 0x04000055 RID: 85
	public FFacetType.CreateRenderLayerDelegate createRenderLayer;

	// Token: 0x0200000C RID: 12
	// (Invoke) Token: 0x0600006C RID: 108
	public delegate FFacetRenderLayer CreateRenderLayerDelegate(FRenderPartition partition, FFacetRenderContext context, bool isDynamic);
}
