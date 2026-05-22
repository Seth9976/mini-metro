using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200006B RID: 107
	public class Box : VisualElement
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x00012D1A File Offset: 0x00010F1A
		public Box()
		{
			base.AddToClassList(Box.ussClassName);
		}

		// Token: 0x040001F8 RID: 504
		public static readonly string ussClassName = "unity-box";

		// Token: 0x0200006C RID: 108
		public new class UxmlFactory : UxmlFactory<Box>
		{
		}
	}
}
