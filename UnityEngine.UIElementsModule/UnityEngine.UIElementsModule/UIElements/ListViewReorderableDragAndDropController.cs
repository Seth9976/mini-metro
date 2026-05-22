using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000157 RID: 343
	internal class ListViewReorderableDragAndDropController : BaseReorderableDragAndDropController
	{
		// Token: 0x06000971 RID: 2417 RVA: 0x0002BCA6 File Offset: 0x00029EA6
		public ListViewReorderableDragAndDropController(BaseListView view)
			: base(view)
		{
			this.m_ListView = view;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002BCB8 File Offset: 0x00029EB8
		public override DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args)
		{
			bool flag = args.dragAndDropPosition == DragAndDropPosition.OverItem || !this.enableReordering;
			DragVisualMode dragVisualMode;
			if (flag)
			{
				dragVisualMode = DragVisualMode.Rejected;
			}
			else
			{
				dragVisualMode = ((args.dragAndDropData.source == this.m_ListView) ? DragVisualMode.Move : DragVisualMode.Rejected);
			}
			return dragVisualMode;
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0002BD00 File Offset: 0x00029F00
		public override void OnDrop(IListDragAndDropArgs args)
		{
			int insertAtIndex = args.insertAtIndex;
			int num = 0;
			int num2 = 0;
			for (int i = this.m_SortedSelectedIds.Count - 1; i >= 0; i--)
			{
				int num3 = this.m_SortedSelectedIds[i];
				int num4 = this.m_View.viewController.GetIndexForId(num3);
				bool flag = num4 < 0;
				if (!flag)
				{
					int num5 = insertAtIndex - num;
					bool flag2 = num4 >= insertAtIndex;
					if (flag2)
					{
						num4 += num2;
						num2++;
					}
					else
					{
						bool flag3 = num4 < num5;
						if (flag3)
						{
							num++;
							num5--;
						}
					}
					this.m_ListView.viewController.Move(num4, num5);
				}
			}
			bool flag4 = this.m_ListView.selectionType > SelectionType.None;
			if (flag4)
			{
				List<int> list = new List<int>();
				for (int j = 0; j < this.m_SortedSelectedIds.Count; j++)
				{
					list.Add(insertAtIndex - num + j);
				}
				this.m_ListView.SetSelectionWithoutNotify(list);
			}
			else
			{
				this.m_ListView.ClearSelection();
			}
		}

		// Token: 0x0400053E RID: 1342
		protected readonly BaseListView m_ListView;
	}
}
