using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002D RID: 45
	public abstract class BaseTreeViewController : CollectionViewController
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000608B File Offset: 0x0000428B
		protected BaseTreeView baseTreeView
		{
			get
			{
				return base.view as BaseTreeView;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00006098 File Offset: 0x00004298
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000060A0 File Offset: 0x000042A0
		public override IList itemsSource
		{
			get
			{
				return base.itemsSource;
			}
			set
			{
				throw new InvalidOperationException("Can't set itemsSource directly. Override this controller to manage tree data.");
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000060AC File Offset: 0x000042AC
		public void RebuildTree()
		{
			this.m_TreeItems.Clear();
			this.m_RootIndices.Clear();
			foreach (int num in this.GetAllItemIds(null))
			{
				int parentId = this.GetParentId(num);
				bool flag = parentId == -1;
				if (flag)
				{
					this.m_RootIndices.Add(num);
				}
				this.m_TreeItems.Add(num, new TreeItem(num, parentId, this.GetChildrenIds(num)));
			}
			this.RegenerateWrappers();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006150 File Offset: 0x00004350
		public IEnumerable<int> GetRootItemIds()
		{
			return this.m_RootIndices;
		}

		// Token: 0x0600016E RID: 366
		public abstract IEnumerable<int> GetAllItemIds(IEnumerable<int> rootIds = null);

		// Token: 0x0600016F RID: 367
		public abstract int GetParentId(int id);

		// Token: 0x06000170 RID: 368
		public abstract IEnumerable<int> GetChildrenIds(int id);

		// Token: 0x06000171 RID: 369
		public abstract void Move(int id, int newParentId, int childIndex = -1, bool rebuildTree = true);

		// Token: 0x06000172 RID: 370 RVA: 0x00006168 File Offset: 0x00004368
		internal override void InvokeMakeItem(ReusableCollectionItem reusableItem)
		{
			ReusableTreeViewItem reusableTreeViewItem = reusableItem as ReusableTreeViewItem;
			bool flag = reusableTreeViewItem != null;
			if (flag)
			{
				reusableTreeViewItem.Init(this.MakeItem());
				this.PostInitRegistration(reusableTreeViewItem);
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000619C File Offset: 0x0000439C
		internal override void InvokeBindItem(ReusableCollectionItem reusableItem, int index)
		{
			ReusableTreeViewItem reusableTreeViewItem = reusableItem as ReusableTreeViewItem;
			bool flag = reusableTreeViewItem != null;
			if (flag)
			{
				reusableTreeViewItem.Indent(this.GetIndentationDepthByIndex(index));
				reusableTreeViewItem.SetExpandedWithoutNotify(this.IsExpandedByIndex(index));
				reusableTreeViewItem.SetToggleVisibility(this.HasChildrenByIndex(index));
			}
			base.InvokeBindItem(reusableItem, index);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000061F0 File Offset: 0x000043F0
		internal override void InvokeDestroyItem(ReusableCollectionItem reusableItem)
		{
			ReusableTreeViewItem reusableTreeViewItem = reusableItem as ReusableTreeViewItem;
			bool flag = reusableTreeViewItem != null;
			if (flag)
			{
				reusableTreeViewItem.onPointerUp -= this.OnItemPointerUp;
				reusableTreeViewItem.onToggleValueChanged -= this.OnToggleValueChanged;
			}
			base.InvokeDestroyItem(reusableItem);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00006240 File Offset: 0x00004440
		internal void PostInitRegistration(ReusableTreeViewItem treeItem)
		{
			treeItem.onPointerUp += this.OnItemPointerUp;
			treeItem.onToggleValueChanged += this.OnToggleValueChanged;
			bool autoExpand = this.baseTreeView.autoExpand;
			if (autoExpand)
			{
				this.baseTreeView.expandedItemIds.Remove(treeItem.id);
				this.baseTreeView.schedule.Execute(delegate
				{
					this.ExpandItem(treeItem.id, true, true);
				});
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000062DC File Offset: 0x000044DC
		private void OnItemPointerUp(PointerUpEvent evt)
		{
			bool flag = (evt.modifiers & EventModifiers.Alt) == EventModifiers.None;
			if (!flag)
			{
				VisualElement visualElement = evt.currentTarget as VisualElement;
				Toggle toggle = visualElement.Q(BaseTreeView.itemToggleUssClassName, null);
				int index = ((ReusableTreeViewItem)toggle.userData).index;
				int idForIndex = this.GetIdForIndex(index);
				bool flag2 = this.IsExpandedByIndex(index);
				bool flag3 = !this.HasChildrenByIndex(index);
				if (!flag3)
				{
					HashSet<int> hashSet = new HashSet<int>(this.baseTreeView.expandedItemIds);
					bool flag4 = flag2;
					if (flag4)
					{
						hashSet.Remove(idForIndex);
					}
					else
					{
						hashSet.Add(idForIndex);
					}
					IEnumerable<int> childrenIdsByIndex = this.GetChildrenIdsByIndex(index);
					foreach (int num in this.GetAllItemIds(childrenIdsByIndex))
					{
						bool flag5 = this.HasChildren(num);
						if (flag5)
						{
							bool flag6 = flag2;
							if (flag6)
							{
								hashSet.Remove(num);
							}
							else
							{
								hashSet.Add(num);
							}
						}
					}
					this.baseTreeView.expandedItemIds = hashSet.ToList<int>();
					this.RegenerateWrappers();
					this.baseTreeView.RefreshItems();
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006428 File Offset: 0x00004628
		private void OnToggleValueChanged(ChangeEvent<bool> evt)
		{
			Toggle toggle = evt.target as Toggle;
			int index = ((ReusableTreeViewItem)toggle.userData).index;
			bool flag = this.IsExpandedByIndex(index);
			bool flag2 = flag;
			if (flag2)
			{
				this.CollapseItemByIndex(index, false);
			}
			else
			{
				this.ExpandItemByIndex(index, false, true);
			}
			this.baseTreeView.scrollView.contentContainer.Focus();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000648C File Offset: 0x0000468C
		public override int GetIndexForId(int id)
		{
			bool flag = this.m_TreeItemIdsWithItemWrappers.Contains(id);
			if (flag)
			{
				for (int i = 0; i < this.m_ItemWrappers.Count; i++)
				{
					bool flag2 = this.m_ItemWrappers[i].id == id;
					if (flag2)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000064F4 File Offset: 0x000046F4
		public override int GetIdForIndex(int index)
		{
			return this.IsIndexValid(index) ? this.m_ItemWrappers[index].id : (-1);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00006528 File Offset: 0x00004728
		public virtual bool HasChildren(int id)
		{
			TreeItem treeItem;
			bool flag = this.m_TreeItems.TryGetValue(id, out treeItem);
			return flag && treeItem.hasChildren;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006558 File Offset: 0x00004758
		internal bool Exists(int id)
		{
			return this.m_TreeItems.ContainsKey(id);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006578 File Offset: 0x00004778
		public bool HasChildrenByIndex(int index)
		{
			return this.IsIndexValid(index) && this.m_ItemWrappers[index].hasChildren;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000065AC File Offset: 0x000047AC
		public IEnumerable<int> GetChildrenIdsByIndex(int index)
		{
			return this.IsIndexValid(index) ? this.m_ItemWrappers[index].childrenIds : null;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000065E0 File Offset: 0x000047E0
		public int GetChildIndexForId(int id)
		{
			TreeItem treeItem;
			bool flag = !this.m_TreeItems.TryGetValue(id, out treeItem);
			int num;
			if (flag)
			{
				num = -1;
			}
			else
			{
				int num2 = 0;
				TreeItem treeItem2;
				IEnumerable<int> enumerable;
				if (!this.m_TreeItems.TryGetValue(treeItem.parentId, out treeItem2))
				{
					IEnumerable<int> rootIndices = this.m_RootIndices;
					enumerable = rootIndices;
				}
				else
				{
					enumerable = treeItem2.childrenIds;
				}
				IEnumerable<int> enumerable2 = enumerable;
				foreach (int num3 in enumerable2)
				{
					bool flag2 = num3 == id;
					if (flag2)
					{
						return num2;
					}
					num2++;
				}
				num = -1;
			}
			return num;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00006690 File Offset: 0x00004890
		internal int GetIndentationDepth(int id)
		{
			int num = 0;
			int num2 = this.GetParentId(id);
			while (num2 != -1)
			{
				num2 = this.GetParentId(num2);
				num++;
			}
			return num;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000066C8 File Offset: 0x000048C8
		internal int GetIndentationDepthByIndex(int index)
		{
			int idForIndex = this.GetIdForIndex(index);
			return this.GetIndentationDepth(idForIndex);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000066EC File Offset: 0x000048EC
		internal virtual bool CanChangeExpandedState(int id)
		{
			return true;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00006700 File Offset: 0x00004900
		public bool IsExpanded(int id)
		{
			return this.baseTreeView.expandedItemIds.Contains(id);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006724 File Offset: 0x00004924
		public bool IsExpandedByIndex(int index)
		{
			bool flag = !this.IsIndexValid(index);
			return !flag && this.IsExpanded(this.m_ItemWrappers[index].id);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006764 File Offset: 0x00004964
		public void ExpandItemByIndex(int index, bool expandAllChildren, bool refresh = true)
		{
			using (BaseTreeViewController.K_ExpandItemByIndex.Auto())
			{
				bool flag = !this.HasChildrenByIndex(index);
				if (!flag)
				{
					int idForIndex = this.GetIdForIndex(index);
					bool flag2 = !this.CanChangeExpandedState(idForIndex);
					if (!flag2)
					{
						bool flag3 = !this.baseTreeView.expandedItemIds.Contains(idForIndex) || expandAllChildren;
						if (flag3)
						{
							IEnumerable<int> childrenIdsByIndex = this.GetChildrenIdsByIndex(index);
							List<int> list = new List<int>();
							foreach (int num in childrenIdsByIndex)
							{
								bool flag4 = !this.m_TreeItemIdsWithItemWrappers.Contains(num);
								if (flag4)
								{
									list.Add(num);
								}
							}
							this.CreateWrappers(list, this.GetIndentationDepth(idForIndex) + 1, ref this.m_WrapperInsertionList);
							this.m_ItemWrappers.InsertRange(index + 1, this.m_WrapperInsertionList);
							bool flag5 = !this.baseTreeView.expandedItemIds.Contains(this.m_ItemWrappers[index].id);
							if (flag5)
							{
								this.baseTreeView.expandedItemIds.Add(this.m_ItemWrappers[index].id);
							}
							this.m_WrapperInsertionList.Clear();
						}
						if (expandAllChildren)
						{
							IEnumerable<int> childrenIds = this.GetChildrenIds(idForIndex);
							foreach (int num2 in this.GetAllItemIds(childrenIds))
							{
								bool flag6 = !this.baseTreeView.expandedItemIds.Contains(num2);
								if (flag6)
								{
									this.ExpandItemByIndex(this.GetIndexForId(num2), true, false);
								}
							}
						}
						if (refresh)
						{
							this.baseTreeView.RefreshItems();
						}
					}
				}
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000069A0 File Offset: 0x00004BA0
		public void ExpandItem(int id, bool expandAllChildren, bool refresh = true)
		{
			bool flag = !this.HasChildren(id) || !this.CanChangeExpandedState(id);
			if (!flag)
			{
				for (int i = 0; i < this.m_ItemWrappers.Count; i++)
				{
					bool flag2 = this.m_ItemWrappers[i].id == id;
					if (flag2)
					{
						bool flag3 = expandAllChildren || !this.IsExpandedByIndex(i);
						if (flag3)
						{
							this.ExpandItemByIndex(i, expandAllChildren, refresh);
							return;
						}
					}
				}
				bool flag4 = this.baseTreeView.expandedItemIds.Contains(id);
				if (!flag4)
				{
					this.baseTreeView.expandedItemIds.Add(id);
				}
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006A54 File Offset: 0x00004C54
		public void CollapseItemByIndex(int index, bool collapseAllChildren)
		{
			bool flag = !this.HasChildrenByIndex(index);
			if (!flag)
			{
				int idForIndex = this.GetIdForIndex(index);
				bool flag2 = !this.CanChangeExpandedState(idForIndex);
				if (!flag2)
				{
					if (collapseAllChildren)
					{
						IEnumerable<int> childrenIds = this.GetChildrenIds(idForIndex);
						foreach (int num in this.GetAllItemIds(childrenIds))
						{
							this.baseTreeView.expandedItemIds.Remove(num);
						}
					}
					this.baseTreeView.expandedItemIds.Remove(idForIndex);
					int num2 = 0;
					int num3 = index + 1;
					int indentationDepthByIndex = this.GetIndentationDepthByIndex(index);
					while (num3 < this.m_ItemWrappers.Count && this.GetIndentationDepthByIndex(num3) > indentationDepthByIndex)
					{
						num2++;
						num3++;
					}
					int num4 = index + 1 + num2;
					for (int i = index + 1; i < num4; i++)
					{
						this.m_TreeItemIdsWithItemWrappers.Remove(this.m_ItemWrappers[i].id);
					}
					this.m_ItemWrappers.RemoveRange(index + 1, num2);
					this.baseTreeView.RefreshItems();
				}
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006BAC File Offset: 0x00004DAC
		public void CollapseItem(int id, bool collapseAllChildren)
		{
			bool flag = !this.CanChangeExpandedState(id);
			if (!flag)
			{
				int i = 0;
				while (i < this.m_ItemWrappers.Count)
				{
					bool flag2 = this.m_ItemWrappers[i].id == id;
					if (flag2)
					{
						bool flag3 = this.IsExpandedByIndex(i);
						if (flag3)
						{
							this.CollapseItemByIndex(i, collapseAllChildren);
							return;
						}
						break;
					}
					else
					{
						i++;
					}
				}
				bool flag4 = !this.baseTreeView.expandedItemIds.Contains(id);
				if (!flag4)
				{
					this.baseTreeView.expandedItemIds.Remove(id);
				}
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006C50 File Offset: 0x00004E50
		internal void RegenerateWrappers()
		{
			this.m_ItemWrappers.Clear();
			this.m_TreeItemIdsWithItemWrappers.Clear();
			IEnumerable<int> rootItemIds = this.GetRootItemIds();
			bool flag = rootItemIds == null;
			if (!flag)
			{
				this.CreateWrappers(rootItemIds, 0, ref this.m_ItemWrappers);
				base.SetItemsSourceWithoutNotify(this.m_ItemWrappers);
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006CA4 File Offset: 0x00004EA4
		private void CreateWrappers(IEnumerable<int> treeViewItemIds, int depth, ref List<TreeViewItemWrapper> wrappers)
		{
			using (BaseTreeViewController.k_CreateWrappers.Auto())
			{
				bool flag = treeViewItemIds == null || wrappers == null || this.m_TreeItemIdsWithItemWrappers == null;
				if (!flag)
				{
					foreach (int num in treeViewItemIds)
					{
						TreeItem treeItem;
						bool flag2 = !this.m_TreeItems.TryGetValue(num, out treeItem);
						if (!flag2)
						{
							TreeViewItemWrapper treeViewItemWrapper = new TreeViewItemWrapper(treeItem, depth);
							wrappers.Add(treeViewItemWrapper);
							this.m_TreeItemIdsWithItemWrappers.Add(num);
							BaseTreeView baseTreeView = this.baseTreeView;
							bool flag3 = ((baseTreeView != null) ? baseTreeView.expandedItemIds : null) == null;
							if (!flag3)
							{
								bool flag4 = this.baseTreeView.expandedItemIds.Contains(treeViewItemWrapper.id) && treeViewItemWrapper.hasChildren;
								if (flag4)
								{
									this.CreateWrappers(this.GetChildrenIds(treeViewItemWrapper.id), depth + 1, ref wrappers);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006DD8 File Offset: 0x00004FD8
		private bool IsIndexValid(int index)
		{
			return index >= 0 && index < this.m_ItemWrappers.Count;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006DFF File Offset: 0x00004FFF
		internal void RaiseItemParentChanged(int id, int newParentId)
		{
			base.RaiseItemIndexChanged(id, newParentId);
		}

		// Token: 0x0400009B RID: 155
		private Dictionary<int, TreeItem> m_TreeItems = new Dictionary<int, TreeItem>();

		// Token: 0x0400009C RID: 156
		private List<int> m_RootIndices = new List<int>();

		// Token: 0x0400009D RID: 157
		private List<TreeViewItemWrapper> m_ItemWrappers = new List<TreeViewItemWrapper>();

		// Token: 0x0400009E RID: 158
		private HashSet<int> m_TreeItemIdsWithItemWrappers = new HashSet<int>();

		// Token: 0x0400009F RID: 159
		private List<TreeViewItemWrapper> m_WrapperInsertionList = new List<TreeViewItemWrapper>();

		// Token: 0x040000A0 RID: 160
		private static readonly ProfilerMarker K_ExpandItemByIndex = new ProfilerMarker(ProfilerCategory.Scripts, "BaseTreeViewController.ExpandItemByIndex");

		// Token: 0x040000A1 RID: 161
		private static readonly ProfilerMarker k_CreateWrappers = new ProfilerMarker("BaseTreeViewController.CreateWrappers");
	}
}
