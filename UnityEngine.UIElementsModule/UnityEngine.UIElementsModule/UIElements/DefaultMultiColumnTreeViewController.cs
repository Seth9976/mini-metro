using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000030 RID: 48
	internal class DefaultMultiColumnTreeViewController<T> : MultiColumnTreeViewController
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00007174 File Offset: 0x00005374
		private TreeDataController<T> treeDataController
		{
			get
			{
				TreeDataController<T> treeDataController;
				if ((treeDataController = this.m_TreeDataController) == null)
				{
					treeDataController = (this.m_TreeDataController = new TreeDataController<T>());
				}
				return treeDataController;
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00007199 File Offset: 0x00005399
		public DefaultMultiColumnTreeViewController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns)
			: base(columns, sortDescriptions, sortedColumns)
		{
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000071A6 File Offset: 0x000053A6
		// (set) Token: 0x060001AE RID: 430 RVA: 0x000071B0 File Offset: 0x000053B0
		public override IList itemsSource
		{
			get
			{
				return base.itemsSource;
			}
			set
			{
				bool flag = value == null;
				if (flag)
				{
					this.SetRootItems(null);
				}
				else
				{
					IList<TreeViewItemData<T>> list = value as IList<TreeViewItemData<T>>;
					bool flag2 = list != null;
					if (flag2)
					{
						this.SetRootItems(list);
					}
					else
					{
						Debug.LogError(string.Format("Type does not match this tree view controller's data type ({0}).", typeof(T)));
					}
				}
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000720C File Offset: 0x0000540C
		public void SetRootItems(IList<TreeViewItemData<T>> items)
		{
			bool flag = items == base.itemsSource;
			if (!flag)
			{
				this.treeDataController.SetRootItems(items);
				base.RebuildTree();
				base.RaiseItemsSourceChanged();
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00007244 File Offset: 0x00005444
		public override object GetItemForIndex(int index)
		{
			return this.treeDataController.GetDataForId(this.GetIdForIndex(index));
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00007270 File Offset: 0x00005470
		public override int GetParentId(int id)
		{
			return this.treeDataController.GetParentId(id);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00007290 File Offset: 0x00005490
		public override bool HasChildren(int id)
		{
			return this.treeDataController.HasChildren(id);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000072B0 File Offset: 0x000054B0
		public override IEnumerable<int> GetChildrenIds(int id)
		{
			return this.treeDataController.GetChildrenIds(id);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000072D0 File Offset: 0x000054D0
		public override void Move(int id, int newParentId, int childIndex = -1, bool rebuildTree = true)
		{
			bool flag = id == newParentId;
			if (!flag)
			{
				bool flag2 = this.IsChildOf(newParentId, id);
				if (!flag2)
				{
					this.treeDataController.Move(id, newParentId, childIndex);
					if (rebuildTree)
					{
						base.RebuildTree();
						base.RaiseItemIndexChanged(id, newParentId);
					}
				}
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00007320 File Offset: 0x00005520
		private bool IsChildOf(int childId, int id)
		{
			return this.treeDataController.IsChildOf(childId, id);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00007340 File Offset: 0x00005540
		public override IEnumerable<int> GetAllItemIds(IEnumerable<int> rootIds = null)
		{
			return this.treeDataController.GetAllItemIds(rootIds);
		}

		// Token: 0x040000A8 RID: 168
		private TreeDataController<T> m_TreeDataController;
	}
}
