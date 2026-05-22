using System;
using UnityEngine;

// Token: 0x02000054 RID: 84
public class RXCircle
{
	// Token: 0x060002D9 RID: 729 RVA: 0x0000E8A1 File Offset: 0x0000CAA1
	public RXCircle(Vector2 center, float radius)
	{
		this.center = center;
		this.radius = radius;
		this.radiusSquared = radius * radius;
	}

	// Token: 0x060002DA RID: 730 RVA: 0x0000E8C0 File Offset: 0x0000CAC0
	public bool CheckIntersectWithRect(Rect rect)
	{
		return rect.CheckIntersectWithCircle(this);
	}

	// Token: 0x060002DB RID: 731 RVA: 0x0000E8CC File Offset: 0x0000CACC
	public bool CheckIntersectWithCircle(RXCircle circle)
	{
		Vector2 vector = circle.center - this.center;
		float num = (circle.radius + this.radius) * (circle.radius + this.radius);
		return vector.sqrMagnitude <= num;
	}

	// Token: 0x04000197 RID: 407
	public Vector2 center;

	// Token: 0x04000198 RID: 408
	public float radius;

	// Token: 0x04000199 RID: 409
	public float radiusSquared;
}
