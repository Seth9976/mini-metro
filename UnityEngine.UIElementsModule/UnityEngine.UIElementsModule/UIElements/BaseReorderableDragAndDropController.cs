using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000141 RID: 321
	internal abstract class BaseReorderableDragAndDropController : ICollectionDragAndDropController, IDragAndDropController<IListDragAndDropArgs>, IReorderable
	{
		// Token: 0x060008F2 RID: 2290 RVA: 0x000294BA File Offset: 0x000276BA
		public IEnumerable<int> GetSortedSelectedIds()
		{
			return this.m_SortedSelectedIds;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000294C2 File Offset: 0x000276C2
		protected BaseReorderableDragAndDropController(BaseVerticalCollectionView view)
		{
			this.m_View = view;
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x000294E5 File Offset: 0x000276E5
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x000294ED File Offset: 0x000276ED
		public virtual bool enableReordering { get; set; } = true;

		// Token: 0x060008F6 RID: 2294 RVA: 0x000294F8 File Offset: 0x000276F8
		public virtual bool CanStartDrag(IEnumerable<int> itemIds)
		{
			return this.enableReordering;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00029510 File Offset: 0x00027710
		public virtual StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIds, bool skipText = false)
		{
			this.m_SortedSelectedIds.Clear();
			string text = string.Empty;
			bool flag = itemIds != null;
			if (flag)
			{
				foreach (int num in itemIds)
				{
					this.m_SortedSelectedIds.Add(num);
					bool flag2 = skipText;
					if (!flag2)
					{
						bool flag3 = string.IsNullOrEmpty(text);
						if (flag3)
						{
							ReusableCollectionItem recycledItemFromId = this.m_View.GetRecycledItemFromId(num);
							Label label = ((recycledItemFromId != null) ? recycledItemFromId.rootElement.Q(null, null) : null);
							text = ((label != null) ? label.text : string.Format("Item {0}", num));
						}
						else
						{
							text = "<Multiple>";
							skipText = true;
						}
					}
				}
			}
			this.m_SortedSelectedIds.Sort(new Comparison<int>(this.CompareId));
			return new StartDragArgs(text, DragVisualMode.Move);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00029610 File Offset: 0x00027810
		protected virtual int CompareId(int id1, int id2)
		{
			return id1.CompareTo(id2);
		}

		// Token: 0x060008F9 RID: 2297
		public abstract DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args);

		// Token: 0x060008FA RID: 2298
		public abstract void OnDrop(IListDragAndDropArgs args);

		// Token: 0x060008FB RID: 2299 RVA: 0x00002F4A File Offset: 0x0000114A
		public virtual void DragCleanup()
		{
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00002F4A File Offset: 0x0000114A
		public virtual void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition)
		{
		}

		// Token: 0x040004FD RID: 1277
		protected readonly BaseVerticalCollectionView m_View;

		// Token: 0x040004FE RID: 1278
		protected List<int> m_SortedSelectedIds = new List<int>();
	}
}
