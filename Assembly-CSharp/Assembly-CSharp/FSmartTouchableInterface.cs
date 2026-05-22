using System;

// Token: 0x0200002E RID: 46
public interface FSmartTouchableInterface : FCapturedTouchableInterface
{
	// Token: 0x06000123 RID: 291
	bool HandleSmartTouchBegan(int touchIndex, FTouch touch);

	// Token: 0x06000124 RID: 292
	void HandleSmartTouchMoved(int touchIndex, FTouch touch);

	// Token: 0x06000125 RID: 293
	void HandleSmartTouchEnded(int touchIndex, FTouch touch);

	// Token: 0x06000126 RID: 294
	void HandleSmartTouchCanceled(int touchIndex, FTouch touch);
}
