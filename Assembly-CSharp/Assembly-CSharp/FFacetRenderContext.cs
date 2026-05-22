using System;

// Token: 0x02000006 RID: 6
public struct FFacetRenderContext
{
	// Token: 0x06000030 RID: 48 RVA: 0x00003907 File Offset: 0x00001B07
	public FFacetRenderContext(FFacetType facetType, FShader shader, FAtlas atlas, int layer, int subPartitionId = -1, FNode transform = null)
	{
		this.facetType = facetType;
		this.shader = shader;
		this.atlas = atlas;
		this.layer = layer;
		this.subPartitionId = subPartitionId;
		this.transform = transform;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00003936 File Offset: 0x00001B36
	public FFacetRenderContext(FFacetType facetType, FAtlas atlas, int layer)
	{
		this = new FFacetRenderContext(facetType, FShader.defaultShader, atlas, layer, -1, null);
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00003948 File Offset: 0x00001B48
	public override bool Equals(object obj)
	{
		return obj is FFacetRenderContext && this == (FFacetRenderContext)obj;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00003965 File Offset: 0x00001B65
	public override int GetHashCode()
	{
		return this.facetType.GetHashCode() ^ this.shader.GetHashCode() ^ this.atlas.GetHashCode() ^ this.layer;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00003994 File Offset: 0x00001B94
	public static bool operator ==(FFacetRenderContext x, FFacetRenderContext y)
	{
		return x.facetType == y.facetType && x.shader == y.shader && x.atlas == y.atlas && x.layer == y.layer && x.subPartitionId == y.subPartitionId && x.transform == y.transform;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000039F7 File Offset: 0x00001BF7
	public static bool operator !=(FFacetRenderContext x, FFacetRenderContext y)
	{
		return !(x == y);
	}

	// Token: 0x04000022 RID: 34
	public FFacetType facetType;

	// Token: 0x04000023 RID: 35
	public FShader shader;

	// Token: 0x04000024 RID: 36
	public FAtlas atlas;

	// Token: 0x04000025 RID: 37
	public int layer;

	// Token: 0x04000026 RID: 38
	public int subPartitionId;

	// Token: 0x04000027 RID: 39
	public FNode transform;
}
