using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E2 RID: 482
	public static class PointerId
	{
		// Token: 0x0400062B RID: 1579
		public static readonly int maxPointers = 32;

		// Token: 0x0400062C RID: 1580
		public static readonly int invalidPointerId = -1;

		// Token: 0x0400062D RID: 1581
		public static readonly int mousePointerId = 0;

		// Token: 0x0400062E RID: 1582
		public static readonly int touchPointerIdBase = 1;

		// Token: 0x0400062F RID: 1583
		public static readonly int touchPointerCount = 20;

		// Token: 0x04000630 RID: 1584
		public static readonly int penPointerIdBase = PointerId.touchPointerIdBase + PointerId.touchPointerCount;

		// Token: 0x04000631 RID: 1585
		public static readonly int penPointerCount = 2;

		// Token: 0x04000632 RID: 1586
		internal static readonly int[] hoveringPointers = new int[] { PointerId.mousePointerId };
	}
}
