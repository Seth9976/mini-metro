using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class GoSplineCubicBezierSolver : AbstractGoSplineSolver
{
	// Token: 0x06000492 RID: 1170 RVA: 0x00013A7F File Offset: 0x00011C7F
	public GoSplineCubicBezierSolver(List<Vector3> nodes)
	{
		this._nodes = nodes;
	}

	// Token: 0x06000493 RID: 1171 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void closePath()
	{
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x00013DDC File Offset: 0x00011FDC
	public override Vector3 getPoint(float t)
	{
		float num = 1f - t;
		return num * num * num * this._nodes[0] + 3f * num * num * t * this._nodes[2] + 3f * num * t * t * this._nodes[3] + t * t * t * this._nodes[1];
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x00013E64 File Offset: 0x00012064
	public override void drawGizmos()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(this._nodes[0], this._nodes[2]);
		Gizmos.DrawLine(this._nodes[3], this._nodes[1]);
		Gizmos.color = color;
	}
}
