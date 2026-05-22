using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000098 RID: 152
public class GoSpline
{
	// Token: 0x170000AC RID: 172
	// (get) Token: 0x0600047B RID: 1147 RVA: 0x00013808 File Offset: 0x00011A08
	// (set) Token: 0x0600047C RID: 1148 RVA: 0x00013810 File Offset: 0x00011A10
	public int currentSegment { get; private set; }

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x0600047D RID: 1149 RVA: 0x00013819 File Offset: 0x00011A19
	// (set) Token: 0x0600047E RID: 1150 RVA: 0x00013821 File Offset: 0x00011A21
	public bool isClosed { get; private set; }

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x0600047F RID: 1151 RVA: 0x0001382A File Offset: 0x00011A2A
	// (set) Token: 0x06000480 RID: 1152 RVA: 0x00013832 File Offset: 0x00011A32
	public GoSplineType splineType { get; private set; }

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000481 RID: 1153 RVA: 0x0001383B File Offset: 0x00011A3B
	public List<Vector3> nodes
	{
		get
		{
			return this._solver.nodes;
		}
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x00013848 File Offset: 0x00011A48
	public GoSpline(List<Vector3> nodes, bool useStraightLines = false)
	{
		if (useStraightLines || nodes.Count == 2)
		{
			this.splineType = GoSplineType.StraightLine;
			this._solver = new GoSplineStraightLineSolver(nodes);
			return;
		}
		if (nodes.Count == 3)
		{
			this.splineType = GoSplineType.QuadraticBezier;
			this._solver = new GoSplineQuadraticBezierSolver(nodes);
			return;
		}
		if (nodes.Count == 4)
		{
			this.splineType = GoSplineType.CubicBezier;
			this._solver = new GoSplineCubicBezierSolver(nodes);
			return;
		}
		this.splineType = GoSplineType.CatmullRom;
		this._solver = new GoSplineCatmullRomSolver(nodes);
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x000138C8 File Offset: 0x00011AC8
	public GoSpline(Vector3[] nodes, bool useStraightLines = false)
		: this(new List<Vector3>(nodes), useStraightLines)
	{
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x000138D8 File Offset: 0x00011AD8
	public static List<Vector3> bytesToVector3List(byte[] bytes)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < bytes.Length; i += 12)
		{
			Vector3 vector = new Vector3(BitConverter.ToSingle(bytes, i), BitConverter.ToSingle(bytes, i + 4), BitConverter.ToSingle(bytes, i + 8));
			list.Add(vector);
		}
		return list;
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x00013922 File Offset: 0x00011B22
	public Vector3 getLastNode()
	{
		return this._solver.nodes[this._solver.nodes.Count];
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x00013944 File Offset: 0x00011B44
	public void buildPath()
	{
		this._solver.buildPath();
	}

	// Token: 0x06000487 RID: 1159 RVA: 0x00013951 File Offset: 0x00011B51
	private Vector3 getPoint(float t)
	{
		return this._solver.getPoint(t);
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x00013960 File Offset: 0x00011B60
	public Vector3 getPointOnPath(float t)
	{
		if (t < 0f || t > 1f)
		{
			if (this.isClosed)
			{
				if (t < 0f)
				{
					t += 1f;
				}
				else
				{
					t -= 1f;
				}
			}
			else
			{
				t = Mathf.Clamp01(t);
			}
		}
		return this._solver.getPointOnPath(t);
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x000139B7 File Offset: 0x00011BB7
	public void closePath()
	{
		if (this.isClosed)
		{
			return;
		}
		this.isClosed = true;
		this._solver.closePath();
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x000139D4 File Offset: 0x00011BD4
	public void reverseNodes()
	{
		if (!this._isReversed)
		{
			this._solver.reverseNodes();
			this._isReversed = true;
		}
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x000139F0 File Offset: 0x00011BF0
	public void unreverseNodes()
	{
		if (this._isReversed)
		{
			this._solver.reverseNodes();
			this._isReversed = false;
		}
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x00013A0C File Offset: 0x00011C0C
	public void drawGizmos(float resolution)
	{
		this._solver.drawGizmos();
		Vector3 vector = this._solver.getPoint(0f);
		resolution *= (float)this._solver.nodes.Count;
		int num = 1;
		while ((float)num <= resolution)
		{
			float num2 = (float)num / resolution;
			Vector3 point = this._solver.getPoint(num2);
			Gizmos.DrawLine(point, vector);
			vector = point;
			num++;
		}
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x00013A70 File Offset: 0x00011C70
	public static void drawGizmos(Vector3[] path, float resolution = 50f)
	{
		new GoSpline(path, false).drawGizmos(resolution);
	}

	// Token: 0x04000296 RID: 662
	private bool _isReversed;

	// Token: 0x04000297 RID: 663
	private AbstractGoSplineSolver _solver;
}
