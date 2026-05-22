using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x02000057 RID: 87
	public abstract class BaseTreeView : BaseVerticalCollectionView
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000F7BA File Offset: 0x0000D9BA
		public new IList itemsSource
		{
			get
			{
				return this.viewController.itemsSource;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000F7C7 File Offset: 0x0000D9C7
		public new BaseTreeViewController viewController
		{
			get
			{
				return base.viewController as BaseTreeViewController;
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000F7D4 File Offset: 0x0000D9D4
		private protected override void CreateVirtualizationController()
		{
			base.CreateVirtualizationController<ReusableTreeViewItem>();
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000F7E0 File Offset: 0x0000D9E0
		public override void SetViewController(CollectionViewController controller)
		{
			bool flag = this.viewController != null;
			if (flag)
			{
				this.viewController.itemIndexChanged -= this.OnItemIndexChanged;
			}
			base.SetViewController(controller);
			bool flag2 = this.viewController != null;
			if (flag2)
			{
				this.viewController.itemIndexChanged += this.OnItemIndexChanged;
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000F844 File Offset: 0x0000DA44
		private void OnItemIndexChanged(int srcIndex, int dstIndex)
		{
			base.RefreshItems();
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000F84E File Offset: 0x0000DA4E
		internal override ICollectionDragAndDropController CreateDragAndDropController()
		{
			return new TreeViewReorderableDragAndDropController(this);
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000F856 File Offset: 0x0000DA56
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000F85E File Offset: 0x0000DA5E
		public bool autoExpand
		{
			get
			{
				return this.m_AutoExpand;
			}
			set
			{
				this.m_AutoExpand = value;
				BaseTreeViewController viewController = this.viewController;
				if (viewController != null)
				{
					viewController.RegenerateWrappers();
				}
				base.RefreshItems();
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000F881 File Offset: 0x0000DA81
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000F889 File Offset: 0x0000DA89
		internal List<int> expandedItemIds
		{
			get
			{
				return this.m_ExpandedItemIds;
			}
			set
			{
				this.m_ExpandedItemIds = value;
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000F892 File Offset: 0x0000DA92
		public BaseTreeView()
			: this(-1)
		{
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000F89D File Offset: 0x0000DA9D
		public BaseTreeView(int itemHeight)
			: base(null, (float)itemHeight)
		{
			this.m_ExpandedItemIds = new List<int>();
			base.AddToClassList(BaseTreeView.ussClassName);
			base.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnTreeViewPointerUp), TrickleDown.TrickleDown);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000F8D8 File Offset: 0x0000DAD8
		internal override void OnViewDataReady()
		{
			base.OnViewDataReady();
			bool flag = this.viewController != null;
			if (flag)
			{
				this.viewController.RebuildTree();
				base.RefreshItems();
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000F910 File Offset: 0x0000DB10
		private protected override bool HandleItemNavigation(bool moveIn, bool altPressed)
		{
			int num = 1;
			bool flag = false;
			foreach (int num2 in base.selectedIds)
			{
				int indexForId = this.viewController.GetIndexForId(num2);
				bool flag2 = !this.viewController.HasChildrenByIndex(indexForId);
				if (flag2)
				{
					break;
				}
				bool flag3 = moveIn && !this.IsExpandedByIndex(indexForId);
				if (flag3)
				{
					this.ExpandItemByIndex(indexForId, altPressed);
					flag = true;
				}
				else
				{
					bool flag4 = !moveIn && this.IsExpandedByIndex(indexForId);
					if (flag4)
					{
						this.CollapseItemByIndex(indexForId, altPressed);
						flag = true;
					}
				}
			}
			bool flag5 = flag;
			bool flag6;
			if (flag5)
			{
				flag6 = true;
			}
			else
			{
				bool flag7 = !moveIn;
				if (flag7)
				{
					int idForIndex = this.viewController.GetIdForIndex(base.selectedIndex);
					int parentId = this.viewController.GetParentId(idForIndex);
					bool flag8 = parentId != -1;
					if (flag8)
					{
						this.SetSelectionById(parentId);
						base.ScrollToItemById(parentId);
						return true;
					}
					num = -1;
				}
				int num3 = base.selectedIndex;
				bool flag9;
				do
				{
					num3 += num;
					flag9 = this.viewController.HasChildrenByIndex(num3);
				}
				while (!flag9 && num3 >= 0 && num3 < this.itemsSource.Count);
				bool flag10 = flag9;
				if (flag10)
				{
					base.SetSelection(num3);
					base.ScrollToItem(num3);
					flag6 = true;
				}
				else
				{
					flag6 = false;
				}
			}
			return flag6;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000FA9C File Offset: 0x0000DC9C
		public void SetSelectionById(int id)
		{
			this.SetSelectionById(new int[] { id });
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		public void SetSelectionById(IEnumerable<int> ids)
		{
			this.SetSelectionInternalById(ids, true);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000FABC File Offset: 0x0000DCBC
		internal void SetSelectionInternalById(IEnumerable<int> ids, bool sendNotification)
		{
			bool flag = ids == null;
			if (!flag)
			{
				List<int> list = ids.Select((int id) => this.GetItemIndex(id, true)).ToList<int>();
				base.SetSelectionInternal(list, sendNotification);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
		private int GetItemIndex(int id, bool expand = false)
		{
			if (expand)
			{
				for (int num = this.viewController.GetParentId(id); num != -1; num = this.viewController.GetParentId(num))
				{
					bool flag = !this.m_ExpandedItemIds.Contains(num);
					if (flag)
					{
						this.viewController.ExpandItem(num, false, true);
					}
				}
			}
			return this.viewController.GetIndexForId(id);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000FB6C File Offset: 0x0000DD6C
		public bool IsExpanded(int id)
		{
			return this.viewController.IsExpanded(id);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000FB8A File Offset: 0x0000DD8A
		public void CollapseItem(int id, bool collapseAllChildren = false)
		{
			this.viewController.CollapseItem(id, collapseAllChildren);
			base.RefreshItems();
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000FBA2 File Offset: 0x0000DDA2
		public void ExpandItem(int id, bool expandAllChildren = false)
		{
			this.viewController.ExpandItem(id, expandAllChildren, true);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000FBB4 File Offset: 0x0000DDB4
		private void OnTreeViewPointerUp(PointerUpEvent evt)
		{
			base.scrollView.contentContainer.Focus();
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000FBC8 File Offset: 0x0000DDC8
		private bool IsExpandedByIndex(int index)
		{
			return this.viewController.IsExpandedByIndex(index);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000FBE8 File Offset: 0x0000DDE8
		private void CollapseItemByIndex(int index, bool collapseAll)
		{
			bool flag = !this.viewController.HasChildrenByIndex(index);
			if (!flag)
			{
				this.viewController.CollapseItemByIndex(index, collapseAll);
				base.RefreshItems();
				base.SaveViewData();
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000FC28 File Offset: 0x0000DE28
		private void ExpandItemByIndex(int index, bool expandAll)
		{
			bool flag = !this.viewController.HasChildrenByIndex(index);
			if (!flag)
			{
				this.viewController.ExpandItemByIndex(index, expandAll, true);
				base.RefreshItems();
				base.SaveViewData();
			}
		}

		// Token: 0x0400017E RID: 382
		public new static readonly string ussClassName = "unity-tree-view";

		// Token: 0x0400017F RID: 383
		public new static readonly string itemUssClassName = BaseTreeView.ussClassName + "__item";

		// Token: 0x04000180 RID: 384
		public static readonly string itemToggleUssClassName = BaseTreeView.ussClassName + "__item-toggle";

		// Token: 0x04000181 RID: 385
		public static readonly string itemIndentsContainerUssClassName = BaseTreeView.ussClassName + "__item-indents";

		// Token: 0x04000182 RID: 386
		public static readonly string itemIndentUssClassName = BaseTreeView.ussClassName + "__item-indent";

		// Token: 0x04000183 RID: 387
		public static readonly string itemContentContainerUssClassName = BaseTreeView.ussClassName + "__item-content";

		// Token: 0x04000184 RID: 388
		private bool m_AutoExpand;

		// Token: 0x04000185 RID: 389
		[SerializeField]
		private List<int> m_ExpandedItemIds;

		// Token: 0x02000058 RID: 88
		public new class UxmlTraits : BaseVerticalCollectionView.UxmlTraits
		{
			// Token: 0x0600035D RID: 861 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				BaseTreeView baseTreeView = (BaseTreeView)ve;
				baseTreeView.autoExpand = this.m_AutoExpand.GetValueFromBag(bag, cc);
			}

			// Token: 0x04000186 RID: 390
			private readonly UxmlBoolAttributeDescription m_AutoExpand = new UxmlBoolAttributeDescription
			{
				name = "auto-expand",
				defaultValue = false
			};
		}
	}
}
