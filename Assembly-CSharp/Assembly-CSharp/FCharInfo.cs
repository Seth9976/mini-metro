using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class FCharInfo
{
	// Token: 0x04000059 RID: 89
	public int charID;

	// Token: 0x0400005A RID: 90
	public float x;

	// Token: 0x0400005B RID: 91
	public float y;

	// Token: 0x0400005C RID: 92
	public float width;

	// Token: 0x0400005D RID: 93
	public float height;

	// Token: 0x0400005E RID: 94
	public Rect uvRect;

	// Token: 0x0400005F RID: 95
	public Vector2 uvTopLeft;

	// Token: 0x04000060 RID: 96
	public Vector2 uvTopRight;

	// Token: 0x04000061 RID: 97
	public Vector2 uvBottomRight;

	// Token: 0x04000062 RID: 98
	public Vector2 uvBottomLeft;

	// Token: 0x04000063 RID: 99
	public float offsetX;

	// Token: 0x04000064 RID: 100
	public float offsetY;

	// Token: 0x04000065 RID: 101
	public float xadvance;

	// Token: 0x04000066 RID: 102
	public int page;

	// Token: 0x04000067 RID: 103
	public string letter;

	// Token: 0x04000068 RID: 104
	public bool usesDefaultLetterSpacing;

	// Token: 0x04000069 RID: 105
	public List<Cluster> clusters;
}
