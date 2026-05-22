using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000382 RID: 898
	public class VisualElementFocusChangeDirection : FocusChangeDirection
	{
		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x000665B4 File Offset: 0x000647B4
		public static FocusChangeDirection left
		{
			get
			{
				return VisualElementFocusChangeDirection.s_Left;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x000665BB File Offset: 0x000647BB
		public static FocusChangeDirection right
		{
			get
			{
				return VisualElementFocusChangeDirection.s_Right;
			}
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00035E81 File Offset: 0x00034081
		protected VisualElementFocusChangeDirection(int value)
			: base(value)
		{
		}

		// Token: 0x04000C30 RID: 3120
		private static readonly VisualElementFocusChangeDirection s_Left = new VisualElementFocusChangeDirection(FocusChangeDirection.lastValue + 1);

		// Token: 0x04000C31 RID: 3121
		private static readonly VisualElementFocusChangeDirection s_Right = new VisualElementFocusChangeDirection(FocusChangeDirection.lastValue + 2);
	}
}
