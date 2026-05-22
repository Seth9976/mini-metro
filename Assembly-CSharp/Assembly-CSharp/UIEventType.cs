using System;

// Token: 0x020000C1 RID: 193
[Flags]
public enum UIEventType
{
	// Token: 0x04000393 RID: 915
	None = 0,
	// Token: 0x04000394 RID: 916
	MouseOver = 1,
	// Token: 0x04000395 RID: 917
	MouseOut = 2,
	// Token: 0x04000396 RID: 918
	MouseDown = 4,
	// Token: 0x04000397 RID: 919
	MouseUp = 8,
	// Token: 0x04000398 RID: 920
	Click = 16,
	// Token: 0x04000399 RID: 921
	CheckboxChecked = 32,
	// Token: 0x0400039A RID: 922
	CheckboxUnchecked = 64,
	// Token: 0x0400039B RID: 923
	LockPinned = 128,
	// Token: 0x0400039C RID: 924
	LockUnpinned = 256,
	// Token: 0x0400039D RID: 925
	Transition = 512,
	// Token: 0x0400039E RID: 926
	ScreenTransitionIn = 1024,
	// Token: 0x0400039F RID: 927
	ScreenTransitionOut = 2048,
	// Token: 0x040003A0 RID: 928
	AssetPanelUp = 4096,
	// Token: 0x040003A1 RID: 929
	AssetPanelDown = 8192,
	// Token: 0x040003A2 RID: 930
	AssetPulse = 16384,
	// Token: 0x040003A3 RID: 931
	CitySelected = 32768
}
