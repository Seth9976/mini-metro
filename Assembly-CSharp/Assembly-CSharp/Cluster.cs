using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200000D RID: 13
public class Cluster
{
	// Token: 0x0600006F RID: 111 RVA: 0x00004868 File Offset: 0x00002A68
	public bool MatchesCluster(char[] cluster, int startIndex, int length)
	{
		if (length - 1 != this.marks.Count)
		{
			return false;
		}
		for (int i = 0; i < this.marks.Count; i++)
		{
			if ((uint)cluster[startIndex + i + 1] != this.marks[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000056 RID: 86
	public float xAdvance;

	// Token: 0x04000057 RID: 87
	public List<uint> marks = new List<uint>();

	// Token: 0x04000058 RID: 88
	public List<Vector2> markPositions = new List<Vector2>();
}
