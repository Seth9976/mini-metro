using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.UIElements
{
	// Token: 0x020000E0 RID: 224
	public class Columns : ICollection<Column>, IEnumerable<Column>, IEnumerable
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0001E053 File Offset: 0x0001C253
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x0001E05C File Offset: 0x0001C25C
		public string primaryColumnName
		{
			get
			{
				return this.m_PrimaryColumnName;
			}
			set
			{
				bool flag = this.m_PrimaryColumnName == value;
				if (!flag)
				{
					this.m_PrimaryColumnName = value;
					this.NotifyChange(ColumnsDataType.PrimaryColumn);
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001E08B File Offset: 0x0001C28B
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x0001E094 File Offset: 0x0001C294
		public bool reorderable
		{
			get
			{
				return this.m_Reorderable;
			}
			set
			{
				bool flag = this.m_Reorderable == value;
				if (!flag)
				{
					this.m_Reorderable = value;
					this.NotifyChange(ColumnsDataType.Reorderable);
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001E0C0 File Offset: 0x0001C2C0
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x0001E0C8 File Offset: 0x0001C2C8
		public bool resizable
		{
			get
			{
				return this.m_Resizable;
			}
			set
			{
				bool flag = this.m_Resizable == value;
				if (!flag)
				{
					this.m_Resizable = value;
					this.NotifyChange(ColumnsDataType.Resizable);
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001E0F4 File Offset: 0x0001C2F4
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x0001E0FC File Offset: 0x0001C2FC
		public bool resizePreview
		{
			get
			{
				return this.m_ResizePreview;
			}
			set
			{
				bool flag = this.m_ResizePreview == value;
				if (!flag)
				{
					this.m_ResizePreview = value;
					this.NotifyChange(ColumnsDataType.ResizePreview);
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001E128 File Offset: 0x0001C328
		internal IEnumerable<Column> displayList
		{
			get
			{
				this.InitOrderColumns();
				return this.m_DisplayColumns;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001E148 File Offset: 0x0001C348
		internal IEnumerable<Column> visibleList
		{
			get
			{
				this.UpdateVisibleColumns();
				return this.m_VisibleColumns;
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000686 RID: 1670 RVA: 0x0001E168 File Offset: 0x0001C368
		// (remove) Token: 0x06000687 RID: 1671 RVA: 0x0001E1A0 File Offset: 0x0001C3A0
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<ColumnsDataType> changed;

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001E1D5 File Offset: 0x0001C3D5
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0001E1E0 File Offset: 0x0001C3E0
		public Columns.StretchMode stretchMode
		{
			get
			{
				return this.m_StretchMode;
			}
			set
			{
				bool flag = this.m_StretchMode == value;
				if (!flag)
				{
					this.m_StretchMode = value;
					this.NotifyChange(ColumnsDataType.StretchMode);
				}
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600068A RID: 1674 RVA: 0x0001E20C File Offset: 0x0001C40C
		// (remove) Token: 0x0600068B RID: 1675 RVA: 0x0001E244 File Offset: 0x0001C444
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<Column, int> columnAdded;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600068C RID: 1676 RVA: 0x0001E27C File Offset: 0x0001C47C
		// (remove) Token: 0x0600068D RID: 1677 RVA: 0x0001E2B4 File Offset: 0x0001C4B4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<Column> columnRemoved;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x0600068E RID: 1678 RVA: 0x0001E2EC File Offset: 0x0001C4EC
		// (remove) Token: 0x0600068F RID: 1679 RVA: 0x0001E324 File Offset: 0x0001C524
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<Column, ColumnDataType> columnChanged;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000690 RID: 1680 RVA: 0x0001E35C File Offset: 0x0001C55C
		// (remove) Token: 0x06000691 RID: 1681 RVA: 0x0001E394 File Offset: 0x0001C594
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<Column> columnResized;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000692 RID: 1682 RVA: 0x0001E3CC File Offset: 0x0001C5CC
		// (remove) Token: 0x06000693 RID: 1683 RVA: 0x0001E404 File Offset: 0x0001C604
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<Column, int, int> columnReordered;

		// Token: 0x06000694 RID: 1684 RVA: 0x0001E43C File Offset: 0x0001C63C
		public bool IsPrimary(Column column)
		{
			return this.primaryColumnName == column.name || (string.IsNullOrEmpty(this.primaryColumnName) && column.visibleIndex == 0);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001E480 File Offset: 0x0001C680
		public IEnumerator<Column> GetEnumerator()
		{
			return this.m_Columns.GetEnumerator();
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001E4A0 File Offset: 0x0001C6A0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001E4B8 File Offset: 0x0001C6B8
		public void Add(Column item)
		{
			this.Insert(this.m_Columns.Count, item);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001E4D0 File Offset: 0x0001C6D0
		public void Clear()
		{
			while (this.m_Columns.Count > 0)
			{
				this.Remove(this.m_Columns[this.m_Columns.Count - 1]);
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001E514 File Offset: 0x0001C714
		public bool Contains(Column item)
		{
			return this.m_Columns.Contains(item);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001E534 File Offset: 0x0001C734
		public bool Contains(string name)
		{
			foreach (Column column in this.m_Columns)
			{
				bool flag = column.name == name;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001E598 File Offset: 0x0001C798
		public void CopyTo(Column[] array, int arrayIndex)
		{
			this.m_Columns.CopyTo(array, arrayIndex);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0001E5AC File Offset: 0x0001C7AC
		public bool Remove(Column column)
		{
			bool flag = column == null;
			if (flag)
			{
				throw new ArgumentException("Cannot remove null column");
			}
			bool flag2 = this.m_Columns.Remove(column);
			bool flag3;
			if (flag2)
			{
				List<Column> displayColumns = this.m_DisplayColumns;
				if (displayColumns != null)
				{
					displayColumns.Remove(column);
				}
				List<Column> visibleColumns = this.m_VisibleColumns;
				if (visibleColumns != null)
				{
					visibleColumns.Remove(column);
				}
				column.collection = null;
				column.changed -= this.OnColumnChanged;
				column.resized -= this.OnColumnResized;
				Action<Column> action = this.columnRemoved;
				if (action != null)
				{
					action(column);
				}
				flag3 = true;
			}
			else
			{
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001E650 File Offset: 0x0001C850
		private void OnColumnChanged(Column column, ColumnDataType type)
		{
			bool flag = type == ColumnDataType.Visibility;
			if (flag)
			{
				this.DirtyVisibleColumns();
			}
			Action<Column, ColumnDataType> action = this.columnChanged;
			if (action != null)
			{
				action(column, type);
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001E681 File Offset: 0x0001C881
		private void OnColumnResized(Column column)
		{
			Action<Column> action = this.columnResized;
			if (action != null)
			{
				action(column);
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0001E697 File Offset: 0x0001C897
		public int Count
		{
			get
			{
				return this.m_Columns.Count;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0001E6A4 File Offset: 0x0001C8A4
		public bool IsReadOnly
		{
			get
			{
				return this.m_Columns.IsReadOnly;
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001E6B4 File Offset: 0x0001C8B4
		public int IndexOf(Column column)
		{
			return this.m_Columns.IndexOf(column);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001E6D4 File Offset: 0x0001C8D4
		public void Insert(int index, Column column)
		{
			bool flag = column == null;
			if (flag)
			{
				throw new ArgumentException("Cannot insert null column");
			}
			bool flag2 = column.collection == this;
			if (flag2)
			{
				throw new ArgumentException("Already contains this column");
			}
			bool flag3 = column.collection != null;
			if (flag3)
			{
				column.collection.Remove(column);
			}
			this.m_Columns.Insert(index, column);
			bool flag4 = this.m_DisplayColumns != null;
			if (flag4)
			{
				this.m_DisplayColumns.Insert(index, column);
				this.DirtyVisibleColumns();
			}
			column.collection = this;
			column.changed += this.OnColumnChanged;
			column.resized += this.OnColumnResized;
			Action<Column, int> action = this.columnAdded;
			if (action != null)
			{
				action(column, index);
			}
		}

		// Token: 0x17000143 RID: 323
		public Column this[int index]
		{
			get
			{
				return this.m_Columns[index];
			}
		}

		// Token: 0x17000144 RID: 324
		public Column this[string name]
		{
			get
			{
				foreach (Column column in this.m_Columns)
				{
					bool flag = column.name == name;
					if (flag)
					{
						return column;
					}
				}
				return null;
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001E820 File Offset: 0x0001CA20
		public void ReorderDisplay(int from, int to)
		{
			this.InitOrderColumns();
			Column column = this.m_DisplayColumns[from];
			this.m_DisplayColumns.RemoveAt(from);
			this.m_DisplayColumns.Insert(to, column);
			this.DirtyVisibleColumns();
			Action<Column, int, int> action = this.columnReordered;
			if (action != null)
			{
				action(column, from, to);
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001E87C File Offset: 0x0001CA7C
		private void InitOrderColumns()
		{
			bool flag = this.m_DisplayColumns == null;
			if (flag)
			{
				this.m_DisplayColumns = new List<Column>(this);
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001E8A8 File Offset: 0x0001CAA8
		private void DirtyVisibleColumns()
		{
			this.m_VisibleColumnsDirty = true;
			bool flag = this.m_VisibleColumns != null;
			if (flag)
			{
				this.m_VisibleColumns.Clear();
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001E8D8 File Offset: 0x0001CAD8
		private void UpdateVisibleColumns()
		{
			bool flag = !this.m_VisibleColumnsDirty;
			if (!flag)
			{
				this.InitOrderColumns();
				bool flag2 = this.m_VisibleColumns == null;
				if (flag2)
				{
					this.m_VisibleColumns = new List<Column>(this.m_Columns.Count);
				}
				this.m_VisibleColumns.AddRange(this.m_DisplayColumns.FindAll((Column c) => c.visible));
				this.m_VisibleColumnsDirty = false;
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001E95E File Offset: 0x0001CB5E
		private void NotifyChange(ColumnsDataType type)
		{
			Action<ColumnsDataType> action = this.changed;
			if (action != null)
			{
				action(type);
			}
		}

		// Token: 0x04000391 RID: 913
		private IList<Column> m_Columns = new List<Column>();

		// Token: 0x04000392 RID: 914
		private List<Column> m_DisplayColumns;

		// Token: 0x04000393 RID: 915
		private List<Column> m_VisibleColumns;

		// Token: 0x04000394 RID: 916
		private bool m_VisibleColumnsDirty = true;

		// Token: 0x04000395 RID: 917
		private Columns.StretchMode m_StretchMode = Columns.StretchMode.GrowAndFill;

		// Token: 0x04000396 RID: 918
		private bool m_Reorderable = true;

		// Token: 0x04000397 RID: 919
		private bool m_Resizable = true;

		// Token: 0x04000398 RID: 920
		private bool m_ResizePreview;

		// Token: 0x04000399 RID: 921
		private string m_PrimaryColumnName;

		// Token: 0x020000E1 RID: 225
		public enum StretchMode
		{
			// Token: 0x040003A1 RID: 929
			Grow,
			// Token: 0x040003A2 RID: 930
			GrowAndFill
		}

		// Token: 0x020000E2 RID: 226
		internal class UxmlObjectFactory<T> : UxmlObjectFactory<T, Columns.UxmlObjectTraits<T>> where T : Columns, new()
		{
		}

		// Token: 0x020000E3 RID: 227
		internal class UxmlObjectTraits<T> : UnityEngine.UIElements.UxmlObjectTraits<T> where T : Columns
		{
			// Token: 0x060006AC RID: 1708 RVA: 0x0001E9B0 File Offset: 0x0001CBB0
			public override void Init(ref T obj, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ref obj, bag, cc);
				obj.primaryColumnName = this.m_PrimaryColumnName.GetValueFromBag(bag, cc);
				obj.stretchMode = this.m_StretchMode.GetValueFromBag(bag, cc);
				obj.reorderable = this.m_Reorderable.GetValueFromBag(bag, cc);
				obj.resizable = this.m_Resizable.GetValueFromBag(bag, cc);
				obj.resizePreview = this.m_ResizePreview.GetValueFromBag(bag, cc);
				List<Column> valueFromBag = this.m_Columns.GetValueFromBag(bag, cc);
				bool flag = valueFromBag != null;
				if (flag)
				{
					foreach (Column column in valueFromBag)
					{
						obj.Add(column);
					}
				}
			}

			// Token: 0x040003A3 RID: 931
			private readonly UxmlStringAttributeDescription m_PrimaryColumnName = new UxmlStringAttributeDescription
			{
				name = "primary-column-name"
			};

			// Token: 0x040003A4 RID: 932
			private readonly UxmlEnumAttributeDescription<Columns.StretchMode> m_StretchMode = new UxmlEnumAttributeDescription<Columns.StretchMode>
			{
				name = "stretch-mode",
				defaultValue = Columns.StretchMode.GrowAndFill
			};

			// Token: 0x040003A5 RID: 933
			private readonly UxmlBoolAttributeDescription m_Reorderable = new UxmlBoolAttributeDescription
			{
				name = "reorderable",
				defaultValue = true
			};

			// Token: 0x040003A6 RID: 934
			private readonly UxmlBoolAttributeDescription m_Resizable = new UxmlBoolAttributeDescription
			{
				name = "resizable",
				defaultValue = true
			};

			// Token: 0x040003A7 RID: 935
			private readonly UxmlBoolAttributeDescription m_ResizePreview = new UxmlBoolAttributeDescription
			{
				name = "resize-preview"
			};

			// Token: 0x040003A8 RID: 936
			private readonly UxmlObjectListAttributeDescription<Column> m_Columns = new UxmlObjectListAttributeDescription<Column>();
		}
	}
}
