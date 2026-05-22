using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E3 RID: 483
	public interface IPointerEvent
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000C05 RID: 3077
		int pointerId { get; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000C06 RID: 3078
		string pointerType { get; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000C07 RID: 3079
		bool isPrimary { get; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000C08 RID: 3080
		int button { get; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000C09 RID: 3081
		int pressedButtons { get; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000C0A RID: 3082
		Vector3 position { get; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000C0B RID: 3083
		Vector3 localPosition { get; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000C0C RID: 3084
		Vector3 deltaPosition { get; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000C0D RID: 3085
		float deltaTime { get; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000C0E RID: 3086
		int clickCount { get; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000C0F RID: 3087
		float pressure { get; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000C10 RID: 3088
		float tangentialPressure { get; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000C11 RID: 3089
		float altitudeAngle { get; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000C12 RID: 3090
		float azimuthAngle { get; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000C13 RID: 3091
		float twist { get; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000C14 RID: 3092
		Vector2 tilt { get; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000C15 RID: 3093
		PenStatus penStatus { get; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000C16 RID: 3094
		Vector2 radius { get; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000C17 RID: 3095
		Vector2 radiusVariance { get; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000C18 RID: 3096
		EventModifiers modifiers { get; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000C19 RID: 3097
		bool shiftKey { get; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000C1A RID: 3098
		bool ctrlKey { get; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000C1B RID: 3099
		bool commandKey { get; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000C1C RID: 3100
		bool altKey { get; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000C1D RID: 3101
		bool actionKey { get; }
	}
}
