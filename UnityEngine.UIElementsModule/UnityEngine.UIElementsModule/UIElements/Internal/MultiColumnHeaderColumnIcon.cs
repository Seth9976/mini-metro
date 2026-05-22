using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000440 RID: 1088
	internal class MultiColumnHeaderColumnIcon : Image
	{
		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x00089146 File Offset: 0x00087346
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x0008914E File Offset: 0x0008734E
		public bool isImageInline { get; set; }

		// Token: 0x06001D1E RID: 7454 RVA: 0x00089157 File Offset: 0x00087357
		public MultiColumnHeaderColumnIcon()
		{
			base.AddToClassList(MultiColumnHeaderColumnIcon.ussClassName);
			base.RegisterCallback<CustomStyleResolvedEvent>(delegate(CustomStyleResolvedEvent evt)
			{
				this.UpdateClassList();
			}, TrickleDown.NoTrickleDown);
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x00089184 File Offset: 0x00087384
		public void UpdateClassList()
		{
			base.parent.RemoveFromClassList(MultiColumnHeaderColumn.hasIconUssClassName);
			bool flag = base.image != null || base.sprite != null || base.vectorImage != null;
			if (flag)
			{
				base.parent.AddToClassList(MultiColumnHeaderColumn.hasIconUssClassName);
			}
		}

		// Token: 0x04001075 RID: 4213
		public new static readonly string ussClassName = MultiColumnHeaderColumn.ussClassName + "__icon";
	}
}
