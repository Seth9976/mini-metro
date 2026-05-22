using System;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class FAtlasElement
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public FAtlasElement Clone()
	{
		return new FAtlasElement
		{
			name = this.name,
			indexInAtlas = this.indexInAtlas,
			atlas = this.atlas,
			atlasIndex = this.atlasIndex,
			uvRect = this.uvRect,
			uvTopLeft = this.uvTopLeft,
			uvTopRight = this.uvTopRight,
			uvBottomRight = this.uvBottomRight,
			uvBottomLeft = this.uvBottomLeft,
			sourceRect = this.sourceRect,
			sourceSize = this.sourceSize,
			isTrimmed = this.isTrimmed
		};
	}

	// Token: 0x04000001 RID: 1
	public string name;

	// Token: 0x04000002 RID: 2
	public int indexInAtlas;

	// Token: 0x04000003 RID: 3
	public FAtlas atlas;

	// Token: 0x04000004 RID: 4
	public int atlasIndex;

	// Token: 0x04000005 RID: 5
	public Rect uvRect;

	// Token: 0x04000006 RID: 6
	public Vector2 uvTopLeft;

	// Token: 0x04000007 RID: 7
	public Vector2 uvTopRight;

	// Token: 0x04000008 RID: 8
	public Vector2 uvBottomRight;

	// Token: 0x04000009 RID: 9
	public Vector2 uvBottomLeft;

	// Token: 0x0400000A RID: 10
	public Rect sourceRect;

	// Token: 0x0400000B RID: 11
	public Vector2 sourceSize;

	// Token: 0x0400000C RID: 12
	public Vector2 sourcePixelSize;

	// Token: 0x0400000D RID: 13
	public bool isTrimmed;
}
