using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000032 RID: 50
	public class ListViewController : BaseListViewController
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000753F File Offset: 0x0000573F
		protected ListView listView
		{
			get
			{
				return base.view as ListView;
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000754C File Offset: 0x0000574C
		protected override VisualElement MakeItem()
		{
			bool flag = this.listView.makeItem == null;
			VisualElement visualElement;
			if (flag)
			{
				bool flag2 = this.listView.bindItem != null;
				if (flag2)
				{
					throw new NotImplementedException("You must specify makeItem if bindItem is specified.");
				}
				visualElement = new Label();
			}
			else
			{
				visualElement = this.listView.makeItem();
			}
			return visualElement;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000075A8 File Offset: 0x000057A8
		protected override void BindItem(VisualElement element, int index)
		{
			bool flag = this.listView.bindItem == null;
			if (flag)
			{
				bool flag2 = this.listView.makeItem != null;
				if (flag2)
				{
					throw new NotImplementedException("You must specify bindItem if makeItem is specified.");
				}
				Label label = (Label)element;
				object obj = this.listView.itemsSource[index];
				label.text = ((obj != null) ? obj.ToString() : null) ?? "null";
			}
			else
			{
				this.listView.bindItem(element, index);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007630 File Offset: 0x00005830
		protected override void UnbindItem(VisualElement element, int index)
		{
			Action<VisualElement, int> unbindItem = this.listView.unbindItem;
			if (unbindItem != null)
			{
				unbindItem(element, index);
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000764C File Offset: 0x0000584C
		protected override void DestroyItem(VisualElement element)
		{
			Action<VisualElement> destroyItem = this.listView.destroyItem;
			if (destroyItem != null)
			{
				destroyItem(element);
			}
		}
	}
}
