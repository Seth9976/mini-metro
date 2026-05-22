using System;

// Token: 0x02000187 RID: 391
public interface FBrush
{
	// Token: 0x0600117B RID: 4475
	FGeo Stroke(FPath path, FStrokePosition strokePosition, FStrokeAlphaFringeGeneration alphaFringeGeneration, bool indexGeo, float previouslyStrokedLength = 0f);
}
