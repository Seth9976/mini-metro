using System;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class FPWorld : MonoBehaviour
{
	// Token: 0x06000286 RID: 646 RVA: 0x0000AB81 File Offset: 0x00008D81
	private FPWorld()
	{
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0000D727 File Offset: 0x0000B927
	public static FPWorld Create(float metersToPointsRatio)
	{
		FPWorld.instance = new GameObject("FPWorld Root").AddComponent<FPWorld>();
		FPWorld.instance.Init(metersToPointsRatio);
		return FPWorld.instance;
	}

	// Token: 0x06000288 RID: 648 RVA: 0x0000D74D File Offset: 0x0000B94D
	protected void Init(float metersToPointsRatio)
	{
		FPhysics.METERS_TO_POINTS = metersToPointsRatio;
		FPhysics.POINTS_TO_METERS = 1f / metersToPointsRatio;
	}

	// Token: 0x04000189 RID: 393
	public static FPWorld instance;
}
