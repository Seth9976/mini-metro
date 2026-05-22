using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000042 RID: 66
	internal class ReusableMultiColumnTreeViewItem : ReusableTreeViewItem
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000A6F2 File Offset: 0x000088F2
		public override VisualElement rootElement
		{
			get
			{
				return base.bindableElement;
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002F4A File Offset: 0x0000114A
		public override void Init(VisualElement item)
		{
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000AD20 File Offset: 0x00008F20
		public void Init(VisualElement container, Columns columns)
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
					base.InitExpandHierarchy(visualElement, visualElement2);
					break;
				}
				num++;
			}
		}
	}
}
