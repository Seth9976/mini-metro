using System;
using UnityEngine;

// Token: 0x0200011E RID: 286
public class NoCrossing : LinkError
{
	// Token: 0x06000C0C RID: 3084 RVA: 0x0004881C File Offset: 0x00046A1C
	public NoCrossing(Vector2 position)
		: base(AssetType.Crossing, 0f)
	{
		this.position = position;
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00048831 File Offset: 0x00046A31
	public static Type Type
	{
		get
		{
			return typeof(NoCrossing);
		}
	}
}
