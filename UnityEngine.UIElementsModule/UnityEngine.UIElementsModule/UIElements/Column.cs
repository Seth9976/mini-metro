using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.UIElements
{
	// Token: 0x020000D7 RID: 215
	public class Column
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0001BC80 File Offset: 0x00019E80
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0001BC88 File Offset: 0x00019E88
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				bool flag = this.m_Name == value;
				if (!flag)
				{
					this.m_Name = value;
					this.NotifyChange(ColumnDataType.Name);
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0001BCB7 File Offset: 0x00019EB7
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0001BCC0 File Offset: 0x00019EC0
		public string title
		{
			get
			{
				return this.m_Title;
			}
			set
			{
				bool flag = this.m_Title == value;
				if (!flag)
				{
					this.m_Title = value;
					this.NotifyChange(ColumnDataType.Title);
				}
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0001BCEF File Offset: 0x00019EEF
		public Background icon
		{
			get
			{
				return this.m_Icon;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001BCF7 File Offset: 0x00019EF7
		internal int index
		{
			get
			{
				Columns collection = this.collection;
				return (collection != null) ? collection.IndexOf(this) : (-1);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0001BD0C File Offset: 0x00019F0C
		internal int displayIndex
		{
			get
			{
				Columns collection = this.collection;
				List<Column> list = ((collection != null) ? collection.displayList : null) as List<Column>;
				return (list != null) ? list.IndexOf(this) : (-1);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001BD32 File Offset: 0x00019F32
		internal int visibleIndex
		{
			get
			{
				Columns collection = this.collection;
				List<Column> list = ((collection != null) ? collection.visibleList : null) as List<Column>;
				return (list != null) ? list.IndexOf(this) : (-1);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0001BD58 File Offset: 0x00019F58
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x0001BD60 File Offset: 0x00019F60
		public bool visible
		{
			get
			{
				return this.m_Visible;
			}
			set
			{
				bool flag = this.m_Visible == value;
				if (!flag)
				{
					this.m_Visible = value;
					this.NotifyChange(ColumnDataType.Visibility);
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001BD8C File Offset: 0x00019F8C
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0001BD94 File Offset: 0x00019F94
		public Length width
		{
			get
			{
				return this.m_Width;
			}
			set
			{
				bool flag = this.m_Width == value;
				if (!flag)
				{
					this.m_Width = value;
					this.desiredWidth = float.NaN;
					this.NotifyChange(ColumnDataType.Width);
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001BDCF File Offset: 0x00019FCF
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0001BDD8 File Offset: 0x00019FD8
		public Length minWidth
		{
			get
			{
				return this.m_MinWidth;
			}
			set
			{
				bool flag = this.m_MinWidth == value;
				if (!flag)
				{
					this.m_MinWidth = value;
					this.NotifyChange(ColumnDataType.MinWidth);
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0001BE07 File Offset: 0x0001A007
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0001BE10 File Offset: 0x0001A010
		public Length maxWidth
		{
			get
			{
				return this.m_MaxWidth;
			}
			set
			{
				bool flag = this.m_MaxWidth == value;
				if (!flag)
				{
					this.m_MaxWidth = value;
					this.NotifyChange(ColumnDataType.MaxWidth);
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001BE3F File Offset: 0x0001A03F
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0001BE48 File Offset: 0x0001A048
		internal float desiredWidth
		{
			get
			{
				return this.m_DesiredWidth;
			}
			set
			{
				bool flag = this.m_DesiredWidth == value;
				if (!flag)
				{
					this.m_DesiredWidth = value;
					Action<Column> action = this.resized;
					if (action != null)
					{
						action(this);
					}
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0001BE7F File Offset: 0x0001A07F
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x0001BE88 File Offset: 0x0001A088
		public bool sortable
		{
			get
			{
				return this.m_Sortable;
			}
			set
			{
				bool flag = this.m_Sortable == value;
				if (!flag)
				{
					this.m_Sortable = value;
					this.NotifyChange(ColumnDataType.Sortable);
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0001BEB4 File Offset: 0x0001A0B4
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0001BEBC File Offset: 0x0001A0BC
		public bool stretchable
		{
			get
			{
				return this.m_Stretchable;
			}
			set
			{
				bool flag = this.m_Stretchable == value;
				if (!flag)
				{
					this.m_Stretchable = value;
					this.NotifyChange(ColumnDataType.Stretchable);
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0001BEE8 File Offset: 0x0001A0E8
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0001BEF0 File Offset: 0x0001A0F0
		public bool optional
		{
			get
			{
				return this.m_Optional;
			}
			set
			{
				bool flag = this.m_Optional == value;
				if (!flag)
				{
					this.m_Optional = value;
					this.NotifyChange(ColumnDataType.Optional);
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0001BF1D File Offset: 0x0001A11D
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0001BF28 File Offset: 0x0001A128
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
					this.NotifyChange(ColumnDataType.Resizable);
				}
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001BF55 File Offset: 0x0001A155
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x0001BF60 File Offset: 0x0001A160
		public Func<VisualElement> makeHeader
		{
			get
			{
				return this.m_MakeHeader;
			}
			set
			{
				bool flag = this.m_MakeHeader == value;
				if (!flag)
				{
					this.m_MakeHeader = value;
					this.NotifyChange(ColumnDataType.HeaderTemplate);
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001BF90 File Offset: 0x0001A190
		public Action<VisualElement> bindHeader
		{
			get
			{
				return this.m_BindHeader;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001BF98 File Offset: 0x0001A198
		public Action<VisualElement> unbindHeader
		{
			get
			{
				return this.m_UnbindHeader;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001BFA0 File Offset: 0x0001A1A0
		public Action<VisualElement> destroyHeader
		{
			get
			{
				return this.m_DestroyHeader;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001BFA8 File Offset: 0x0001A1A8
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001BFB0 File Offset: 0x0001A1B0
		public Func<VisualElement> makeCell
		{
			get
			{
				return this.m_MakeCell;
			}
			set
			{
				bool flag = this.m_MakeCell == value;
				if (!flag)
				{
					this.m_MakeCell = value;
					this.NotifyChange(ColumnDataType.CellTemplate);
				}
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001BFE0 File Offset: 0x0001A1E0
		public Action<VisualElement, int> bindCell
		{
			get
			{
				return this.m_BindCell;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001BFE8 File Offset: 0x0001A1E8
		public Action<VisualElement, int> unbindCell
		{
			get
			{
				return this.m_UnbindCellItem;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001BFF0 File Offset: 0x0001A1F0
		public Action<VisualElement> destroyCell { get; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0001BFF8 File Offset: 0x0001A1F8
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x0001C000 File Offset: 0x0001A200
		public Columns collection { get; internal set; }

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600063C RID: 1596 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x0600063D RID: 1597 RVA: 0x0001C044 File Offset: 0x0001A244
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<Column, ColumnDataType> changed;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x0600063E RID: 1598 RVA: 0x0001C07C File Offset: 0x0001A27C
		// (remove) Token: 0x0600063F RID: 1599 RVA: 0x0001C0B4 File Offset: 0x0001A2B4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<Column> resized;

		// Token: 0x06000640 RID: 1600 RVA: 0x0001C0E9 File Offset: 0x0001A2E9
		private void NotifyChange(ColumnDataType type)
		{
			Action<Column, ColumnDataType> action = this.changed;
			if (action != null)
			{
				action(this, type);
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0001C100 File Offset: 0x0001A300
		internal float GetWidth(float layoutWidth)
		{
			return (this.width.unit == LengthUnit.Pixel) ? this.width.value : (this.width.value * layoutWidth / 100f);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001C148 File Offset: 0x0001A348
		internal float GetMaxWidth(float layoutWidth)
		{
			return (this.maxWidth.unit == LengthUnit.Pixel) ? this.maxWidth.value : (this.maxWidth.value * layoutWidth / 100f);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001C190 File Offset: 0x0001A390
		internal float GetMinWidth(float layoutWidth)
		{
			return (this.minWidth.unit == LengthUnit.Pixel) ? this.minWidth.value : (this.minWidth.value * layoutWidth / 100f);
		}

		// Token: 0x0400034B RID: 843
		private static readonly string k_InvalidTemplateError = "Not Found";

		// Token: 0x0400034C RID: 844
		private string m_Name;

		// Token: 0x0400034D RID: 845
		private string m_Title;

		// Token: 0x0400034E RID: 846
		private Background m_Icon;

		// Token: 0x0400034F RID: 847
		private bool m_Visible = true;

		// Token: 0x04000350 RID: 848
		private Length m_Width = 0f;

		// Token: 0x04000351 RID: 849
		private Length m_MinWidth = 35f;

		// Token: 0x04000352 RID: 850
		private Length m_MaxWidth = 8388608f;

		// Token: 0x04000353 RID: 851
		private float m_DesiredWidth = float.NaN;

		// Token: 0x04000354 RID: 852
		private bool m_Stretchable;

		// Token: 0x04000355 RID: 853
		private bool m_Sortable = true;

		// Token: 0x04000356 RID: 854
		private bool m_Optional = true;

		// Token: 0x04000357 RID: 855
		private bool m_Resizable = true;

		// Token: 0x04000358 RID: 856
		private Func<VisualElement> m_MakeHeader;

		// Token: 0x04000359 RID: 857
		private Action<VisualElement> m_BindHeader;

		// Token: 0x0400035A RID: 858
		private Action<VisualElement> m_UnbindHeader;

		// Token: 0x0400035B RID: 859
		private Action<VisualElement> m_DestroyHeader;

		// Token: 0x0400035C RID: 860
		private Func<VisualElement> m_MakeCell;

		// Token: 0x0400035D RID: 861
		private Action<VisualElement, int> m_BindCell;

		// Token: 0x0400035E RID: 862
		private Action<VisualElement, int> m_UnbindCellItem;

		// Token: 0x020000D8 RID: 216
		internal class UxmlObjectFactory<T> : UxmlObjectFactory<T, Column.UxmlObjectTraits<T>> where T : Column, new()
		{
		}

		// Token: 0x020000D9 RID: 217
		internal class UxmlObjectTraits<T> : UnityEngine.UIElements.UxmlObjectTraits<T> where T : Column
		{
			// Token: 0x06000647 RID: 1607 RVA: 0x0001C258 File Offset: 0x0001A458
			private static Length ParseLength(string str, Length defaultValue)
			{
				float num = defaultValue.value;
				LengthUnit lengthUnit = defaultValue.unit;
				int num2 = 0;
				int num3 = -1;
				for (int i = 0; i < str.Length; i++)
				{
					char c = str[i];
					bool flag = char.IsLetter(c) || c == '%';
					if (flag)
					{
						num3 = i;
						break;
					}
					num2++;
				}
				string text = str.Substring(0, num2);
				string text2 = string.Empty;
				bool flag2 = num3 > 0;
				if (flag2)
				{
					text2 = str.Substring(num3, str.Length - num3).ToLowerInvariant();
				}
				float num4;
				bool flag3 = float.TryParse(text, out num4);
				if (flag3)
				{
					num = num4;
				}
				string text3 = text2;
				string text4 = text3;
				if (!(text4 == "px"))
				{
					if (text4 == "%")
					{
						lengthUnit = LengthUnit.Percent;
					}
				}
				else
				{
					lengthUnit = LengthUnit.Pixel;
				}
				return new Length(num, lengthUnit);
			}

			// Token: 0x06000648 RID: 1608 RVA: 0x0001C344 File Offset: 0x0001A544
			public override void Init(ref T obj, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ref obj, bag, cc);
				obj.name = this.m_Name.GetValueFromBag(bag, cc);
				obj.title = this.m_Text.GetValueFromBag(bag, cc);
				obj.visible = this.m_Visible.GetValueFromBag(bag, cc);
				obj.width = Column.UxmlObjectTraits<T>.ParseLength(this.m_Width.GetValueFromBag(bag, cc), default(Length));
				obj.maxWidth = Column.UxmlObjectTraits<T>.ParseLength(this.m_MaxWidth.GetValueFromBag(bag, cc), new Length(8388608f));
				obj.minWidth = Column.UxmlObjectTraits<T>.ParseLength(this.m_MinWidth.GetValueFromBag(bag, cc), new Length(35f));
				obj.sortable = this.m_Sortable.GetValueFromBag(bag, cc);
				obj.stretchable = this.m_Stretch.GetValueFromBag(bag, cc);
				obj.optional = this.m_Optional.GetValueFromBag(bag, cc);
				obj.resizable = this.m_Resizable.GetValueFromBag(bag, cc);
				string valueFromBag = this.m_HeaderTemplateId.GetValueFromBag(bag, cc);
				bool flag = !string.IsNullOrEmpty(valueFromBag);
				if (flag)
				{
					Column.UxmlObjectTraits<T>.<>c__DisplayClass15_0 CS$<>8__locals1 = new Column.UxmlObjectTraits<T>.<>c__DisplayClass15_0();
					Column.UxmlObjectTraits<T>.<>c__DisplayClass15_0 CS$<>8__locals2 = CS$<>8__locals1;
					VisualTreeAsset visualTreeAsset = cc.visualTreeAsset;
					CS$<>8__locals2.asset = ((visualTreeAsset != null) ? visualTreeAsset.ResolveTemplate(valueFromBag) : null);
					obj.makeHeader = delegate
					{
						bool flag3 = CS$<>8__locals1.asset != null;
						VisualElement visualElement;
						if (flag3)
						{
							visualElement = CS$<>8__locals1.asset.Instantiate();
						}
						else
						{
							visualElement = new Label(Column.k_InvalidTemplateError);
						}
						return visualElement;
					};
				}
				string valueFromBag2 = this.m_CellTemplateId.GetValueFromBag(bag, cc);
				bool flag2 = !string.IsNullOrEmpty(valueFromBag2);
				if (flag2)
				{
					Column.UxmlObjectTraits<T>.<>c__DisplayClass15_1 CS$<>8__locals3 = new Column.UxmlObjectTraits<T>.<>c__DisplayClass15_1();
					Column.UxmlObjectTraits<T>.<>c__DisplayClass15_1 CS$<>8__locals4 = CS$<>8__locals3;
					VisualTreeAsset visualTreeAsset2 = cc.visualTreeAsset;
					CS$<>8__locals4.asset = ((visualTreeAsset2 != null) ? visualTreeAsset2.ResolveTemplate(valueFromBag2) : null);
					obj.makeCell = delegate
					{
						bool flag4 = CS$<>8__locals3.asset != null;
						VisualElement visualElement2;
						if (flag4)
						{
							visualElement2 = CS$<>8__locals3.asset.Instantiate();
						}
						else
						{
							visualElement2 = new Label(Column.k_InvalidTemplateError);
						}
						return visualElement2;
					};
				}
			}

			// Token: 0x04000363 RID: 867
			private UxmlStringAttributeDescription m_Name = new UxmlStringAttributeDescription
			{
				name = "name"
			};

			// Token: 0x04000364 RID: 868
			private UxmlStringAttributeDescription m_Text = new UxmlStringAttributeDescription
			{
				name = "title"
			};

			// Token: 0x04000365 RID: 869
			private UxmlBoolAttributeDescription m_Visible = new UxmlBoolAttributeDescription
			{
				name = "visible",
				defaultValue = true
			};

			// Token: 0x04000366 RID: 870
			private UxmlStringAttributeDescription m_Width = new UxmlStringAttributeDescription
			{
				name = "width"
			};

			// Token: 0x04000367 RID: 871
			private UxmlStringAttributeDescription m_MinWidth = new UxmlStringAttributeDescription
			{
				name = "min-width"
			};

			// Token: 0x04000368 RID: 872
			private UxmlStringAttributeDescription m_MaxWidth = new UxmlStringAttributeDescription
			{
				name = "max-width"
			};

			// Token: 0x04000369 RID: 873
			private UxmlBoolAttributeDescription m_Stretch = new UxmlBoolAttributeDescription
			{
				name = "stretchable"
			};

			// Token: 0x0400036A RID: 874
			private UxmlBoolAttributeDescription m_Sortable = new UxmlBoolAttributeDescription
			{
				name = "sortable",
				defaultValue = true
			};

			// Token: 0x0400036B RID: 875
			private UxmlBoolAttributeDescription m_Optional = new UxmlBoolAttributeDescription
			{
				name = "optional",
				defaultValue = true
			};

			// Token: 0x0400036C RID: 876
			private UxmlBoolAttributeDescription m_Resizable = new UxmlBoolAttributeDescription
			{
				name = "resizable",
				defaultValue = true
			};

			// Token: 0x0400036D RID: 877
			private UxmlStringAttributeDescription m_HeaderTemplateId = new UxmlStringAttributeDescription
			{
				name = "header-template"
			};

			// Token: 0x0400036E RID: 878
			private UxmlStringAttributeDescription m_CellTemplateId = new UxmlStringAttributeDescription
			{
				name = "cell-template"
			};
		}
	}
}
