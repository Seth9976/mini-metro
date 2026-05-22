using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000099 RID: 153
public class GoSplineCatmullRomSolver : AbstractGoSplineSolver
{
	// Token: 0x0600048E RID: 1166 RVA: 0x00013A7F File Offset: 0x00011C7F
	public GoSplineCatmullRomSolver(List<Vector3> nodes)
	{
		this._nodes = nodes;
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x00013A90 File Offset: 0x00011C90
	public override void closePath()
	{
		this._nodes.RemoveAt(0);
		this._nodes.RemoveAt(this._nodes.Count - 1);
		if (this._nodes[0] != this._nodes[this._nodes.Count - 1])
		{
			this._nodes.Add(this._nodes[0]);
		}
		float num = Vector3.Distance(this._nodes[0], this._nodes[1]);
		float num2 = Vector3.Distance(this._nodes[0], this._nodes[this._nodes.Count - 2]) / Vector3.Distance(this._nodes[1], this._nodes[0]);
		Vector3 vector = this._nodes[0] + (this._nodes[1] - this._nodes[0]) * num2;
		float num3 = num / Vector3.Distance(this._nodes[this._nodes.Count - 2], this._nodes[0]);
		Vector3 vector2 = this._nodes[0] + (this._nodes[this._nodes.Count - 2] - this._nodes[0]) * num3;
		this._nodes.Insert(0, vector2);
		this._nodes.Add(vector);
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x00013C24 File Offset: 0x00011E24
	public override Vector3 getPoint(float t)
	{
		int num = this._nodes.Count - 3;
		int num2 = Mathf.Min(Mathf.FloorToInt(t * (float)num), num - 1);
		float num3 = t * (float)num - (float)num2;
		Vector3 vector = this._nodes[num2];
		Vector3 vector2 = this._nodes[num2 + 1];
		Vector3 vector3 = this._nodes[num2 + 2];
		Vector3 vector4 = this._nodes[num2 + 3];
		return 0.5f * ((-vector + 3f * vector2 - 3f * vector3 + vector4) * (num3 * num3 * num3) + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * (num3 * num3) + (-vector + vector3) * num3 + 2f * vector2);
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x00013D44 File Offset: 0x00011F44
	public override void drawGizmos()
	{
		if (this._nodes.Count < 2)
		{
			return;
		}
		Color color = Gizmos.color;
		Gizmos.color = new Color(1f, 1f, 1f, 0.3f);
		Gizmos.DrawLine(this._nodes[0], this._nodes[1]);
		Gizmos.DrawLine(this._nodes[this._nodes.Count - 1], this._nodes[this._nodes.Count - 2]);
		Gizmos.color = color;
	}
}
