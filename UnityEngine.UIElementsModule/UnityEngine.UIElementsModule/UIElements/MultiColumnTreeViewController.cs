using System;
using System.Collections.Generic;
using UnityEngine.UIElements.Internal;

namespace UnityEngine.UIElements
{
	// Token: 0x02000034 RID: 52
	public abstract class MultiColumnTreeViewController : BaseTreeViewController
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000077F3 File Offset: 0x000059F3
		public MultiColumnController columnController
		{
			get
			{
				return this.m_ColumnController;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x000077FB File Offset: 0x000059FB
		internal MultiColumnCollectionHeader header
		{
			get
			{
				MultiColumnController columnController = this.m_ColumnController;
				return (columnController != null) ? columnController.header : null;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000780F File Offset: 0x00005A0F
		protected MultiColumnTreeViewController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns)
		{
			this.m_ColumnController = new MultiColumnController(columns, sortDescriptions, sortedColumns);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00007828 File Offset: 0x00005A28
		internal override void InvokeMakeItem(ReusableCollectionItem reusableItem)
		{
			ReusableMultiColumnTreeViewItem reusableMultiColumnTreeViewItem = reusableItem as ReusableMultiColumnTreeViewItem;
			bool flag = reusableMultiColumnTreeViewItem != null;
			if (flag)
			{
				reusableMultiColumnTreeViewItem.Init(this.MakeItem(), this.m_ColumnController.header.columns);
				base.PostInitRegistration(reusableMultiColumnTreeViewItem);
			}
			else
			{
				base.InvokeMakeItem(reusableItem);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00007878 File Offset: 0x00005A78
		protected override VisualElement MakeItem()
		{
			return this.m_ColumnController.MakeItem();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007895 File Offset: 0x00005A95
		protected override void BindItem(VisualElement element, int index)
		{
			this.m_ColumnController.BindItem<object>(element, index, this.GetItemForIndex(index));
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000078AD File Offset: 0x00005AAD
		protected override void UnbindItem(VisualElement element, int index)
		{
			this.m_ColumnController.UnbindItem(element, index);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000078BE File Offset: 0x00005ABE
		protected override void DestroyItem(VisualElement element)
		{
			this.m_ColumnController.DestroyItem(element);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000078CE File Offset: 0x00005ACE
		protected override void PrepareView()
		{
			this.m_ColumnController.PrepareView(base.view);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000078E3 File Offset: 0x00005AE3
		public override void Dispose()
		{
			this.m_ColumnController.Dispose();
			this.m_ColumnController = null;
			base.Dispose();
		}

		// Token: 0x040000AB RID: 171
		private MultiColumnController m_ColumnController;
	}
}
