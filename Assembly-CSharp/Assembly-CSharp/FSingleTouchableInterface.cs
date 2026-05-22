using System;

// Token: 0x0200002C RID: 44
public interface FSingleTouchableInterface : FCapturedTouchableInterface
{
	// Token: 0x0600011E RID: 286
	bool HandleSingleTouchBegan(FTouch touch);

	// Token: 0x0600011F RID: 287
	void HandleSingleTouchMoved(FTouch touch);

	// Token: 0x06000120 RID: 288
	void HandleSingleTouchEnded(FTouch touch);

	// Token: 0x06000121 RID: 289
	void HandleSingleTouchCanceled(FTouch touch);
}
