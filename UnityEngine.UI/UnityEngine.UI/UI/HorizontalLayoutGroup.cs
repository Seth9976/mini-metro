using System;

namespace UnityEngine.UI
{
	// Token: 0x02000039 RID: 57
	[AddComponentMenu("Layout/Horizontal Layout Group", 150)]
	public class HorizontalLayoutGroup : HorizontalOrVerticalLayoutGroup
	{
		// Token: 0x06000267 RID: 615 RVA: 0x0000CF55 File Offset: 0x0000B155
		protected HorizontalLayoutGroup()
		{
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CF5D File Offset: 0x0000B15D
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			base.CalcAlongAxis(0, false);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CF6D File Offset: 0x0000B16D
		public override void CalculateLayoutInputVertical()
		{
			base.CalcAlongAxis(1, false);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CF77 File Offset: 0x0000B177
		public override void SetLayoutHorizontal()
		{
			base.SetChildrenAlongAxis(0, false);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000CF81 File Offset: 0x0000B181
		public override void SetLayoutVertical()
		{
			base.SetChildrenAlongAxis(1, false);
		}
	}
}
