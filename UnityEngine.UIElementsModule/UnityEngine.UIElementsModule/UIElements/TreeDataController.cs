using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000035 RID: 53
	internal sealed class TreeDataController<T>
	{
		// Token: 0x060001DE RID: 478 RVA: 0x00007900 File Offset: 0x00005B00
		public void SetRootItems(IList<TreeViewItemData<T>> rootItems)
		{
			this.m_TreeData = new TreeData<T>(rootItems);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00007910 File Offset: 0x00005B10
		public T GetDataForId(int id)
		{
			return this.m_TreeData.GetDataForId(id).data;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00007938 File Offset: 0x00005B38
		public int GetParentId(int id)
		{
			return this.m_TreeData.GetParentId(id);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00007958 File Offset: 0x00005B58
		public bool HasChildren(int id)
		{
			return this.m_TreeData.GetDataForId(id).hasChildren;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000797E File Offset: 0x00005B7E
		private static IEnumerable<int> GetItemIds(IEnumerable<TreeViewItemData<T>> items)
		{
			bool flag = items == null;
			if (flag)
			{
				yield break;
			}
			foreach (TreeViewItemData<T> item in items)
			{
				yield return item.id;
				item = default(TreeViewItemData<T>);
			}
			IEnumerator<TreeViewItemData<T>> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00007990 File Offset: 0x00005B90
		public IEnumerable<int> GetChildrenIds(int id)
		{
			return TreeDataController<T>.GetItemIds(this.m_TreeData.GetDataForId(id).children);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000079BC File Offset: 0x00005BBC
		public void Move(int id, int newParentId, int childIndex = -1)
		{
			bool flag = id == newParentId;
			if (!flag)
			{
				bool flag2 = this.IsChildOf(newParentId, id);
				if (!flag2)
				{
					this.m_TreeData.Move(id, newParentId, childIndex);
				}
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000079F4 File Offset: 0x00005BF4
		public bool IsChildOf(int childId, int id)
		{
			return this.m_TreeData.HasAncestor(childId, id);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007A13 File Offset: 0x00005C13
		public IEnumerable<int> GetAllItemIds(IEnumerable<int> rootIds = null)
		{
			this.m_IteratorStack.Clear();
			bool flag = rootIds == null;
			if (flag)
			{
				bool flag2 = this.m_TreeData.rootItemIds == null;
				if (flag2)
				{
					yield break;
				}
				rootIds = this.m_TreeData.rootItemIds;
			}
			IEnumerator<int> currentIterator = rootIds.GetEnumerator();
			for (;;)
			{
				bool hasNext = currentIterator.MoveNext();
				bool flag3 = !hasNext;
				if (flag3)
				{
					bool flag4 = this.m_IteratorStack.Count > 0;
					if (!flag4)
					{
						break;
					}
					currentIterator = this.m_IteratorStack.Pop();
				}
				else
				{
					int currentItemId = currentIterator.Current;
					yield return currentItemId;
					bool flag5 = this.HasChildren(currentItemId);
					if (flag5)
					{
						this.m_IteratorStack.Push(currentIterator);
						currentIterator = this.GetChildrenIds(currentItemId).GetEnumerator();
					}
				}
			}
			yield break;
		}

		// Token: 0x040000AC RID: 172
		private TreeData<T> m_TreeData;

		// Token: 0x040000AD RID: 173
		private Stack<IEnumerator<int>> m_IteratorStack = new Stack<IEnumerator<int>>();
	}
}
