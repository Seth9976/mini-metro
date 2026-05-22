using System;
using UnityEngine;

// Token: 0x0200011C RID: 284
public class DuplicateStation : LinkError
{
	// Token: 0x06000BF4 RID: 3060 RVA: 0x0004839A File Offset: 0x0004659A
	public DuplicateStation(Station station)
		: base(AssetType.None, 0f)
	{
		this.station = station;
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x000483AF File Offset: 0x000465AF
	public static Type Type
	{
		get
		{
			return typeof(DuplicateStation);
		}
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x000483BB File Offset: 0x000465BB
	protected override Vector2 PositionOffset
	{
		get
		{
			return new Vector2(50f, 20f);
		}
	}
}
