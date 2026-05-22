using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E1 RID: 481
	public static class PointerType
	{
		// Token: 0x06000C01 RID: 3073 RVA: 0x000328C8 File Offset: 0x00030AC8
		internal static string GetPointerType(int pointerId)
		{
			bool flag = pointerId == PointerId.mousePointerId;
			string text;
			if (flag)
			{
				text = PointerType.mouse;
			}
			else
			{
				bool flag2 = pointerId == PointerId.penPointerIdBase;
				if (flag2)
				{
					text = PointerType.pen;
				}
				else
				{
					text = PointerType.touch;
				}
			}
			return text;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00032908 File Offset: 0x00030B08
		internal static bool IsDirectManipulationDevice(string pointerType)
		{
			return pointerType == PointerType.touch || pointerType == PointerType.pen;
		}

		// Token: 0x04000627 RID: 1575
		public static readonly string mouse = "mouse";

		// Token: 0x04000628 RID: 1576
		public static readonly string touch = "touch";

		// Token: 0x04000629 RID: 1577
		public static readonly string pen = "pen";

		// Token: 0x0400062A RID: 1578
		public static readonly string unknown = "";
	}
}
