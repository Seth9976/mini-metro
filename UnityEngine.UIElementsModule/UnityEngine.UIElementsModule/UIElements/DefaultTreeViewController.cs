using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000031 RID: 49
	internal class DefaultTreeViewController<T> : TreeViewController
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00007360 File Offset: 0x00005560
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000071A6 File Offset: 0x000053A6
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00007388 File Offset: 0x00005588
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

		// Token: 0x060001BA RID: 442 RVA: 0x000073E4 File Offset: 0x000055E4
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

		// Token: 0x060001BB RID: 443 RVA: 0x0000741C File Offset: 0x0000561C
		public override object GetItemForIndex(int index)
		{
			return this.treeDataController.GetDataForId(this.GetIdForIndex(index));
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00007448 File Offset: 0x00005648
		public override int GetParentId(int id)
		{
			return this.treeDataController.GetParentId(id);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00007468 File Offset: 0x00005668
		public override bool HasChildren(int id)
		{
			return this.treeDataController.HasChildren(id);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007488 File Offset: 0x00005688
		public override IEnumerable<int> GetChildrenIds(int id)
		{
			return this.treeDataController.GetChildrenIds(id);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000074A8 File Offset: 0x000056A8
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
						base.RaiseItemParentChanged(id, newParentId);
					}
				}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000074F8 File Offset: 0x000056F8
		private bool IsChildOf(int childId, int id)
		{
			return this.treeDataController.IsChildOf(childId, id);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007518 File Offset: 0x00005718
		public override IEnumerable<int> GetAllItemIds(IEnumerable<int> rootIds = null)
		{
			return this.treeDataController.GetAllItemIds(rootIds);
		}

		// Token: 0x040000A9 RID: 169
		private TreeDataController<T> m_TreeDataController;
	}
}
