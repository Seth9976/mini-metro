using System;

// Token: 0x0200004B RID: 75
public static class RXGoKitExtensions
{
	// Token: 0x0600029A RID: 666 RVA: 0x0000DC05 File Offset: 0x0000BE05
	public static GoTweenConfig floatProp(this GoTweenConfig config, string propName, float propValue)
	{
		return config.floatProp(propName, propValue, false);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0000DC10 File Offset: 0x0000BE10
	public static GoTweenConfig removeWhenComplete(this GoTweenConfig config)
	{
		config.onComplete(new Action<AbstractGoTween>(RXGoKitExtensions.HandleRemoveWhenDoneTweenComplete));
		return config;
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0000DC26 File Offset: 0x0000BE26
	private static void HandleRemoveWhenDoneTweenComplete(AbstractGoTween tween)
	{
		((tween as GoTween).target as FNode).RemoveFromContainer();
	}
}
