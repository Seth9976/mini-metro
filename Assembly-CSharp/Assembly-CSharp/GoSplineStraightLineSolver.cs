using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200009C RID: 156
public class GoSplineStraightLineSolver : AbstractGoSplineSolver
{
	// Token: 0x0600049B RID: 1179 RVA: 0x00013A7F File Offset: 0x00011C7F
	public GoSplineStraightLineSolver(List<Vector3> nodes)
	{
		this._nodes = nodes;
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x000140C4 File Offset: 0x000122C4
	public override void buildPath()
	{
		if (this._nodes.Count < 3)
		{
			return;
		}
		this._segmentStartLocations = new Dictionary<int, float>(this._nodes.Count - 2);
		this._segmentDistances = new Dictionary<int, float>(this._nodes.Count - 1);
		for (int i = 0; i < this._nodes.Count - 1; i++)
		{
			float num = Vector3.Distance(this._nodes[i], this._nodes[i + 1]);
			this._segmentDistances.Add(i, num);
			this._pathLength += num;
		}
		float num2 = 0f;
		for (int j = 0; j < this._segmentDistances.Count - 1; j++)
		{
			num2 += this._segmentDistances[j];
			this._segmentStartLocations.Add(j + 1, num2 / this._pathLength);
		}
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x000141A8 File Offset: 0x000123A8
	public override void closePath()
	{
		if (this._nodes[0] != this._nodes[this._nodes.Count - 1])
		{
			this._nodes.Add(this._nodes[0]);
		}
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x000141F7 File Offset: 0x000123F7
	public override Vector3 getPoint(float t)
	{
		return this.getPointOnPath(t);
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00014200 File Offset: 0x00012400
	public override Vector3 getPointOnPath(float t)
	{
		if (this._nodes.Count < 3)
		{
			return Vector3.Lerp(this._nodes[0], this._nodes[1], t);
		}
		this._currentSegment = 0;
		foreach (KeyValuePair<int, float> keyValuePair in this._segmentStartLocations)
		{
			if (keyValuePair.Value >= t)
			{
				break;
			}
			this._currentSegment = keyValuePair.Key;
		}
		float num = t * this._pathLength;
		for (int i = this._currentSegment - 1; i >= 0; i--)
		{
			num -= this._segmentDistances[i];
		}
		return Vector3.Lerp(this._nodes[this._currentSegment], this._nodes[this._currentSegment + 1], num / this._segmentDistances[this._currentSegment]);
	}

	// Token: 0x04000298 RID: 664
	private Dictionary<int, float> _segmentStartLocations;

	// Token: 0x04000299 RID: 665
	private Dictionary<int, float> _segmentDistances;

	// Token: 0x0400029A RID: 666
	private int _currentSegment;
}
