using System;
using UnityEngine;

// Token: 0x02000189 RID: 393
public static class FContainerExtensions
{
	// Token: 0x06001181 RID: 4481 RVA: 0x000641EF File Offset: 0x000623EF
	public static void ScaleIn(this FContainer container, float duration, float delay = 0f)
	{
		container.scale = 0f;
		Go.to(container, duration, new GoTweenConfig().floatProp("scale", 1f, false).setEaseType(GoEaseType.ElasticOut).setDelay(delay));
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x00064226 File Offset: 0x00062426
	public static void ScaleOut(this FContainer container, float duration, float delay = 0f)
	{
		Go.to(container, duration, new GoTweenConfig().floatProp("scale", 0f, false).setEaseType(GoEaseType.BackIn).setDelay(delay)
			.removeWhenComplete());
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x00064257 File Offset: 0x00062457
	public static void ScaleTo(this FContainer container, float target, float duration)
	{
		Go.to(container, duration, new GoTweenConfig().floatProp("scale", target, false).setEaseType(GoEaseType.ElasticOut));
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x00064279 File Offset: 0x00062479
	public static void FadeIn(this FContainer container, float duration, float delay = 0f)
	{
		container.alpha = 0;
		Go.to(container, duration, new GoTweenConfig().intProp("alpha", 255, false).setDelay(delay));
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x000642A5 File Offset: 0x000624A5
	public static void FadeOut(this FContainer container, float duration, float delay = 0f)
	{
		Go.to(container, duration, new GoTweenConfig().intProp("alpha", 0, false).setDelay(delay).removeWhenComplete());
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x000642CB File Offset: 0x000624CB
	public static GoTween TweenToColor(this FContainer container, Color32 color, float duration)
	{
		return Go.to(container, duration, new GoTweenConfig().color32Prop("Color", color, false).setEaseType(GoEaseType.SineInOut));
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x000642EB File Offset: 0x000624EB
	public static void TranslateOn(this FContainer container, Vector2 position, float duration)
	{
		Go.to(container, duration, new GoTweenConfig().floatProp("x", position.x, false).floatProp("y", position.y, false).setEaseType(GoEaseType.ElasticOut));
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x00064324 File Offset: 0x00062524
	public static void TranslateOff(this FContainer container, Vector2 position, float duration, bool remove = false)
	{
		GoTweenConfig goTweenConfig = new GoTweenConfig().floatProp("x", position.x, false).floatProp("y", position.y, false).setEaseType(GoEaseType.BackIn);
		if (remove)
		{
			goTweenConfig.removeWhenComplete();
		}
		Go.to(container, duration, goTweenConfig);
	}
}
