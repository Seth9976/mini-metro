using System;

namespace UnityEngine.UI
{
	// Token: 0x02000047 RID: 71
	[AddComponentMenu("Layout/Vertical Layout Group", 151)]
	public class VerticalLayoutGroup : HorizontalOrVerticalLayoutGroup
	{
		// Token: 0x06000302 RID: 770 RVA: 0x0000CF55 File Offset: 0x0000B155
		protected VerticalLayoutGroup()
		{
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000E524 File Offset: 0x0000C724
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			base.CalcAlongAxis(0, true);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000E534 File Offset: 0x0000C734
		public override void CalculateLayoutInputVertical()
		{
			base.CalcAlongAxis(1, true);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000E53E File Offset: 0x0000C73E
		public override void SetLayoutHorizontal()
		{
			base.SetChildrenAlongAxis(0, true);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000E548 File Offset: 0x0000C748
		public override void SetLayoutVertical()
		{
			base.SetChildrenAlongAxis(1, true);
		}
	}
}
