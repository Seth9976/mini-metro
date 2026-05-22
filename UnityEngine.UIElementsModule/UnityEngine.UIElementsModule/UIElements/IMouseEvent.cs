using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001AF RID: 431
	public interface IMouseEvent
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000B0C RID: 2828
		EventModifiers modifiers { get; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000B0D RID: 2829
		Vector2 mousePosition { get; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000B0E RID: 2830
		Vector2 localMousePosition { get; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000B0F RID: 2831
		Vector2 mouseDelta { get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000B10 RID: 2832
		int clickCount { get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000B11 RID: 2833
		int button { get; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000B12 RID: 2834
		int pressedButtons { get; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000B13 RID: 2835
		bool shiftKey { get; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000B14 RID: 2836
		bool ctrlKey { get; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000B15 RID: 2837
		bool commandKey { get; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000B16 RID: 2838
		bool altKey { get; }
	}
}
