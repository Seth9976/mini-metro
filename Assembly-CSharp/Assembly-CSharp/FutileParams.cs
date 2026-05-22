using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class FutileParams
{
	// Token: 0x0600013B RID: 315 RVA: 0x00008B4C File Offset: 0x00006D4C
	public FutileParams(bool supportsLandscapeLeft, bool supportsLandscapeRight, bool supportsPortrait, bool supportsPortraitUpsideDown, bool supportsAutoRotation)
	{
		this.supportsLandscapeLeft = supportsLandscapeLeft;
		this.supportsLandscapeRight = supportsLandscapeRight;
		this.supportsPortrait = supportsPortrait;
		this.supportsPortraitUpsideDown = supportsPortraitUpsideDown;
		this.supportsAutoRotation = supportsAutoRotation;
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00008BB8 File Offset: 0x00006DB8
	public FResolutionLevel AddResolutionLevel(float maxLength, float displayScale, float resourceScale, string resourceSuffix)
	{
		FResolutionLevel fresolutionLevel = new FResolutionLevel();
		fresolutionLevel.maxLength = maxLength;
		fresolutionLevel.displayScale = displayScale;
		fresolutionLevel.resourceScale = resourceScale;
		fresolutionLevel.resourceSuffix = resourceSuffix;
		bool flag = false;
		for (int i = 0; i < this.resLevels.Count; i++)
		{
			if (fresolutionLevel.maxLength < this.resLevels[i].maxLength)
			{
				this.resLevels.Insert(i, fresolutionLevel);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			this.resLevels.Add(fresolutionLevel);
		}
		return fresolutionLevel;
	}

	// Token: 0x040000F6 RID: 246
	public List<FResolutionLevel> resLevels = new List<FResolutionLevel>();

	// Token: 0x040000F7 RID: 247
	public Vector2 origin = new Vector2(0.5f, 0.5f);

	// Token: 0x040000F8 RID: 248
	public bool useSingleOrientation;

	// Token: 0x040000F9 RID: 249
	public ScreenOrientation singleOrientation;

	// Token: 0x040000FA RID: 250
	public bool supportsLandscapeLeft;

	// Token: 0x040000FB RID: 251
	public bool supportsLandscapeRight;

	// Token: 0x040000FC RID: 252
	public bool supportsPortrait;

	// Token: 0x040000FD RID: 253
	public bool supportsPortraitUpsideDown;

	// Token: 0x040000FE RID: 254
	public bool supportsAutoRotation;

	// Token: 0x040000FF RID: 255
	public Color backgroundColor = Color.black;

	// Token: 0x04000100 RID: 256
	public bool shouldLerpToNearestResolutionLevel = true;
}
