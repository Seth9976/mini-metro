using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.UIElements.Internal;

namespace UnityEngine.UIElements
{
	// Token: 0x020000E5 RID: 229
	public class MultiColumnController : IDisposable
	{
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060006B1 RID: 1713 RVA: 0x0001EB70 File Offset: 0x0001CD70
		// (remove) Token: 0x060006B2 RID: 1714 RVA: 0x0001EBA8 File Offset: 0x0001CDA8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action columnSortingChanged;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060006B3 RID: 1715 RVA: 0x0001EBE0 File Offset: 0x0001CDE0
		// (remove) Token: 0x060006B4 RID: 1716 RVA: 0x0001EC18 File Offset: 0x0001CE18
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<ContextualMenuPopulateEvent, Column> headerContextMenuPopulateEvent;

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0001EC4D File Offset: 0x0001CE4D
		internal MultiColumnCollectionHeader header
		{
			get
			{
				return this.m_MultiColumnHeader;
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001EC58 File Offset: 0x0001CE58
		public MultiColumnController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns)
		{
			this.m_MultiColumnHeader = new MultiColumnCollectionHeader(columns, sortDescriptions, sortedColumns)
			{
				viewDataKey = MultiColumnController.k_HeaderViewDataKey
			};
			this.m_MultiColumnHeader.columnSortingChanged += this.OnColumnSortingChanged;
			this.m_MultiColumnHeader.contextMenuPopulateEvent += this.OnContextMenuPopulateEvent;
			this.m_MultiColumnHeader.columnResized += this.OnColumnResized;
			this.m_MultiColumnHeader.viewDataRestored += this.OnViewDataRestored;
			this.m_MultiColumnHeader.columns.columnAdded += this.OnColumnAdded;
			this.m_MultiColumnHeader.columns.columnRemoved += this.OnColumnRemoved;
			this.m_MultiColumnHeader.columns.columnReordered += this.OnColumnReordered;
			this.m_MultiColumnHeader.columns.columnChanged += this.OnColumnsChanged;
			this.m_MultiColumnHeader.columns.changed += this.OnColumnChanged;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001ED78 File Offset: 0x0001CF78
		private static void BindCellItem<T>(VisualElement ve, int rowIndex, Column column, T item)
		{
			bool flag = column.bindCell != null;
			if (flag)
			{
				column.bindCell(ve, rowIndex);
			}
			else
			{
				MultiColumnController.DefaultBindCellItem<T>(ve, column, item);
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001EDB0 File Offset: 0x0001CFB0
		private static void UnbindCellItem(VisualElement ve, int rowIndex, Column column)
		{
			Action<VisualElement, int> unbindCell = column.unbindCell;
			if (unbindCell != null)
			{
				unbindCell(ve, rowIndex);
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0001EDC8 File Offset: 0x0001CFC8
		private static VisualElement DefaultMakeCellItem()
		{
			Label label = new Label();
			label.AddToClassList(MultiColumnController.cellLabelUssClassName);
			return label;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001EDF0 File Offset: 0x0001CFF0
		private static void DefaultBindCellItem<T>(VisualElement ve, Column column, T item)
		{
			Label label = ve as Label;
			bool flag = label != null;
			if (flag)
			{
				label.text = item.ToString();
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001EE24 File Offset: 0x0001D024
		public VisualElement MakeItem()
		{
			VisualElement visualElement = new VisualElement
			{
				name = MultiColumnController.rowContainerUssClassName
			};
			visualElement.AddToClassList(MultiColumnController.rowContainerUssClassName);
			foreach (Column column in this.m_MultiColumnHeader.columns.visibleList)
			{
				VisualElement visualElement2 = new VisualElement();
				visualElement2.AddToClassList(MultiColumnController.cellUssClassName);
				Func<VisualElement> makeCell = column.makeCell;
				VisualElement visualElement3 = ((makeCell != null) ? makeCell() : null) ?? MultiColumnController.DefaultMakeCellItem();
				visualElement2.SetProperty(MultiColumnController.bindableElementPropertyName, visualElement3);
				visualElement2.Add(visualElement3);
				visualElement.Add(visualElement2);
			}
			return visualElement;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001EEEC File Offset: 0x0001D0EC
		public void BindItem<T>(VisualElement element, int index, T item)
		{
			int num = 0;
			foreach (Column column in this.m_MultiColumnHeader.columns.visibleList)
			{
				MultiColumnCollectionHeader.ColumnData columnData;
				bool flag = !this.m_MultiColumnHeader.columnDataMap.TryGetValue(column, out columnData);
				if (!flag)
				{
					VisualElement visualElement = element[num++];
					VisualElement visualElement2 = visualElement.GetProperty(MultiColumnController.bindableElementPropertyName) as VisualElement;
					MultiColumnController.BindCellItem<T>(visualElement2, index, column, item);
					visualElement.style.width = columnData.control.resolvedStyle.width;
					visualElement.SetProperty(MultiColumnController.k_BoundColumnVePropertyName, column);
				}
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001EFC4 File Offset: 0x0001D1C4
		public void UnbindItem(VisualElement element, int index)
		{
			foreach (VisualElement visualElement in element.Children())
			{
				Column column = visualElement.GetProperty(MultiColumnController.k_BoundColumnVePropertyName) as Column;
				bool flag = column == null;
				if (!flag)
				{
					VisualElement visualElement2 = visualElement.GetProperty(MultiColumnController.bindableElementPropertyName) as VisualElement;
					MultiColumnController.UnbindCellItem(visualElement2, index, column);
				}
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001F048 File Offset: 0x0001D248
		public void DestroyItem(VisualElement element)
		{
			foreach (VisualElement visualElement in element.Children())
			{
				Column column = visualElement.GetProperty(MultiColumnController.k_BoundColumnVePropertyName) as Column;
				bool flag = column == null;
				if (!flag)
				{
					VisualElement visualElement2 = visualElement.GetProperty(MultiColumnController.bindableElementPropertyName) as VisualElement;
					Action<VisualElement> destroyCell = column.destroyCell;
					if (destroyCell != null)
					{
						destroyCell(visualElement2);
					}
					visualElement.SetProperty(MultiColumnController.k_BoundColumnVePropertyName, null);
				}
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001F0E4 File Offset: 0x0001D2E4
		public void PrepareView(BaseVerticalCollectionView collectionView)
		{
			bool flag = this.m_View != null;
			if (flag)
			{
				Debug.LogWarning("Trying to initialize multi column view more than once. This shouldn't happen.");
			}
			else
			{
				this.m_View = collectionView;
				this.m_HeaderContainer = new VisualElement
				{
					name = MultiColumnController.headerContainerUssClassName
				};
				this.m_HeaderContainer.AddToClassList(MultiColumnController.headerContainerUssClassName);
				this.m_HeaderContainer.viewDataKey = MultiColumnController.k_HeaderContainerViewDataKey;
				collectionView.scrollView.hierarchy.Insert(0, this.m_HeaderContainer);
				this.m_HeaderContainer.Add(this.m_MultiColumnHeader);
				this.m_View.scrollView.horizontalScroller.valueChanged += this.OnHorizontalScrollerValueChanged;
				this.m_View.scrollView.contentViewport.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnViewportGeometryChanged), TrickleDown.NoTrickleDown);
				this.m_MultiColumnHeader.columnContainer.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnColumnContainerGeometryChanged), TrickleDown.NoTrickleDown);
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001F1E0 File Offset: 0x0001D3E0
		public void Dispose()
		{
			bool flag = this.m_View != null;
			if (flag)
			{
				this.m_View.scrollView.horizontalScroller.valueChanged -= this.OnHorizontalScrollerValueChanged;
				this.m_View.scrollView.contentViewport.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnViewportGeometryChanged), TrickleDown.NoTrickleDown);
				this.m_View = null;
			}
			this.m_MultiColumnHeader.columnContainer.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnColumnContainerGeometryChanged), TrickleDown.NoTrickleDown);
			this.m_MultiColumnHeader.columnSortingChanged -= this.OnColumnSortingChanged;
			this.m_MultiColumnHeader.contextMenuPopulateEvent -= this.OnContextMenuPopulateEvent;
			this.m_MultiColumnHeader.columnResized -= this.OnColumnResized;
			this.m_MultiColumnHeader.viewDataRestored -= this.OnViewDataRestored;
			this.m_MultiColumnHeader.columns.columnAdded -= this.OnColumnAdded;
			this.m_MultiColumnHeader.columns.columnRemoved -= this.OnColumnRemoved;
			this.m_MultiColumnHeader.columns.columnReordered -= this.OnColumnReordered;
			this.m_MultiColumnHeader.columns.columnChanged -= this.OnColumnsChanged;
			this.m_MultiColumnHeader.columns.changed -= this.OnColumnChanged;
			this.m_MultiColumnHeader.RemoveFromHierarchy();
			this.m_MultiColumnHeader.Dispose();
			this.m_MultiColumnHeader = null;
			this.m_HeaderContainer.RemoveFromHierarchy();
			this.m_HeaderContainer = null;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001F38A File Offset: 0x0001D58A
		private void OnHorizontalScrollerValueChanged(float v)
		{
			this.m_MultiColumnHeader.ScrollHorizontally(v);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001F39C File Offset: 0x0001D59C
		private void OnViewportGeometryChanged(GeometryChangedEvent evt)
		{
			float num = this.m_MultiColumnHeader.resolvedStyle.paddingLeft + this.m_MultiColumnHeader.resolvedStyle.paddingRight;
			this.m_MultiColumnHeader.style.maxWidth = evt.newRect.width - num;
			this.m_MultiColumnHeader.style.maxWidth = evt.newRect.width - num;
			this.UpdateContentContainer(this.m_View);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0001F425 File Offset: 0x0001D625
		private void OnColumnContainerGeometryChanged(GeometryChangedEvent evt)
		{
			this.UpdateContentContainer(this.m_View);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0001F438 File Offset: 0x0001D638
		private void UpdateContentContainer(BaseVerticalCollectionView collectionView)
		{
			float width = this.m_MultiColumnHeader.columnContainer.layout.width;
			float num = Mathf.Max(width, collectionView.scrollView.contentViewport.resolvedStyle.width);
			collectionView.scrollView.contentContainer.style.width = num;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0001F497 File Offset: 0x0001D697
		private void OnColumnSortingChanged()
		{
			Action action = this.columnSortingChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0001F4AB File Offset: 0x0001D6AB
		private void OnContextMenuPopulateEvent(ContextualMenuPopulateEvent evt, Column column)
		{
			Action<ContextualMenuPopulateEvent, Column> action = this.headerContextMenuPopulateEvent;
			if (action != null)
			{
				action(evt, column);
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001F4C4 File Offset: 0x0001D6C4
		private void OnColumnResized(int index, float width)
		{
			foreach (ReusableCollectionItem reusableCollectionItem in this.m_View.activeItems)
			{
				reusableCollectionItem.bindableElement.ElementAt(index).style.width = width;
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001F534 File Offset: 0x0001D734
		private void OnColumnAdded(Column column, int index)
		{
			this.m_View.Rebuild();
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001F534 File Offset: 0x0001D734
		private void OnColumnRemoved(Column column)
		{
			this.m_View.Rebuild();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001F544 File Offset: 0x0001D744
		private void OnColumnReordered(Column column, int from, int to)
		{
			bool isApplyingViewState = this.m_MultiColumnHeader.isApplyingViewState;
			if (!isApplyingViewState)
			{
				this.m_View.Rebuild();
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001F570 File Offset: 0x0001D770
		private void OnColumnsChanged(Column column, ColumnDataType type)
		{
			bool isApplyingViewState = this.m_MultiColumnHeader.isApplyingViewState;
			if (!isApplyingViewState)
			{
				bool flag = type == ColumnDataType.Visibility;
				if (flag)
				{
					this.m_View.ScheduleRebuild();
				}
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001F5A4 File Offset: 0x0001D7A4
		private void OnColumnChanged(ColumnsDataType type)
		{
			bool isApplyingViewState = this.m_MultiColumnHeader.isApplyingViewState;
			if (!isApplyingViewState)
			{
				bool flag = type == ColumnsDataType.PrimaryColumn;
				if (flag)
				{
					this.m_View.ScheduleRebuild();
				}
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001F534 File Offset: 0x0001D734
		private void OnViewDataRestored()
		{
			this.m_View.Rebuild();
		}

		// Token: 0x040003AB RID: 939
		private static readonly PropertyName k_BoundColumnVePropertyName = "__unity-multi-column-bound-column";

		// Token: 0x040003AC RID: 940
		internal static readonly PropertyName bindableElementPropertyName = "__unity-multi-column-bindable-element";

		// Token: 0x040003AD RID: 941
		internal static readonly string baseUssClassName = "unity-multi-column-view";

		// Token: 0x040003AE RID: 942
		private static readonly string k_HeaderContainerViewDataKey = "unity-multi-column-header-container";

		// Token: 0x040003AF RID: 943
		public static readonly string headerContainerUssClassName = MultiColumnController.baseUssClassName + "__header-container";

		// Token: 0x040003B0 RID: 944
		public static readonly string rowContainerUssClassName = MultiColumnController.baseUssClassName + "__row-container";

		// Token: 0x040003B1 RID: 945
		public static readonly string cellUssClassName = MultiColumnController.baseUssClassName + "__cell";

		// Token: 0x040003B2 RID: 946
		public static readonly string cellLabelUssClassName = MultiColumnController.cellUssClassName + "__label";

		// Token: 0x040003B3 RID: 947
		private static readonly string k_HeaderViewDataKey = "Header";

		// Token: 0x040003B6 RID: 950
		private BaseVerticalCollectionView m_View;

		// Token: 0x040003B7 RID: 951
		private VisualElement m_HeaderContainer;

		// Token: 0x040003B8 RID: 952
		private MultiColumnCollectionHeader m_MultiColumnHeader;
	}
}
