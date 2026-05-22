using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020000E6 RID: 230
	public class MultiColumnListView : BaseListView
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0001F671 File Offset: 0x0001D871
		public new MultiColumnListViewController viewController
		{
			get
			{
				return base.viewController as MultiColumnListViewController;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0001F67E File Offset: 0x0001D87E
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x0001F688 File Offset: 0x0001D888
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0001F6CF File Offset: 0x0001D8CF
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0001F6D8 File Offset: 0x0001D8D8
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

		// Token: 0x17000149 RID: 329
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x0001F734 File Offset: 0x0001D934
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

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001F76F File Offset: 0x0001D96F
		public MultiColumnListView()
			: this(new Columns())
		{
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001F780 File Offset: 0x0001D980
		public MultiColumnListView(Columns columns)
		{
			base.scrollView.viewDataKey = "unity-multi-column-scroll-view";
			this.columns = columns ?? new Columns();
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001F7CD File Offset: 0x0001D9CD
		protected override CollectionViewController CreateViewController()
		{
			return new MultiColumnListViewController(this.columns, this.sortColumnDescriptions, this.m_SortedColumns);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0001F7E8 File Offset: 0x0001D9E8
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

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001F8A7 File Offset: 0x0001DAA7
		private protected override void CreateVirtualizationController()
		{
			base.CreateVirtualizationController<ReusableMultiColumnListViewItem>();
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001F8B1 File Offset: 0x0001DAB1
		private void RaiseColumnSortingChanged()
		{
			Action action = this.columnSortingChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001F8C6 File Offset: 0x0001DAC6
		private void RaiseHeaderContextMenuPopulate(ContextualMenuPopulateEvent evt, Column column)
		{
			Action<ContextualMenuPopulateEvent, Column> action = this.headerContextMenuPopulateEvent;
			if (action != null)
			{
				action(evt, column);
			}
		}

		// Token: 0x040003B9 RID: 953
		private Columns m_Columns;

		// Token: 0x040003BA RID: 954
		private bool m_SortingEnabled;

		// Token: 0x040003BB RID: 955
		private SortColumnDescriptions m_SortColumnDescriptions = new SortColumnDescriptions();

		// Token: 0x040003BC RID: 956
		private List<SortColumnDescription> m_SortedColumns = new List<SortColumnDescription>();

		// Token: 0x040003BD RID: 957
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action columnSortingChanged;

		// Token: 0x040003BE RID: 958
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action<ContextualMenuPopulateEvent, Column> headerContextMenuPopulateEvent;

		// Token: 0x020000E7 RID: 231
		public new class UxmlFactory : UxmlFactory<MultiColumnListView, MultiColumnListView.UxmlTraits>
		{
		}

		// Token: 0x020000E8 RID: 232
		public new class UxmlTraits : BaseListView.UxmlTraits
		{
			// Token: 0x060006DD RID: 1757 RVA: 0x0001F8E8 File Offset: 0x0001DAE8
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				MultiColumnListView multiColumnListView = (MultiColumnListView)ve;
				multiColumnListView.sortingEnabled = this.m_SortingEnabled.GetValueFromBag(bag, cc);
				multiColumnListView.sortColumnDescriptions = this.m_SortColumnDescriptions.GetValueFromBag(bag, cc);
				multiColumnListView.columns = this.m_Columns.GetValueFromBag(bag, cc);
			}

			// Token: 0x040003BF RID: 959
			private readonly UxmlBoolAttributeDescription m_SortingEnabled = new UxmlBoolAttributeDescription
			{
				name = "sorting-enabled"
			};

			// Token: 0x040003C0 RID: 960
			private readonly UxmlObjectAttributeDescription<Columns> m_Columns = new UxmlObjectAttributeDescription<Columns>();

			// Token: 0x040003C1 RID: 961
			private readonly UxmlObjectAttributeDescription<SortColumnDescriptions> m_SortColumnDescriptions = new UxmlObjectAttributeDescription<SortColumnDescriptions>();
		}
	}
}
