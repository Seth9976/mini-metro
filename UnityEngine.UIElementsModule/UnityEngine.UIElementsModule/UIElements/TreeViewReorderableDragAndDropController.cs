using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Pool;

namespace UnityEngine.UIElements
{
	// Token: 0x02000158 RID: 344
	internal class TreeViewReorderableDragAndDropController : BaseReorderableDragAndDropController
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x0002BE2A File Offset: 0x0002A02A
		public TreeViewReorderableDragAndDropController(BaseTreeView view)
			: base(view)
		{
			this.m_TreeView = view;
			this.m_ExpandDropItemCallback = new Action(this.ExpandDropItem);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0002BE5C File Offset: 0x0002A05C
		protected override int CompareId(int id1, int id2)
		{
			bool flag = id1 == id2;
			int num;
			if (flag)
			{
				num = id1.CompareTo(id2);
			}
			else
			{
				int num2 = id1;
				int num3 = id2;
				List<int> list;
				using (CollectionPool<List<int>, int>.Get(out list))
				{
					while (num2 != -1)
					{
						list.Add(num2);
						num2 = this.m_TreeView.viewController.GetParentId(num2);
					}
					List<int> list2;
					using (CollectionPool<List<int>, int>.Get(out list2))
					{
						while (num3 != -1)
						{
							list2.Add(num3);
							num3 = this.m_TreeView.viewController.GetParentId(num3);
						}
						list.Add(-1);
						list2.Add(-1);
						int i = 0;
						while (i < list.Count)
						{
							int num4 = list[i];
							int num5 = list2.IndexOf(num4);
							bool flag2 = num5 >= 0;
							if (flag2)
							{
								bool flag3 = i == 0;
								if (flag3)
								{
									return -1;
								}
								int num6 = ((i > 0) ? list[i - 1] : id1);
								int num7 = ((num5 > 0) ? list2[num5 - 1] : id2);
								int childIndexForId = this.m_TreeView.viewController.GetChildIndexForId(num6);
								int childIndexForId2 = this.m_TreeView.viewController.GetChildIndexForId(num7);
								return childIndexForId.CompareTo(childIndexForId2);
							}
							else
							{
								i++;
							}
						}
						throw new ArgumentOutOfRangeException("[UI Toolkit] Trying to reorder ids that are not in the same tree.");
					}
				}
			}
			return num;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0002C018 File Offset: 0x0002A218
		public override StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIds, bool skipText = false)
		{
			StartDragArgs startDragArgs = base.SetupDragAndDrop(itemIds, skipText);
			this.m_DropData.draggedIds = base.GetSortedSelectedIds().ToArray<int>();
			return startDragArgs;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0002C04C File Offset: 0x0002A24C
		public override DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args)
		{
			bool flag = !this.enableReordering;
			DragVisualMode dragVisualMode;
			if (flag)
			{
				dragVisualMode = DragVisualMode.Rejected;
			}
			else
			{
				dragVisualMode = ((args.dragAndDropData.source == this.m_TreeView) ? DragVisualMode.Move : DragVisualMode.Rejected);
			}
			return dragVisualMode;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0002C088 File Offset: 0x0002A288
		public override void OnDrop(IListDragAndDropArgs args)
		{
			int parentId = args.parentId;
			int childIndex = args.childIndex;
			int num = 0;
			bool flag = args.dragAndDropPosition == DragAndDropPosition.OverItem || (parentId == -1 && childIndex == -1);
			List<ValueTuple<int, int>> list;
			using (CollectionPool<List<ValueTuple<int, int>>, ValueTuple<int, int>>.Get(out list))
			{
				foreach (int num2 in this.m_DropData.draggedIds)
				{
					int parentId2 = this.m_TreeView.viewController.GetParentId(num2);
					int childIndexForId = this.m_TreeView.viewController.GetChildIndexForId(num2);
					list.Add(new ValueTuple<int, int>(parentId2, childIndexForId));
					bool flag2 = flag;
					if (flag2)
					{
						this.m_TreeView.viewController.Move(num2, parentId, -1, false);
					}
					else
					{
						int num3 = childIndex + num;
						bool flag3 = parentId2 != parentId || childIndexForId >= childIndex;
						if (flag3)
						{
							num++;
						}
						this.m_TreeView.viewController.Move(num2, parentId, num3, false);
					}
				}
				bool flag4 = args.dragAndDropPosition == DragAndDropPosition.OverItem;
				if (flag4)
				{
					this.m_TreeView.viewController.ExpandItem(parentId, false, false);
				}
				IVisualElementScheduledItem expandDropItemScheduledItem = this.m_ExpandDropItemScheduledItem;
				if (expandDropItemScheduledItem != null)
				{
					expandDropItemScheduledItem.Pause();
				}
				this.m_TreeView.viewController.RebuildTree();
				this.m_TreeView.RefreshItems();
				for (int j = 0; j < this.m_DropData.draggedIds.Length; j++)
				{
					int num4 = this.m_DropData.draggedIds[j];
					ValueTuple<int, int> valueTuple = list[j];
					int parentId3 = this.m_TreeView.viewController.GetParentId(num4);
					int childIndexForId2 = this.m_TreeView.viewController.GetChildIndexForId(num4);
					bool flag5 = valueTuple.Item1 == parentId3 && valueTuple.Item2 == childIndexForId2;
					if (!flag5)
					{
						this.m_TreeView.viewController.RaiseItemParentChanged(num4, parentId);
					}
				}
			}
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0002C2AC File Offset: 0x0002A4AC
		public override void DragCleanup()
		{
			bool flag = this.m_DropData != null;
			if (flag)
			{
				bool flag2 = this.m_DropData.expandedIdsBeforeDrag != null;
				if (flag2)
				{
					this.RestoreExpanded(new List<int>(this.m_DropData.expandedIdsBeforeDrag));
				}
				this.m_DropData = new TreeViewReorderableDragAndDropController.DropData();
			}
			IVisualElementScheduledItem expandDropItemScheduledItem = this.m_ExpandDropItemScheduledItem;
			if (expandDropItemScheduledItem != null)
			{
				expandDropItemScheduledItem.Pause();
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002C314 File Offset: 0x0002A514
		private void RestoreExpanded(List<int> ids)
		{
			foreach (int num in this.m_TreeView.viewController.GetAllItemIds(null))
			{
				bool flag = !ids.Contains(num);
				if (flag)
				{
					this.m_TreeView.CollapseItem(num, false);
				}
			}
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0002C388 File Offset: 0x0002A588
		public override void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition)
		{
			int id = item.id;
			Rect worldBound = item.bindableElement.worldBound;
			Rect rect = new Rect(worldBound.x, worldBound.y + 4f, worldBound.width, worldBound.height - 8f);
			bool flag = rect.Contains(pointerPosition);
			Vector2 vector = this.m_DropData.expandItemBeginPosition - pointerPosition;
			bool flag2 = id != this.m_DropData.lastItemId || !flag || vector.sqrMagnitude >= 100f;
			if (flag2)
			{
				this.m_DropData.lastItemId = id;
				this.m_DropData.expandItemBeginTimerMs = (float)Panel.TimeSinceStartupMs();
				this.m_DropData.expandItemBeginPosition = pointerPosition;
				this.DelayExpandDropItem();
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0002C454 File Offset: 0x0002A654
		private void DelayExpandDropItem()
		{
			bool flag = this.m_ExpandDropItemScheduledItem == null;
			if (flag)
			{
				this.m_ExpandDropItemScheduledItem = this.m_TreeView.schedule.Execute(this.m_ExpandDropItemCallback).Every(10L);
			}
			else
			{
				this.m_ExpandDropItemScheduledItem.Pause();
				this.m_ExpandDropItemScheduledItem.Resume();
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0002C4B4 File Offset: 0x0002A6B4
		private void ExpandDropItem()
		{
			bool flag = (float)Panel.TimeSinceStartupMs() - this.m_DropData.expandItemBeginTimerMs > 700f;
			bool flag2 = flag;
			int lastItemId = this.m_DropData.lastItemId;
			bool flag3 = this.m_TreeView.viewController.Exists(lastItemId) && flag2;
			if (flag3)
			{
				bool flag4 = this.m_TreeView.viewController.HasChildren(lastItemId);
				bool flag5 = this.m_TreeView.IsExpanded(lastItemId);
				bool flag6 = !flag4 || flag5;
				if (!flag6)
				{
					TreeViewReorderableDragAndDropController.DropData dropData = this.m_DropData;
					if (dropData.expandedIdsBeforeDrag == null)
					{
						dropData.expandedIdsBeforeDrag = this.m_TreeView.expandedItemIds.ToArray();
					}
					this.m_DropData.expandItemBeginTimerMs = (float)Panel.TimeSinceStartupMs();
					this.m_DropData.lastItemId = 0;
					this.m_TreeView.ExpandItem(lastItemId, false);
				}
			}
		}

		// Token: 0x0400053F RID: 1343
		protected TreeViewReorderableDragAndDropController.DropData m_DropData = new TreeViewReorderableDragAndDropController.DropData();

		// Token: 0x04000540 RID: 1344
		protected readonly BaseTreeView m_TreeView;

		// Token: 0x04000541 RID: 1345
		private IVisualElementScheduledItem m_ExpandDropItemScheduledItem;

		// Token: 0x04000542 RID: 1346
		private Action m_ExpandDropItemCallback;

		// Token: 0x02000159 RID: 345
		protected class DropData
		{
			// Token: 0x04000543 RID: 1347
			public int[] expandedIdsBeforeDrag;

			// Token: 0x04000544 RID: 1348
			public int[] draggedIds;

			// Token: 0x04000545 RID: 1349
			public int lastItemId = -1;

			// Token: 0x04000546 RID: 1350
			public float expandItemBeginTimerMs;

			// Token: 0x04000547 RID: 1351
			public Vector2 expandItemBeginPosition;
		}
	}
}
