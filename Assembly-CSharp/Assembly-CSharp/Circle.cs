using System;
using UnityEngine;

// Token: 0x02000227 RID: 551
public struct Circle
{
	// Token: 0x06001865 RID: 6245 RVA: 0x000A5E38 File Offset: 0x000A4038
	public Circle(Vector2 origin, float radius)
	{
		this.origin = origin;
		this.radius = radius;
	}

	// Token: 0x1700069E RID: 1694
	// (get) Token: 0x06001866 RID: 6246 RVA: 0x000A5E48 File Offset: 0x000A4048
	public Vector2 Origin
	{
		get
		{
			return this.origin;
		}
	}

	// Token: 0x1700069F RID: 1695
	// (get) Token: 0x06001867 RID: 6247 RVA: 0x000A5E50 File Offset: 0x000A4050
	public float Radius
	{
		get
		{
			return this.radius;
		}
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x000A5E58 File Offset: 0x000A4058
	public override string ToString()
	{
		return string.Format("[Line: Origin={0}, Radius={1}]", this.origin, this.radius);
	}

	// Token: 0x04000E9C RID: 3740
	private Vector2 origin;

	// Token: 0x04000E9D RID: 3741
	private float radius;
}
