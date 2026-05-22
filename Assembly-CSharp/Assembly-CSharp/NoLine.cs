using System;
using UnityEngine;

// Token: 0x0200011F RID: 287
public class NoLine : LinkError
{
	// Token: 0x06000C0E RID: 3086 RVA: 0x0004883D File Offset: 0x00046A3D
	public NoLine(Vector2 position)
		: base(AssetType.Line, 0f)
	{
		this.position = position;
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00048852 File Offset: 0x00046A52
	public static Type Type
	{
		get
		{
			return typeof(NoLine);
		}
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x00004B87 File Offset: 0x00002D87
	protected override void OnShow(City city)
	{
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x00004B87 File Offset: 0x00002D87
	protected override void OnHide(City city)
	{
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x06000C12 RID: 3090 RVA: 0x000483BB File Offset: 0x000465BB
	protected override Vector2 PositionOffset
	{
		get
		{
			return new Vector2(50f, 20f);
		}
	}
}
