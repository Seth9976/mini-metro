using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000097 RID: 151
public abstract class AbstractGoSplineSolver
{
	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000473 RID: 1139 RVA: 0x0001367A File Offset: 0x0001187A
	public List<Vector3> nodes
	{
		get
		{
			return this._nodes;
		}
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x00013684 File Offset: 0x00011884
	public virtual void buildPath()
	{
		int num = this._nodes.Count * this.totalSubdivisionsPerNodeForLookupTable;
		this._pathLength = 0f;
		float num2 = 1f / (float)num;
		this._segmentTimeForDistance = new Dictionary<float, float>(num);
		Vector3 vector = this.getPoint(0f);
		for (int i = 1; i < num + 1; i++)
		{
			float num3 = num2 * (float)i;
			Vector3 point = this.getPoint(num3);
			this._pathLength += Vector3.Distance(point, vector);
			vector = point;
			this._segmentTimeForDistance.Add(num3, this._pathLength);
		}
	}

	// Token: 0x06000475 RID: 1141
	public abstract void closePath();

	// Token: 0x06000476 RID: 1142
	public abstract Vector3 getPoint(float t);

	// Token: 0x06000477 RID: 1143 RVA: 0x0001371C File Offset: 0x0001191C
	public virtual Vector3 getPointOnPath(float t)
	{
		float num = this._pathLength * t;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		foreach (KeyValuePair<float, float> keyValuePair in this._segmentTimeForDistance)
		{
			if (keyValuePair.Value >= num)
			{
				num4 = keyValuePair.Key;
				num5 = keyValuePair.Value;
				if (num2 > 0f)
				{
					num3 = this._segmentTimeForDistance[num2];
					break;
				}
				break;
			}
			else
			{
				num2 = keyValuePair.Key;
			}
		}
		float num6 = num4 - num2;
		float num7 = num5 - num3;
		float num8 = num - num3;
		t = num2 + num8 / num7 * num6;
		return this.getPoint(t);
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x000137EC File Offset: 0x000119EC
	public void reverseNodes()
	{
		this._nodes.Reverse();
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void drawGizmos()
	{
	}

	// Token: 0x0400028F RID: 655
	protected List<Vector3> _nodes;

	// Token: 0x04000290 RID: 656
	protected float _pathLength;

	// Token: 0x04000291 RID: 657
	protected int totalSubdivisionsPerNodeForLookupTable = 5;

	// Token: 0x04000292 RID: 658
	protected Dictionary<float, float> _segmentTimeForDistance;
}
