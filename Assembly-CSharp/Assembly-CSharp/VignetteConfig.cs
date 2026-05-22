using System;
using UnityEngine;

// Token: 0x020002FA RID: 762
public class VignetteConfig : MonoBehaviour
{
	// Token: 0x06002010 RID: 8208 RVA: 0x000D22DE File Offset: 0x000D04DE
	private void Awake()
	{
		VignetteConfig.s_instance = this;
	}

	// Token: 0x06002011 RID: 8209 RVA: 0x000D22E6 File Offset: 0x000D04E6
	public static float GetStrength(float t)
	{
		return VignetteConfig.s_instance.strength.Evaluate(t * 0.5f);
	}

	// Token: 0x170007ED RID: 2029
	// (get) Token: 0x06002012 RID: 8210 RVA: 0x000D22FE File Offset: 0x000D04FE
	public static float StrengthScale
	{
		get
		{
			if (!Profile.Instance.IsNightModeOn)
			{
				return VignetteConfig.s_instance.dayStrengthScale;
			}
			return VignetteConfig.s_instance.nightStrengthScale;
		}
	}

	// Token: 0x040015A2 RID: 5538
	[Tooltip("How strong the vignette is. 0 is off, 0.5 is standard visibility, 1.0 is maximum (during game over).")]
	public AnimationCurve strength;

	// Token: 0x040015A3 RID: 5539
	public float dayStrengthScale = 2f;

	// Token: 0x040015A4 RID: 5540
	public float nightStrengthScale = 1f;

	// Token: 0x040015A5 RID: 5541
	private static VignetteConfig s_instance;
}
