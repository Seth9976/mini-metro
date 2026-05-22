using System;
using UnityEngine;

// Token: 0x0200013E RID: 318
public class TweenKeyframe
{
	// Token: 0x06000D79 RID: 3449 RVA: 0x0004FF20 File Offset: 0x0004E120
	public TweenKeyframe(Vector2 position, float rotation, float scale)
	{
		this.position = position;
		this.rotation = rotation;
		this.scale = scale;
	}

	// Token: 0x0400072F RID: 1839
	public Vector2 position;

	// Token: 0x04000730 RID: 1840
	public float rotation;

	// Token: 0x04000731 RID: 1841
	public float scale;
}
