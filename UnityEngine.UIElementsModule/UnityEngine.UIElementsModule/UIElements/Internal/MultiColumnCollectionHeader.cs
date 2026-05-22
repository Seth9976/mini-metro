using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine.Pool;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000438 RID: 1080
	internal class MultiColumnCollectionHeader : VisualElement, IDisposable
	{
		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x0008770E File Offset: 0x0008590E
		internal bool isApplyingViewState
		{
			get
			{
				return this.m_ApplyingViewState;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x00087716 File Offset: 0x00085916
		public Dictionary<Column, MultiColumnCollectionHeader.ColumnData> columnDataMap { get; } = new Dictionary<Column, MultiColumnCollectionHeader.ColumnData>();

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x0008771E File Offset: 0x0008591E
		public ColumnLayout columnLayout { get; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x00087726 File Offset: 0x00085926
		public VisualElement columnContainer { get; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x0008772E File Offset: 0x0008592E
		public VisualElement resizeHandleContainer { get; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x00087736 File Offset: 0x00085936
		public IEnumerable<SortColumnDescription> sortedColumns
		{
			get
			{
				return this.m_SortedColumns;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x0008773E File Offset: 0x0008593E
		// (set) Token: 0x06001CE2 RID: 7394 RVA: 0x00087746 File Offset: 0x00085946
		public SortColumnDescriptions sortDescriptions
		{
			get
			{
				return this.m_SortDescriptions;
			}
			protected internal set
			{
				this.m_SortDescriptions = value;
				this.m_SortDescriptions.changed += this.UpdateSortedColumns;
				this.UpdateSortedColumns();
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x0008776F File Offset: 0x0008596F
		public Columns columns { get; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x00087777 File Offset: 0x00085977
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x00087780 File Offset: 0x00085980
		public bool sortingEnabled
		{
			get
			{
				return this.m_SortingEnabled;
			}
			set
			{
				bool flag = this.m_SortingEnabled == value;
				if (!flag)
				{
					this.m_SortingEnabled = value;
					this.UpdateSortingStatus();
					this.UpdateSortedColumns();
				}
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06001CE6 RID: 7398 RVA: 0x000877B4 File Offset: 0x000859B4
		// (remove) Token: 0x06001CE7 RID: 7399 RVA: 0x000877EC File Offset: 0x000859EC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<int, float> columnResized;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06001CE8 RID: 7400 RVA: 0x00087824 File Offset: 0x00085A24
		// (remove) Token: 0x06001CE9 RID: 7401 RVA: 0x0008785C File Offset: 0x00085A5C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action columnSortingChanged;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06001CEA RID: 7402 RVA: 0x00087894 File Offset: 0x00085A94
		// (remove) Token: 0x06001CEB RID: 7403 RVA: 0x000878CC File Offset: 0x00085ACC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<ContextualMenuPopulateEvent, Column> contextMenuPopulateEvent;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06001CEC RID: 7404 RVA: 0x00087904 File Offset: 0x00085B04
		// (remove) Token: 0x06001CED RID: 7405 RVA: 0x0008793C File Offset: 0x00085B3C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action viewDataRestored;

		// Token: 0x06001CEE RID: 7406 RVA: 0x00087974 File Offset: 0x00085B74
		public MultiColumnCollectionHeader(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns)
		{
			base.AddToClassList(MultiColumnCollectionHeader.ussClassName);
			this.columns = columns;
			this.m_SortedColumns = sortedColumns;
			this.sortDescriptions = sortDescriptions;
			this.columnContainer = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			this.columnContainer.AddToClassList(MultiColumnCollectionHeader.columnContainerUssClassName);
			base.Add(this.columnContainer);
			this.resizeHandleContainer = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			this.resizeHandleContainer.AddToClassList(MultiColumnCollectionHeader.handleContainerUssClassName);
			this.resizeHandleContainer.StretchToParentSize();
			base.Add(this.resizeHandleContainer);
			this.columnLayout = new ColumnLayout(columns);
			this.columnLayout.layoutRequested += this.ScheduleDoLayout;
			foreach (Column column in columns.visibleList)
			{
				this.OnColumnAdded(column);
			}
			this.columns.columnAdded += this.OnColumnAdded;
			this.columns.columnRemoved += this.OnColumnRemoved;
			this.columns.columnChanged += this.OnColumnChanged;
			this.columns.columnReordered += this.OnColumnReordered;
			this.columns.columnResized += this.OnColumnResized;
			this.AddManipulator(new ContextualMenuManipulator(new Action<ContextualMenuPopulateEvent>(this.OnContextualMenuManipulator)));
			base.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnGeometryChanged), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x00087B3C File Offset: 0x00085D3C
		private void ScheduleDoLayout()
		{
			bool doLayoutScheduled = this.m_DoLayoutScheduled;
			if (!doLayoutScheduled)
			{
				base.schedule.Execute(new Action(this.DoLayout));
				this.m_DoLayoutScheduled = true;
			}
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x00087B78 File Offset: 0x00085D78
		private void ResizeToFit()
		{
			this.columnLayout.ResizeToFit(base.layout.width);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00087BA0 File Offset: 0x00085DA0
		private void UpdateSortedColumns()
		{
			bool sortingUpdatesTemporarilyDisabled = this.m_SortingUpdatesTemporarilyDisabled;
			if (!sortingUpdatesTemporarilyDisabled)
			{
				List<MultiColumnCollectionHeader.SortedColumnState> list;
				using (CollectionPool<List<MultiColumnCollectionHeader.SortedColumnState>, MultiColumnCollectionHeader.SortedColumnState>.Get(out list))
				{
					bool sortingEnabled = this.sortingEnabled;
					if (sortingEnabled)
					{
						foreach (SortColumnDescription sortColumnDescription in this.sortDescriptions)
						{
							Column column = null;
							bool flag = sortColumnDescription.columnIndex != -1;
							if (flag)
							{
								column = this.columns[sortColumnDescription.columnIndex];
							}
							else
							{
								bool flag2 = !string.IsNullOrEmpty(sortColumnDescription.columnName);
								if (flag2)
								{
									column = this.columns[sortColumnDescription.columnName];
								}
							}
							bool flag3 = column != null && column.sortable;
							if (flag3)
							{
								sortColumnDescription.column = column;
								list.Add(new MultiColumnCollectionHeader.SortedColumnState(sortColumnDescription, sortColumnDescription.direction));
							}
							else
							{
								sortColumnDescription.column = null;
							}
						}
					}
					bool flag4 = this.m_OldSortedColumnStates.SequenceEqual(list);
					if (flag4)
					{
						return;
					}
					this.m_SortedColumns.Clear();
					foreach (MultiColumnCollectionHeader.SortedColumnState sortedColumnState in list)
					{
						this.m_SortedColumns.Add(sortedColumnState.columnDesc);
					}
					this.m_OldSortedColumnStates.CopyFrom(list);
				}
				this.SaveViewState();
				this.RaiseColumnSortingChanged();
			}
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00087D84 File Offset: 0x00085F84
		private void UpdateColumnControls()
		{
			bool flag = false;
			Column column = null;
			foreach (Column column2 in this.columns.visibleList)
			{
				flag |= column2.stretchable;
				MultiColumnCollectionHeader.ColumnData columnData = null;
				bool flag2 = this.columnDataMap.TryGetValue(column2, out columnData);
				if (flag2)
				{
					columnData.control.style.minWidth = column2.minWidth;
					columnData.control.style.maxWidth = column2.maxWidth;
					columnData.resizeHandle.style.display = ((this.columns.resizable && column2.resizable) ? DisplayStyle.Flex : DisplayStyle.None);
				}
				column = column2;
			}
			bool flag3 = flag;
			if (flag3)
			{
				this.columnContainer.style.flexGrow = 1f;
				MultiColumnCollectionHeader.ColumnData columnData2;
				bool flag4 = this.columns.stretchMode == Columns.StretchMode.GrowAndFill && this.columnDataMap.TryGetValue(column, out columnData2);
				if (flag4)
				{
					columnData2.resizeHandle.style.display = DisplayStyle.None;
				}
			}
			else
			{
				this.columnContainer.style.flexGrow = 0f;
			}
			this.UpdateSortingStatus();
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00087EF8 File Offset: 0x000860F8
		private void OnColumnAdded(Column column, int index)
		{
			this.OnColumnAdded(column);
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00087F04 File Offset: 0x00086104
		private void OnColumnAdded(Column column)
		{
			bool flag = this.columnDataMap.ContainsKey(column);
			if (!flag)
			{
				MultiColumnHeaderColumn multiColumnHeaderColumn = new MultiColumnHeaderColumn(column);
				MultiColumnHeaderColumnResizeHandle multiColumnHeaderColumnResizeHandle = new MultiColumnHeaderColumnResizeHandle();
				multiColumnHeaderColumn.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnColumnControlGeometryChanged), TrickleDown.NoTrickleDown);
				multiColumnHeaderColumn.clickable.clickedWithEventInfo += this.OnColumnClicked;
				multiColumnHeaderColumn.mover.activeChanged += this.OnMoveManipulatorActivated;
				multiColumnHeaderColumnResizeHandle.dragArea.AddManipulator(new ColumnResizer(column));
				this.columnDataMap[column] = new MultiColumnCollectionHeader.ColumnData
				{
					control = multiColumnHeaderColumn,
					resizeHandle = multiColumnHeaderColumnResizeHandle
				};
				bool visible = column.visible;
				if (visible)
				{
					this.columnContainer.Insert(column.visibleIndex, multiColumnHeaderColumn);
					this.resizeHandleContainer.Insert(column.visibleIndex, multiColumnHeaderColumnResizeHandle);
				}
				else
				{
					this.OnColumnRemoved(column);
				}
				this.UpdateColumnControls();
				this.SaveViewState();
			}
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00087FF8 File Offset: 0x000861F8
		private void OnColumnRemoved(Column column)
		{
			MultiColumnCollectionHeader.ColumnData columnData;
			bool flag = !this.columnDataMap.TryGetValue(column, out columnData);
			if (!flag)
			{
				this.CleanupColumnData(columnData);
				this.columnDataMap.Remove(column);
				this.UpdateColumnControls();
				this.SaveViewState();
			}
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x00088040 File Offset: 0x00086240
		private void OnColumnChanged(Column column, ColumnDataType type)
		{
			bool flag = type == ColumnDataType.Visibility;
			if (flag)
			{
				bool visible = column.visible;
				if (visible)
				{
					this.OnColumnAdded(column);
				}
				else
				{
					this.OnColumnRemoved(column);
				}
				this.ApplyColumnSorting();
			}
			this.UpdateColumnControls();
			bool flag2 = type == ColumnDataType.Visibility;
			if (flag2)
			{
				this.SaveViewState();
			}
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x00088094 File Offset: 0x00086294
		private void OnColumnReordered(Column column, int from, int to)
		{
			bool flag = !column.visible || from == to;
			if (!flag)
			{
				MultiColumnCollectionHeader.ColumnData columnData;
				bool flag2 = this.columnDataMap.TryGetValue(column, out columnData);
				if (flag2)
				{
					int num = column.visibleIndex;
					bool flag3 = num == this.columns.visibleList.Count<Column>() - 1;
					if (flag3)
					{
						columnData.control.BringToFront();
					}
					else
					{
						bool flag4 = to > from;
						if (flag4)
						{
							num++;
						}
						columnData.control.PlaceBehind(this.columnContainer[num]);
						columnData.resizeHandle.PlaceBehind(this.resizeHandleContainer[num]);
					}
				}
				this.UpdateColumnControls();
				this.SaveViewState();
			}
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x0008814E File Offset: 0x0008634E
		private void OnColumnResized(Column column)
		{
			this.SaveViewState();
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x00088158 File Offset: 0x00086358
		private void OnContextualMenuManipulator(ContextualMenuPopulateEvent evt)
		{
			Column column3 = null;
			bool flag = this.columns.visibleList.Count<Column>() > 0;
			foreach (Column column2 in this.columns.visibleList)
			{
				bool flag2 = this.columns.stretchMode == Columns.StretchMode.GrowAndFill && flag && column2.stretchable;
				if (flag2)
				{
					flag = false;
				}
				bool flag3 = column3 == null;
				if (flag3)
				{
					MultiColumnCollectionHeader.ColumnData columnData;
					bool flag4 = this.columnDataMap.TryGetValue(column2, out columnData);
					if (flag4)
					{
						bool flag5 = columnData.control.layout.Contains(evt.localMousePosition);
						if (flag5)
						{
							column3 = column2;
						}
					}
				}
			}
			evt.menu.AppendAction("Resize To Fit", delegate(DropdownMenuAction a)
			{
				this.ResizeToFit();
			}, flag ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);
			evt.menu.AppendSeparator(null);
			using (IEnumerator<Column> enumerator2 = this.columns.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Column column = enumerator2.Current;
					string text = column.title;
					bool flag6 = string.IsNullOrEmpty(text);
					if (flag6)
					{
						text = column.name;
					}
					bool flag7 = string.IsNullOrEmpty(text);
					if (flag7)
					{
						text = "Unnamed Column_" + column.index.ToString();
					}
					evt.menu.AppendAction(text, delegate(DropdownMenuAction a)
					{
						column.visible = !column.visible;
					}, delegate(DropdownMenuAction a)
					{
						bool flag8 = !string.IsNullOrEmpty(column.name) && this.columns.primaryColumnName == column.name;
						DropdownMenuAction.Status status;
						if (flag8)
						{
							status = DropdownMenuAction.Status.Disabled;
						}
						else
						{
							bool flag9 = !column.optional;
							if (flag9)
							{
								status = DropdownMenuAction.Status.Disabled;
							}
							else
							{
								bool visible = column.visible;
								if (visible)
								{
									status = DropdownMenuAction.Status.Checked;
								}
								else
								{
									status = DropdownMenuAction.Status.Normal;
								}
							}
						}
						return status;
					}, null);
				}
			}
			Action<ContextualMenuPopulateEvent, Column> action = this.contextMenuPopulateEvent;
			if (action != null)
			{
				action(evt, column3);
			}
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00088348 File Offset: 0x00086548
		private void OnMoveManipulatorActivated(ColumnMover mover)
		{
			this.resizeHandleContainer.style.display = (mover.active ? DisplayStyle.None : DisplayStyle.Flex);
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x00088370 File Offset: 0x00086570
		private void OnGeometryChanged(GeometryChangedEvent e)
		{
			bool flag = float.IsNaN(e.newRect.width) || float.IsNaN(e.newRect.height);
			if (!flag)
			{
				this.columnLayout.Dirty();
				bool flag2 = e.layoutPass > 2;
				if (flag2)
				{
					this.ScheduleDoLayout();
				}
				else
				{
					this.DoLayout();
				}
			}
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x000883DC File Offset: 0x000865DC
		private void DoLayout()
		{
			this.columnLayout.DoLayout(base.layout.width);
			this.m_DoLayoutScheduled = false;
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x0008840C File Offset: 0x0008660C
		private void OnColumnControlGeometryChanged(GeometryChangedEvent evt)
		{
			MultiColumnHeaderColumn multiColumnHeaderColumn = evt.target as MultiColumnHeaderColumn;
			bool flag = multiColumnHeaderColumn == null;
			if (!flag)
			{
				MultiColumnCollectionHeader.ColumnData columnData = this.columnDataMap[multiColumnHeaderColumn.column];
				columnData.resizeHandle.style.left = multiColumnHeaderColumn.layout.xMax;
				bool flag2 = Math.Abs(evt.newRect.width - evt.oldRect.width) < float.Epsilon;
				if (!flag2)
				{
					this.RaiseColumnResized(this.columnContainer.IndexOf(evt.target as VisualElement));
				}
			}
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x000884BC File Offset: 0x000866BC
		private void OnColumnClicked(EventBase evt)
		{
			bool flag = !this.sortingEnabled;
			if (!flag)
			{
				MultiColumnHeaderColumn multiColumnHeaderColumn = evt.currentTarget as MultiColumnHeaderColumn;
				bool flag2 = multiColumnHeaderColumn == null || !multiColumnHeaderColumn.column.sortable;
				if (!flag2)
				{
					IPointerEvent pointerEvent = evt as IPointerEvent;
					bool flag3 = pointerEvent != null;
					EventModifiers eventModifiers;
					if (flag3)
					{
						eventModifiers = pointerEvent.modifiers;
					}
					else
					{
						IMouseEvent mouseEvent = evt as IMouseEvent;
						bool flag4 = mouseEvent != null;
						if (!flag4)
						{
							return;
						}
						eventModifiers = mouseEvent.modifiers;
					}
					this.m_SortingUpdatesTemporarilyDisabled = true;
					try
					{
						this.UpdateSortColumnDescriptionsOnClick(multiColumnHeaderColumn.column, eventModifiers);
					}
					finally
					{
						this.m_SortingUpdatesTemporarilyDisabled = false;
					}
					this.UpdateSortedColumns();
				}
			}
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x00088578 File Offset: 0x00086778
		private void UpdateSortColumnDescriptionsOnClick(Column column, EventModifiers modifiers)
		{
			SortColumnDescription sortColumnDescription = this.sortDescriptions.FirstOrDefault((SortColumnDescription d) => d.column == column || (!string.IsNullOrEmpty(column.name) && d.columnName == column.name) || d.columnIndex == column.index);
			bool flag = sortColumnDescription != null;
			if (flag)
			{
				bool flag2 = modifiers == EventModifiers.Shift;
				if (flag2)
				{
					this.sortDescriptions.Remove(sortColumnDescription);
					return;
				}
				sortColumnDescription.direction = ((sortColumnDescription.direction == SortDirection.Ascending) ? SortDirection.Descending : SortDirection.Ascending);
			}
			else
			{
				sortColumnDescription = (string.IsNullOrEmpty(column.name) ? new SortColumnDescription(column.index, SortDirection.Ascending) : new SortColumnDescription(column.name, SortDirection.Ascending));
			}
			EventModifiers eventModifiers = EventModifiers.Control;
			RuntimePlatform platform = Application.platform;
			bool flag3 = platform == RuntimePlatform.OSXEditor || platform == RuntimePlatform.OSXPlayer;
			if (flag3)
			{
				eventModifiers = EventModifiers.Command;
			}
			bool flag4 = modifiers != eventModifiers;
			if (flag4)
			{
				this.sortDescriptions.Clear();
			}
			bool flag5 = !this.sortDescriptions.Contains(sortColumnDescription);
			if (flag5)
			{
				this.sortDescriptions.Add(sortColumnDescription);
			}
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x00088684 File Offset: 0x00086884
		public void ScrollHorizontally(float horizontalOffset)
		{
			base.transform.position = new Vector3(-horizontalOffset, base.transform.position.y, base.transform.position.z);
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x000886BA File Offset: 0x000868BA
		private void RaiseColumnResized(int columnIndex)
		{
			Action<int, float> action = this.columnResized;
			if (action != null)
			{
				action(columnIndex, this.columnContainer[columnIndex].resolvedStyle.width);
			}
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x000886E8 File Offset: 0x000868E8
		private void RaiseColumnSortingChanged()
		{
			this.ApplyColumnSorting();
			bool flag = !this.m_ApplyingViewState;
			if (flag)
			{
				Action action = this.columnSortingChanged;
				if (action != null)
				{
					action();
				}
			}
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x0008871C File Offset: 0x0008691C
		private void ApplyColumnSorting()
		{
			foreach (Column column in this.columns.visibleList)
			{
				MultiColumnCollectionHeader.ColumnData columnData;
				bool flag = !this.columnDataMap.TryGetValue(column, out columnData);
				if (!flag)
				{
					columnData.control.sortOrderLabel = "";
					columnData.control.RemoveFromClassList(MultiColumnHeaderColumn.sortedAscendingUssClassName);
					columnData.control.RemoveFromClassList(MultiColumnHeaderColumn.sortedDescendingUssClassName);
				}
			}
			List<MultiColumnCollectionHeader.ColumnData> list = new List<MultiColumnCollectionHeader.ColumnData>();
			foreach (SortColumnDescription sortColumnDescription in this.sortedColumns)
			{
				MultiColumnCollectionHeader.ColumnData columnData2;
				bool flag2 = this.columnDataMap.TryGetValue(sortColumnDescription.column, out columnData2);
				if (flag2)
				{
					list.Add(columnData2);
					bool flag3 = sortColumnDescription.direction == SortDirection.Ascending;
					if (flag3)
					{
						columnData2.control.AddToClassList(MultiColumnHeaderColumn.sortedAscendingUssClassName);
					}
					else
					{
						columnData2.control.AddToClassList(MultiColumnHeaderColumn.sortedDescendingUssClassName);
					}
				}
			}
			bool flag4 = list.Count > 1;
			if (flag4)
			{
				for (int i = 0; i < list.Count; i++)
				{
					list[i].control.sortOrderLabel = (i + 1).ToString();
				}
			}
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x000888A8 File Offset: 0x00086AA8
		private void UpdateSortingStatus()
		{
			bool flag = false;
			foreach (Column column in this.columns.visibleList)
			{
				MultiColumnCollectionHeader.ColumnData columnData;
				bool flag2 = !this.columnDataMap.TryGetValue(column, out columnData);
				if (!flag2)
				{
					bool flag3 = this.sortingEnabled && column.sortable;
					if (flag3)
					{
						flag = true;
					}
				}
			}
			foreach (Column column2 in this.columns.visibleList)
			{
				MultiColumnCollectionHeader.ColumnData columnData2;
				bool flag4 = !this.columnDataMap.TryGetValue(column2, out columnData2);
				if (!flag4)
				{
					bool flag5 = flag;
					if (flag5)
					{
						columnData2.control.AddToClassList(MultiColumnHeaderColumn.sortableUssClassName);
					}
					else
					{
						columnData2.control.RemoveFromClassList(MultiColumnHeaderColumn.sortableUssClassName);
					}
				}
			}
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x000889C0 File Offset: 0x00086BC0
		internal override void OnViewDataReady()
		{
			try
			{
				this.m_ApplyingViewState = true;
				base.OnViewDataReady();
				string fullHierarchicalViewDataKey = base.GetFullHierarchicalViewDataKey();
				this.m_ViewState = base.GetOrCreateViewData<MultiColumnCollectionHeader.ViewState>(this.m_ViewState, fullHierarchicalViewDataKey);
				this.m_ViewState.Apply(this);
				Action action = this.viewDataRestored;
				if (action != null)
				{
					action();
				}
			}
			finally
			{
				this.m_ApplyingViewState = false;
			}
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x00088A34 File Offset: 0x00086C34
		private void SaveViewState()
		{
			bool applyingViewState = this.m_ApplyingViewState;
			if (!applyingViewState)
			{
				MultiColumnCollectionHeader.ViewState viewState = this.m_ViewState;
				if (viewState != null)
				{
					viewState.Save(this);
				}
				base.SaveViewData();
			}
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x00088A68 File Offset: 0x00086C68
		private void CleanupColumnData(MultiColumnCollectionHeader.ColumnData data)
		{
			data.control.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnColumnControlGeometryChanged), TrickleDown.NoTrickleDown);
			data.control.clickable.clickedWithEventInfo -= this.OnColumnClicked;
			data.control.mover.activeChanged -= this.OnMoveManipulatorActivated;
			data.control.RemoveFromHierarchy();
			data.control.Dispose();
			data.resizeHandle.RemoveFromHierarchy();
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00088AF0 File Offset: 0x00086CF0
		public void Dispose()
		{
			this.sortDescriptions.changed -= this.UpdateSortedColumns;
			this.columnLayout.layoutRequested -= this.ScheduleDoLayout;
			this.columns.columnAdded -= this.OnColumnAdded;
			this.columns.columnRemoved -= this.OnColumnRemoved;
			this.columns.columnChanged -= this.OnColumnChanged;
			this.columns.columnReordered -= this.OnColumnReordered;
			this.columns.columnResized -= this.OnColumnResized;
			foreach (MultiColumnCollectionHeader.ColumnData columnData in this.columnDataMap.Values)
			{
				this.CleanupColumnData(columnData);
			}
			this.columnDataMap.Clear();
		}

		// Token: 0x0400104D RID: 4173
		public static readonly string ussClassName = "unity-multi-column-header";

		// Token: 0x0400104E RID: 4174
		public static readonly string columnContainerUssClassName = MultiColumnCollectionHeader.ussClassName + "__column-container";

		// Token: 0x0400104F RID: 4175
		public static readonly string handleContainerUssClassName = MultiColumnCollectionHeader.ussClassName + "__resize-handle-container";

		// Token: 0x04001050 RID: 4176
		public static readonly string reorderableUssClassName = MultiColumnCollectionHeader.ussClassName + "__header";

		// Token: 0x04001051 RID: 4177
		private bool m_SortingEnabled;

		// Token: 0x04001052 RID: 4178
		private List<SortColumnDescription> m_SortedColumns;

		// Token: 0x04001053 RID: 4179
		private SortColumnDescriptions m_SortDescriptions;

		// Token: 0x04001054 RID: 4180
		private List<MultiColumnCollectionHeader.SortedColumnState> m_OldSortedColumnStates = new List<MultiColumnCollectionHeader.SortedColumnState>();

		// Token: 0x04001055 RID: 4181
		private bool m_SortingUpdatesTemporarilyDisabled;

		// Token: 0x04001056 RID: 4182
		private MultiColumnCollectionHeader.ViewState m_ViewState;

		// Token: 0x04001057 RID: 4183
		private bool m_ApplyingViewState;

		// Token: 0x04001058 RID: 4184
		private bool m_DoLayoutScheduled;

		// Token: 0x02000439 RID: 1081
		[Serializable]
		private class ViewState
		{
			// Token: 0x06001D0B RID: 7435 RVA: 0x00088C60 File Offset: 0x00086E60
			internal void Save(MultiColumnCollectionHeader header)
			{
				this.m_SortDescriptions.Clear();
				this.m_OrderedColumnStates.Clear();
				foreach (SortColumnDescription sortColumnDescription in header.sortDescriptions)
				{
					this.m_SortDescriptions.Add(sortColumnDescription);
				}
				foreach (Column column in header.columns.displayList)
				{
					MultiColumnCollectionHeader.ViewState.ColumnState columnState = new MultiColumnCollectionHeader.ViewState.ColumnState
					{
						index = column.index,
						name = column.name,
						actualWidth = column.desiredWidth,
						width = column.width,
						visible = column.visible
					};
					this.m_OrderedColumnStates.Add(columnState);
				}
				this.m_HasPersistedData = true;
			}

			// Token: 0x06001D0C RID: 7436 RVA: 0x00088D70 File Offset: 0x00086F70
			internal void Apply(MultiColumnCollectionHeader header)
			{
				bool flag = !this.m_HasPersistedData;
				if (!flag)
				{
					int num = Math.Min(this.m_OrderedColumnStates.Count, header.columns.Count);
					int num2 = 0;
					int num3 = 0;
					while (num3 < this.m_OrderedColumnStates.Count && num2 < num)
					{
						MultiColumnCollectionHeader.ViewState.ColumnState columnState = this.m_OrderedColumnStates[num3];
						Column column = null;
						bool flag2 = !string.IsNullOrEmpty(columnState.name);
						if (flag2)
						{
							bool flag3 = header.columns.Contains(columnState.name);
							if (flag3)
							{
								column = header.columns[columnState.name];
							}
							goto IL_00E2;
						}
						bool flag4 = columnState.index > header.columns.Count - 1;
						if (!flag4)
						{
							column = header.columns[columnState.index];
							bool flag5 = !string.IsNullOrEmpty(column.name);
							if (flag5)
							{
								column = null;
							}
							goto IL_00E2;
						}
						IL_0135:
						num3++;
						continue;
						IL_00E2:
						bool flag6 = column == null;
						if (flag6)
						{
							goto IL_0135;
						}
						header.columns.ReorderDisplay(column.displayIndex, num2++);
						column.visible = columnState.visible;
						column.width = columnState.width;
						column.desiredWidth = columnState.actualWidth;
						goto IL_0135;
					}
					header.sortDescriptions.Clear();
					foreach (SortColumnDescription sortColumnDescription in this.m_SortDescriptions)
					{
						header.sortDescriptions.Add(sortColumnDescription);
					}
				}
			}

			// Token: 0x04001062 RID: 4194
			[SerializeField]
			private bool m_HasPersistedData;

			// Token: 0x04001063 RID: 4195
			[SerializeField]
			private List<SortColumnDescription> m_SortDescriptions = new List<SortColumnDescription>();

			// Token: 0x04001064 RID: 4196
			[SerializeField]
			private List<MultiColumnCollectionHeader.ViewState.ColumnState> m_OrderedColumnStates = new List<MultiColumnCollectionHeader.ViewState.ColumnState>();

			// Token: 0x0200043A RID: 1082
			[Serializable]
			private struct ColumnState
			{
				// Token: 0x04001065 RID: 4197
				public int index;

				// Token: 0x04001066 RID: 4198
				public string name;

				// Token: 0x04001067 RID: 4199
				public float actualWidth;

				// Token: 0x04001068 RID: 4200
				public Length width;

				// Token: 0x04001069 RID: 4201
				public bool visible;
			}
		}

		// Token: 0x0200043B RID: 1083
		internal class ColumnData
		{
			// Token: 0x170006AF RID: 1711
			// (get) Token: 0x06001D0E RID: 7438 RVA: 0x00088F53 File Offset: 0x00087153
			// (set) Token: 0x06001D0F RID: 7439 RVA: 0x00088F5B File Offset: 0x0008715B
			public MultiColumnHeaderColumn control { get; set; }

			// Token: 0x170006B0 RID: 1712
			// (get) Token: 0x06001D10 RID: 7440 RVA: 0x00088F64 File Offset: 0x00087164
			// (set) Token: 0x06001D11 RID: 7441 RVA: 0x00088F6C File Offset: 0x0008716C
			public MultiColumnHeaderColumnResizeHandle resizeHandle { get; set; }
		}

		// Token: 0x0200043C RID: 1084
		private struct SortedColumnState
		{
			// Token: 0x06001D13 RID: 7443 RVA: 0x00088F75 File Offset: 0x00087175
			public SortedColumnState(SortColumnDescription desc, SortDirection dir)
			{
				this.columnDesc = desc;
				this.direction = dir;
			}

			// Token: 0x0400106C RID: 4204
			public SortColumnDescription columnDesc;

			// Token: 0x0400106D RID: 4205
			public SortDirection direction;
		}
	}
}
