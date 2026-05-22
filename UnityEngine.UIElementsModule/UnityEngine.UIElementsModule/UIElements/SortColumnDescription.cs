using System;
using System.Diagnostics;

namespace UnityEngine.UIElements
{
	// Token: 0x020000ED RID: 237
	[Serializable]
	public class SortColumnDescription
	{
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0001FC81 File Offset: 0x0001DE81
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x0001FC8C File Offset: 0x0001DE8C
		public string columnName
		{
			get
			{
				return this.m_ColumnName;
			}
			set
			{
				bool flag = this.m_ColumnName == value;
				if (!flag)
				{
					this.m_ColumnName = value;
					Action<SortColumnDescription> action = this.changed;
					if (action != null)
					{
						action(this);
					}
				}
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0001FCC6 File Offset: 0x0001DEC6
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0001FCD0 File Offset: 0x0001DED0
		public int columnIndex
		{
			get
			{
				return this.m_ColumnIndex;
			}
			set
			{
				bool flag = this.m_ColumnIndex == value;
				if (!flag)
				{
					this.m_ColumnIndex = value;
					Action<SortColumnDescription> action = this.changed;
					if (action != null)
					{
						action(this);
					}
				}
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0001FD07 File Offset: 0x0001DF07
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x0001FD0F File Offset: 0x0001DF0F
		public Column column { get; internal set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0001FD18 File Offset: 0x0001DF18
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x0001FD20 File Offset: 0x0001DF20
		public SortDirection direction
		{
			get
			{
				return this.m_SortDirection;
			}
			set
			{
				bool flag = this.m_SortDirection == value;
				if (!flag)
				{
					this.m_SortDirection = value;
					Action<SortColumnDescription> action = this.changed;
					if (action != null)
					{
						action(this);
					}
				}
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060006F7 RID: 1783 RVA: 0x0001FD58 File Offset: 0x0001DF58
		// (remove) Token: 0x060006F8 RID: 1784 RVA: 0x0001FD90 File Offset: 0x0001DF90
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<SortColumnDescription> changed;

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001FDC5 File Offset: 0x0001DFC5
		public SortColumnDescription()
		{
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001FDD6 File Offset: 0x0001DFD6
		public SortColumnDescription(int columnIndex, SortDirection direction)
		{
			this.columnIndex = columnIndex;
			this.direction = direction;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001FDF7 File Offset: 0x0001DFF7
		public SortColumnDescription(string columnName, SortDirection direction)
		{
			this.columnName = columnName;
			this.direction = direction;
		}

		// Token: 0x040003CE RID: 974
		[SerializeField]
		private int m_ColumnIndex = -1;

		// Token: 0x040003CF RID: 975
		[SerializeField]
		private string m_ColumnName;

		// Token: 0x040003D0 RID: 976
		[SerializeField]
		private SortDirection m_SortDirection;

		// Token: 0x020000EE RID: 238
		internal class UxmlObjectFactory<T> : UxmlObjectFactory<T, SortColumnDescription.UxmlObjectTraits<T>> where T : SortColumnDescription, new()
		{
		}

		// Token: 0x020000EF RID: 239
		internal class UxmlObjectTraits<T> : UnityEngine.UIElements.UxmlObjectTraits<T> where T : SortColumnDescription
		{
			// Token: 0x060006FD RID: 1789 RVA: 0x0001FE24 File Offset: 0x0001E024
			public override void Init(ref T obj, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ref obj, bag, cc);
				obj.columnName = this.m_ColumnName.GetValueFromBag(bag, cc);
				obj.columnIndex = this.m_ColumnIndex.GetValueFromBag(bag, cc);
				obj.direction = this.m_SortDescription.GetValueFromBag(bag, cc);
			}

			// Token: 0x040003D3 RID: 979
			private readonly UxmlStringAttributeDescription m_ColumnName = new UxmlStringAttributeDescription
			{
				name = "column-name"
			};

			// Token: 0x040003D4 RID: 980
			private readonly UxmlIntAttributeDescription m_ColumnIndex = new UxmlIntAttributeDescription
			{
				name = "column-index",
				defaultValue = -1
			};

			// Token: 0x040003D5 RID: 981
			private readonly UxmlEnumAttributeDescription<SortDirection> m_SortDescription = new UxmlEnumAttributeDescription<SortDirection>
			{
				name = "direction",
				defaultValue = SortDirection.Ascending
			};
		}
	}
}
