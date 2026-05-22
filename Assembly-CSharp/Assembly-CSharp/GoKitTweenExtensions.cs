using System;
using UnityEngine;

// Token: 0x02000070 RID: 112
public static class GoKitTweenExtensions
{
	// Token: 0x0600034C RID: 844 RVA: 0x0000FC35 File Offset: 0x0000DE35
	public static GoTween eularAnglesTo(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.to(self, duration, new GoTweenConfig().eulerAngles(endValue, isRelative));
	}

	// Token: 0x0600034D RID: 845 RVA: 0x0000FC4A File Offset: 0x0000DE4A
	public static GoTween localEularAnglesTo(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.to(self, duration, new GoTweenConfig().localEulerAngles(endValue, isRelative));
	}

	// Token: 0x0600034E RID: 846 RVA: 0x0000FC5F File Offset: 0x0000DE5F
	public static GoTween positionTo(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.to(self, duration, new GoTweenConfig().position(endValue, isRelative));
	}

	// Token: 0x0600034F RID: 847 RVA: 0x0000FC74 File Offset: 0x0000DE74
	public static GoTween localPositionTo(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.to(self, duration, new GoTweenConfig().localPosition(endValue, isRelative));
	}

	// Token: 0x06000350 RID: 848 RVA: 0x0000FC89 File Offset: 0x0000DE89
	public static GoTween scaleTo(this Transform self, float duration, float endValue, bool isRelative = false)
	{
		return self.scaleTo(duration, new Vector3(endValue, endValue, endValue), isRelative);
	}

	// Token: 0x06000351 RID: 849 RVA: 0x0000FC9B File Offset: 0x0000DE9B
	public static GoTween scaleTo(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.to(self, duration, new GoTweenConfig().scale(endValue, isRelative));
	}

	// Token: 0x06000352 RID: 850 RVA: 0x0000FCB0 File Offset: 0x0000DEB0
	public static GoTween shake(this Transform self, float duration, Vector3 shakeMagnitude, GoShakeType shakeType = GoShakeType.Position, int frameMod = 1, bool useLocalProperties = false)
	{
		return Go.to(self, duration, new GoTweenConfig().shake(shakeMagnitude, shakeType, frameMod, useLocalProperties));
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0000FCC9 File Offset: 0x0000DEC9
	public static GoTween eularAnglesFrom(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.from(self, duration, new GoTweenConfig().eulerAngles(endValue, isRelative));
	}

	// Token: 0x06000354 RID: 852 RVA: 0x0000FCDE File Offset: 0x0000DEDE
	public static GoTween localEularAnglesFrom(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.from(self, duration, new GoTweenConfig().localEulerAngles(endValue, isRelative));
	}

	// Token: 0x06000355 RID: 853 RVA: 0x0000FCF3 File Offset: 0x0000DEF3
	public static GoTween positionFrom(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.from(self, duration, new GoTweenConfig().position(endValue, isRelative));
	}

	// Token: 0x06000356 RID: 854 RVA: 0x0000FD08 File Offset: 0x0000DF08
	public static GoTween localPositionFrom(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.from(self, duration, new GoTweenConfig().localPosition(endValue, isRelative));
	}

	// Token: 0x06000357 RID: 855 RVA: 0x0000FD1D File Offset: 0x0000DF1D
	public static GoTween scaleFrom(this Transform self, float duration, Vector3 endValue, bool isRelative = false)
	{
		return Go.from(self, duration, new GoTweenConfig().scale(endValue, isRelative));
	}

	// Token: 0x06000358 RID: 856 RVA: 0x0000FD32 File Offset: 0x0000DF32
	public static GoTween colorTo(this Material self, float duration, Color endValue, string colorName = "_Color")
	{
		return Go.to(self, duration, new GoTweenConfig().materialColor(endValue, colorName, false));
	}

	// Token: 0x06000359 RID: 857 RVA: 0x0000FD48 File Offset: 0x0000DF48
	public static GoTween colorFrom(this Material self, float duration, Color endValue, string colorName = "_Color")
	{
		return Go.from(self, duration, new GoTweenConfig().materialColor(endValue, colorName, false));
	}
}
