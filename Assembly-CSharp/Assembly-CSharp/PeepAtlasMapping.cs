using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000141 RID: 321
public class PeepAtlasMapping
{
	// Token: 0x170003C8 RID: 968
	// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x00051256 File Offset: 0x0004F456
	public int PeepMappingsCount
	{
		get
		{
			return this._types.Count;
		}
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x00051264 File Offset: 0x0004F464
	public PeepAtlasMapping()
	{
		this._types = new List<StationType>
		{
			StationType.CIRCLE,
			StationType.SQUARE,
			StationType.TRIANGLE,
			StationType.CROSS,
			StationType.DIAMOND,
			StationType.EGG,
			StationType.GEM,
			StationType.PENTAGON,
			StationType.WEDGE,
			StationType.STAR
		};
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x000512D8 File Offset: 0x0004F4D8
	public int GetIndexFromType(StationType type)
	{
		return this._types.FindIndex((StationType x) => x == type);
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x00051309 File Offset: 0x0004F509
	public StationType GetTypeFromIndex(int index)
	{
		if (index > this._types.Count)
		{
			return StationType.NONE;
		}
		return this._types[index];
	}

	// Token: 0x0400075D RID: 1885
	private List<StationType> _types;

	// Token: 0x0400075E RID: 1886
	private List<Color> _debug;
}
