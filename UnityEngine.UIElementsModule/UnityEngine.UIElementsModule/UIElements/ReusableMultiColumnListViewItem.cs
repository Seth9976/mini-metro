using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000041 RID: 65
	internal class ReusableMultiColumnListViewItem : ReusableListViewItem
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000A6F2 File Offset: 0x000088F2
		public override VisualElement rootElement
		{
			get
			{
				return base.bindableElement;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00002F4A File Offset: 0x0000114A
		public override void Init(VisualElement item)
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000AC84 File Offset: 0x00008E84
		public void Init(VisualElement container, Columns columns, bool usesAnimatedDrag)
		{
			int num = 0;
			base.bindableElement = container;
			foreach (Column column in columns.visibleList)
			{
				bool flag = columns.IsPrimary(column);
				if (flag)
				{
					VisualElement visualElement = container[num];
					VisualElement visualElement2 = visualElement.GetProperty(MultiColumnController.bindableElementPropertyName) as VisualElement;
					base.UpdateHierarchy(visualElement, visualElement2, usesAnimatedDrag);
					break;
				}
				num++;
			}
		}
	}
}
