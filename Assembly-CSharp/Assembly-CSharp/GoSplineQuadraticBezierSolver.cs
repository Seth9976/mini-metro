using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class GoSplineQuadraticBezierSolver : AbstractGoSplineSolver
{
	// Token: 0x06000496 RID: 1174 RVA: 0x00013A7F File Offset: 0x00011C7F
	public GoSplineQuadraticBezierSolver(List<Vector3> nodes)
	{
		this._nodes = nodes;
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x00013EC0 File Offset: 0x000120C0
	protected float quadBezierLength(Vector3 startPoint, Vector3 controlPoint, Vector3 endPoint)
	{
		Vector3[] array = new Vector3[]
		{
			controlPoint - startPoint,
			startPoint - 2f * controlPoint + endPoint
		};
		float num9;
		if (array[1] != Vector3.zero)
		{
			float num = 4f * Vector3.Dot(array[1], array[1]);
			float num2 = 8f * Vector3.Dot(array[0], array[1]);
			float num3 = 4f * Vector3.Dot(array[0], array[0]);
			float num4 = 4f * num3 * num - num2 * num2;
			float num5 = 2f * num + num2;
			float num6 = num + num2 + num3;
			float num7 = 0.25f / num;
			float num8 = num4 / (8f * Mathf.Pow(num, 1.5f));
			num9 = num7 * (num5 * Mathf.Sqrt(num6) - num2 * Mathf.Sqrt(num3)) + num8 * (Mathf.Log(2f * Mathf.Sqrt(num * num6) + num5) - Mathf.Log(2f * Mathf.Sqrt(num * num3) + num2));
		}
		else
		{
			num9 = 2f * array[0].magnitude;
		}
		return num9;
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void closePath()
	{
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x00014004 File Offset: 0x00012204
	public override Vector3 getPoint(float t)
	{
		float num = 1f - t;
		return num * num * this._nodes[0] + 2f * num * t * this._nodes[1] + t * t * this._nodes[2];
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x00014068 File Offset: 0x00012268
	public override void drawGizmos()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(this._nodes[0], this._nodes[1]);
		Gizmos.DrawLine(this._nodes[1], this._nodes[2]);
		Gizmos.color = color;
	}
}
