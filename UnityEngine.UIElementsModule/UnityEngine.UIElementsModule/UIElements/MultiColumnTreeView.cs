using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020000E9 RID: 233
	public class MultiColumnTreeView : BaseTreeView
	{
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0001F979 File Offset: 0x0001DB79
		public new MultiColumnTreeViewController viewController
		{
			get
			{
				return base.viewController as MultiColumnTreeViewController;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0001F986 File Offset: 0x0001DB86
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x0001F990 File Offset: 0x0001DB90
		public Columns columns
		{
			get
			{
				return this.m_Columns;
			}
			private set
			{
				bool flag = value == null;
				if (flag)
				{
					this.m_Columns.Clear();
				}
				else
				{
					this.m_Columns = value;
					bool flag2 = this.m_Columns.Count > 0;
					if (flag2)
					{
						base.GetOrCreateViewController();
					}
				}
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0001F9D7 File Offset: 0x0001DBD7
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0001F9E0 File Offset: 0x0001DBE0
		public SortColumnDescriptions sortColumnDescriptions
		{
			get
			{
				return this.m_SortColumnDescriptions;
			}
			private set
			{
				bool flag = value == null;
				if (flag)
				{
					this.m_SortColumnDescriptions.Clear();
				}
				else
				{
					this.m_SortColumnDescriptions = value;
					bool flag2 = this.viewController != null;
					if (flag2)
					{
						this.viewController.columnController.header.sortDescriptions = value;
						this.RaiseColumnSortingChanged();
					}
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x0001FA3C File Offset: 0x0001DC3C
		public bool sortingEnabled
		{
			set
			{
				this.m_SortingEnabled = value;
				bool flag = this.viewController != null;
				if (flag)
				{
					this.viewController.columnController.header.sortingEnabled = value;
				}
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001FA77 File Offset: 0x0001DC77
		public MultiColumnTreeView()
			: this(new Columns())
		{
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001FA88 File Offset: 0x0001DC88
		public MultiColumnTreeView(Columns columns)
		{
			base.scrollView.viewDataKey = "unity-multi-column-scroll-view";
			this.columns = columns ?? new Columns();
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001FAD5 File Offset: 0x0001DCD5
		protected override CollectionViewController CreateViewController()
		{
			return new DefaultMultiColumnTreeViewController<object>(this.columns, this.sortColumnDescriptions, this.m_SortedColumns);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0001FAF0 File Offset: 0x0001DCF0
		public override void SetViewController(CollectionViewController controller)
		{
			bool flag = this.viewController != null;
			if (flag)
			{
				this.viewController.columnController.columnSortingChanged -= this.RaiseColumnSortingChanged;
				this.viewController.columnController.headerContextMenuPopulateEvent -= this.RaiseHeaderContextMenuPopulate;
			}
			base.SetViewController(controller);
			bool flag2 = this.viewController != null;
			if (flag2)
			{
				this.viewController.header.sortingEnabled = this.m_SortingEnabled;
				this.viewController.columnController.columnSortingChanged += this.RaiseColumnSortingChanged;
				this.viewController.columnController.headerContextMenuPopulateEvent += this.RaiseHeaderContextMenuPopulate;
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001FBAF File Offset: 0x0001DDAF
		private protected override void CreateVirtualizationController()
		{
			base.CreateVirtualizationController<ReusableMultiColumnTreeViewItem>();
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0001FBB9 File Offset: 0x0001DDB9
		private void RaiseColumnSortingChanged()
		{
			Action action = this.columnSortingChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001FBCE File Offset: 0x0001DDCE
		private void RaiseHeaderContextMenuPopulate(ContextualMenuPopulateEvent evt, Column column)
		{
			Action<ContextualMenuPopulateEvent, Column> action = this.headerContextMenuPopulateEvent;
			if (action != null)
			{
				action(evt, column);
			}
		}

		// Token: 0x040003C2 RID: 962
		private Columns m_Columns;

		// Token: 0x040003C3 RID: 963
		private bool m_SortingEnabled;

		// Token: 0x040003C4 RID: 964
		private SortColumnDescriptions m_SortColumnDescriptions = new SortColumnDescriptions();

		// Token: 0x040003C5 RID: 965
		private List<SortColumnDescription> m_SortedColumns = new List<SortColumnDescription>();

		// Token: 0x040003C6 RID: 966
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action columnSortingChanged;

		// Token: 0x040003C7 RID: 967
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action<ContextualMenuPopulateEvent, Column> headerContextMenuPopulateEvent;

		// Token: 0x020000EA RID: 234
		public new class UxmlFactory : UxmlFactory<MultiColumnTreeView, MultiColumnTreeView.UxmlTraits>
		{
		}

		// Token: 0x020000EB RID: 235
		public new class UxmlTraits : BaseTreeView.UxmlTraits
		{
			// Token: 0x060006ED RID: 1773 RVA: 0x0001FBF0 File Offset: 0x0001DDF0
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				MultiColumnTreeView multiColumnTreeView = (MultiColumnTreeView)ve;
				multiColumnTreeView.sortingEnabled = this.m_SortingEnabled.GetValueFromBag(bag, cc);
				multiColumnTreeView.sortColumnDescriptions = this.m_SortColumnDescriptions.GetValueFromBag(bag, cc);
				multiColumnTreeView.columns = this.m_Columns.GetValueFromBag(bag, cc);
			}

			// Token: 0x040003C8 RID: 968
			private readonly UxmlBoolAttributeDescription m_SortingEnabled = new UxmlBoolAttributeDescription
			{
				name = "sorting-enabled"
			};

			// Token: 0x040003C9 RID: 969
			private readonly UxmlObjectAttributeDescription<Columns> m_Columns = new UxmlObjectAttributeDescription<Columns>();

			// Token: 0x040003CA RID: 970
			private readonly UxmlObjectAttributeDescription<SortColumnDescriptions> m_SortColumnDescriptions = new UxmlObjectAttributeDescription<SortColumnDescriptions>();
		}
	}
}
