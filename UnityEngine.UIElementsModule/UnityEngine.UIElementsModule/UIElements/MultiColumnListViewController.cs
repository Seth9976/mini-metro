using System;
using System.Collections.Generic;
using UnityEngine.UIElements.Internal;

namespace UnityEngine.UIElements
{
	// Token: 0x02000033 RID: 51
	public class MultiColumnListViewController : BaseListViewController
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00007670 File Offset: 0x00005870
		public MultiColumnController columnController
		{
			get
			{
				return this.m_ColumnController;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00007678 File Offset: 0x00005878
		internal MultiColumnCollectionHeader header
		{
			get
			{
				MultiColumnController columnController = this.m_ColumnController;
				return (columnController != null) ? columnController.header : null;
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000768C File Offset: 0x0000588C
		public MultiColumnListViewController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns)
		{
			this.m_ColumnController = new MultiColumnController(columns, sortDescriptions, sortedColumns);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000076A4 File Offset: 0x000058A4
		internal override void InvokeMakeItem(ReusableCollectionItem reusableItem)
		{
			ReusableMultiColumnListViewItem reusableMultiColumnListViewItem = reusableItem as ReusableMultiColumnListViewItem;
			bool flag = reusableMultiColumnListViewItem != null;
			if (flag)
			{
				reusableMultiColumnListViewItem.Init(this.MakeItem(), this.m_ColumnController.header.columns, base.baseListView.reorderMode == ListViewReorderMode.Animated);
				base.PostInitRegistration(reusableMultiColumnListViewItem);
			}
			else
			{
				base.InvokeMakeItem(reusableItem);
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007704 File Offset: 0x00005904
		protected override VisualElement MakeItem()
		{
			return this.m_ColumnController.MakeItem();
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00007721 File Offset: 0x00005921
		protected override void BindItem(VisualElement element, int index)
		{
			this.m_ColumnController.BindItem<object>(element, index, this.GetItemForIndex(index));
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007739 File Offset: 0x00005939
		protected override void UnbindItem(VisualElement element, int index)
		{
			this.m_ColumnController.UnbindItem(element, index);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000774A File Offset: 0x0000594A
		protected override void DestroyItem(VisualElement element)
		{
			this.m_ColumnController.DestroyItem(element);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000775A File Offset: 0x0000595A
		protected override void PrepareView()
		{
			this.m_ColumnController.PrepareView(base.view);
			base.baseListView.reorderModeChanged += this.UpdateReorderClassList;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00007787 File Offset: 0x00005987
		public override void Dispose()
		{
			base.baseListView.reorderModeChanged -= this.UpdateReorderClassList;
			this.m_ColumnController.Dispose();
			this.m_ColumnController = null;
			base.Dispose();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000077BC File Offset: 0x000059BC
		private void UpdateReorderClassList()
		{
			this.m_ColumnController.header.EnableInClassList(MultiColumnCollectionHeader.reorderableUssClassName, base.baseListView.reorderable && base.baseListView.reorderMode == ListViewReorderMode.Animated);
		}

		// Token: 0x040000AA RID: 170
		private MultiColumnController m_ColumnController;
	}
}
