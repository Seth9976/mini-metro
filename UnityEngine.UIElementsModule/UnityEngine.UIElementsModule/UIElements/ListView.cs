using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000CB RID: 203
	public class ListView : BaseListView
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001A999 File Offset: 0x00018B99
		public Func<VisualElement> makeItem
		{
			get
			{
				return this.m_MakeItem;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0001A9A1 File Offset: 0x00018BA1
		public Action<VisualElement, int> bindItem
		{
			get
			{
				return this.m_BindItem;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001A9A9 File Offset: 0x00018BA9
		public Action<VisualElement, int> unbindItem { get; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0001A9B1 File Offset: 0x00018BB1
		public Action<VisualElement> destroyItem { get; }

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001A9BC File Offset: 0x00018BBC
		internal override bool HasValidDataAndBindings()
		{
			return base.HasValidDataAndBindings() && this.makeItem != null == (this.bindItem != null);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001A9ED File Offset: 0x00018BED
		protected override CollectionViewController CreateViewController()
		{
			return new ListViewController();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001A9F4 File Offset: 0x00018BF4
		public ListView()
		{
			base.AddToClassList(BaseListView.ussClassName);
		}

		// Token: 0x0400031B RID: 795
		private Func<VisualElement> m_MakeItem;

		// Token: 0x0400031C RID: 796
		private Action<VisualElement, int> m_BindItem;

		// Token: 0x020000CC RID: 204
		public new class UxmlFactory : UxmlFactory<ListView, ListView.UxmlTraits>
		{
		}

		// Token: 0x020000CD RID: 205
		public new class UxmlTraits : BaseListView.UxmlTraits
		{
		}
	}
}
