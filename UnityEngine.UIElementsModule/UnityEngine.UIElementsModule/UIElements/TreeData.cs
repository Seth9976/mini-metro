using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace UnityEngine.UIElements
{
	// Token: 0x02000122 RID: 290
	internal readonly struct TreeData<T>
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x000257E9 File Offset: 0x000239E9
		public IEnumerable<int> rootItemIds
		{
			get
			{
				return this.m_RootItemIds;
			}
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000257F1 File Offset: 0x000239F1
		public TreeData(IList<TreeViewItemData<T>> rootItems)
		{
			this.m_RootItemIds = new List<int>();
			this.m_Tree = new Dictionary<int, TreeViewItemData<T>>();
			this.m_ParentIds = new Dictionary<int, int>();
			this.m_ChildrenIds = new Dictionary<int, List<int>>();
			this.RefreshTree(rootItems);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00025828 File Offset: 0x00023A28
		public TreeViewItemData<T> GetDataForId(int id)
		{
			TreeViewItemData<T> treeViewItemData;
			bool flag = this.m_Tree.TryGetValue(id, out treeViewItemData);
			TreeViewItemData<T> treeViewItemData2;
			if (flag)
			{
				treeViewItemData2 = treeViewItemData;
			}
			else
			{
				treeViewItemData2 = default(TreeViewItemData<T>);
			}
			return treeViewItemData2;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0002585C File Offset: 0x00023A5C
		public int GetParentId(int id)
		{
			int num;
			bool flag = this.m_ParentIds.TryGetValue(id, out num);
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				num2 = -1;
			}
			return num2;
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00025888 File Offset: 0x00023A88
		public void Move(int id, int newParentId, int childIndex)
		{
			TreeViewItemData<T> treeViewItemData;
			bool flag = !this.m_Tree.TryGetValue(id, out treeViewItemData);
			if (!flag)
			{
				int num;
				bool flag2 = this.m_ParentIds.TryGetValue(id, out num);
				if (flag2)
				{
					bool flag3 = num == newParentId;
					if (flag3)
					{
						int childIndex2 = this.m_Tree[num].GetChildIndex(id);
						bool flag4 = childIndex2 < childIndex;
						if (flag4)
						{
							childIndex--;
						}
					}
					this.RemoveFromParent(treeViewItemData.id, num);
				}
				else
				{
					int num2 = this.m_RootItemIds.IndexOf(id);
					bool flag5 = newParentId == -1 && num2 < childIndex;
					if (flag5)
					{
						childIndex--;
					}
					this.m_RootItemIds.Remove(id);
				}
				this.AddItemToParent(treeViewItemData, newParentId, childIndex);
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00025948 File Offset: 0x00023B48
		public bool HasAncestor(int childId, int ancestorId)
		{
			bool flag = childId == -1 || ancestorId == -1;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				int num = childId;
				int parentId;
				while ((parentId = this.GetParentId(num)) != -1)
				{
					bool flag3 = ancestorId == parentId;
					if (flag3)
					{
						return true;
					}
					num = parentId;
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0002599C File Offset: 0x00023B9C
		private void AddItemToParent(TreeViewItemData<T> item, int parentId, int childIndex)
		{
			bool flag = parentId == -1;
			if (flag)
			{
				this.m_ParentIds.Remove(item.id);
				bool flag2 = childIndex < 0 || childIndex >= this.m_RootItemIds.Count;
				if (flag2)
				{
					this.m_RootItemIds.Add(item.id);
				}
				else
				{
					this.m_RootItemIds.Insert(childIndex, item.id);
				}
			}
			else
			{
				TreeViewItemData<T> treeViewItemData = this.m_Tree[parentId];
				treeViewItemData.InsertChild(item, childIndex);
				this.m_Tree[parentId] = treeViewItemData;
				this.m_ParentIds[item.id] = parentId;
				this.UpdateParentTree(treeViewItemData);
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00025A50 File Offset: 0x00023C50
		private void RemoveFromParent(int id, int parentId)
		{
			TreeViewItemData<T> treeViewItemData = this.m_Tree[parentId];
			treeViewItemData.RemoveChild(id);
			this.m_Tree[parentId] = treeViewItemData;
			List<int> list;
			bool flag = this.m_ChildrenIds.TryGetValue(parentId, out list);
			if (flag)
			{
				list.Remove(id);
			}
			this.UpdateParentTree(treeViewItemData);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00025AA4 File Offset: 0x00023CA4
		private void UpdateParentTree(TreeViewItemData<T> current)
		{
			for (;;)
			{
				int num;
				bool flag = this.m_ParentIds.TryGetValue(current.id, out num);
				if (!flag)
				{
					break;
				}
				TreeViewItemData<T> treeViewItemData = this.m_Tree[num];
				treeViewItemData.ReplaceChild(current);
				this.m_Tree[num] = treeViewItemData;
				current = treeViewItemData;
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00025AF5 File Offset: 0x00023CF5
		private void RefreshTree(IList<TreeViewItemData<T>> rootItems)
		{
			this.m_Tree.Clear();
			this.m_ParentIds.Clear();
			this.m_ChildrenIds.Clear();
			this.m_RootItemIds.Clear();
			this.BuildTree(rootItems, true);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00025B34 File Offset: 0x00023D34
		private void BuildTree(IEnumerable<TreeViewItemData<T>> items, bool isRoot)
		{
			bool flag = items == null;
			if (!flag)
			{
				foreach (TreeViewItemData<T> treeViewItemData in items)
				{
					this.m_Tree.Add(treeViewItemData.id, treeViewItemData);
					if (isRoot)
					{
						this.m_RootItemIds.Add(treeViewItemData.id);
					}
					bool flag2 = treeViewItemData.children != null;
					if (flag2)
					{
						List<int> list;
						bool flag3 = !this.m_ChildrenIds.TryGetValue(treeViewItemData.id, out list);
						if (flag3)
						{
							this.m_ChildrenIds.Add(treeViewItemData.id, list = CollectionPool<List<int>, int>.Get());
						}
						foreach (TreeViewItemData<T> treeViewItemData2 in treeViewItemData.children)
						{
							this.m_ParentIds.Add(treeViewItemData2.id, treeViewItemData.id);
							list.Add(treeViewItemData2.id);
						}
						this.BuildTree(treeViewItemData.children, false);
					}
				}
			}
		}

		// Token: 0x04000497 RID: 1175
		private readonly IList<int> m_RootItemIds;

		// Token: 0x04000498 RID: 1176
		private readonly Dictionary<int, TreeViewItemData<T>> m_Tree;

		// Token: 0x04000499 RID: 1177
		private readonly Dictionary<int, int> m_ParentIds;

		// Token: 0x0400049A RID: 1178
		private readonly Dictionary<int, List<int>> m_ChildrenIds;
	}
}
