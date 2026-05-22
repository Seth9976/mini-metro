using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200011F RID: 287
	public class TreeView : BaseTreeView
	{
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x000256F6 File Offset: 0x000238F6
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x00025700 File Offset: 0x00023900
		public Func<VisualElement> makeItem
		{
			get
			{
				return this.m_MakeItem;
			}
			set
			{
				bool flag = value != this.m_MakeItem;
				if (flag)
				{
					this.m_MakeItem = value;
					base.Rebuild();
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0002572E File Offset: 0x0002392E
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x00025738 File Offset: 0x00023938
		public Action<VisualElement, int> bindItem
		{
			get
			{
				return this.m_BindItem;
			}
			set
			{
				bool flag = value != this.m_BindItem;
				if (flag)
				{
					this.m_BindItem = value;
					base.RefreshItems();
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00025766 File Offset: 0x00023966
		public Action<VisualElement, int> unbindItem { get; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0002576E File Offset: 0x0002396E
		public Action<VisualElement> destroyItem { get; }

		// Token: 0x06000813 RID: 2067 RVA: 0x00025778 File Offset: 0x00023978
		internal override bool HasValidDataAndBindings()
		{
			return base.HasValidDataAndBindings() && this.makeItem != null == (this.bindItem != null);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000257A9 File Offset: 0x000239A9
		protected override CollectionViewController CreateViewController()
		{
			return new DefaultTreeViewController<object>();
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000257B0 File Offset: 0x000239B0
		public TreeView()
			: this(null, null)
		{
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x000257BC File Offset: 0x000239BC
		public TreeView(Func<VisualElement> makeItem, Action<VisualElement, int> bindItem)
			: base(-1)
		{
			this.makeItem = makeItem;
			this.bindItem = bindItem;
		}

		// Token: 0x04000493 RID: 1171
		private Func<VisualElement> m_MakeItem;

		// Token: 0x04000494 RID: 1172
		private Action<VisualElement, int> m_BindItem;

		// Token: 0x02000120 RID: 288
		public new class UxmlFactory : UxmlFactory<TreeView, TreeView.UxmlTraits>
		{
		}

		// Token: 0x02000121 RID: 289
		public new class UxmlTraits : BaseTreeView.UxmlTraits
		{
		}
	}
}
