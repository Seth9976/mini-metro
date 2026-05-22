using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x0200043F RID: 1087
	internal class MultiColumnHeaderColumnSortIndicator : VisualElement
	{
		// Token: 0x170006B1 RID: 1713
		// (set) Token: 0x06001D19 RID: 7449 RVA: 0x0008907B File Offset: 0x0008727B
		public string sortOrderLabel
		{
			set
			{
				this.m_IndexLabel.text = value;
			}
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x0008908C File Offset: 0x0008728C
		public MultiColumnHeaderColumnSortIndicator()
		{
			base.AddToClassList(MultiColumnHeaderColumnSortIndicator.ussClassName);
			base.pickingMode = PickingMode.Ignore;
			VisualElement visualElement = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			visualElement.AddToClassList(MultiColumnHeaderColumnSortIndicator.arrowUssClassName);
			base.Add(visualElement);
			this.m_IndexLabel = new Label
			{
				pickingMode = PickingMode.Ignore
			};
			this.m_IndexLabel.AddToClassList(MultiColumnHeaderColumnSortIndicator.indexLabelUssClassName);
			base.Add(this.m_IndexLabel);
		}

		// Token: 0x04001071 RID: 4209
		public static readonly string ussClassName = MultiColumnHeaderColumn.ussClassName + "__sort-indicator";

		// Token: 0x04001072 RID: 4210
		public static readonly string arrowUssClassName = MultiColumnHeaderColumnSortIndicator.ussClassName + "__arrow";

		// Token: 0x04001073 RID: 4211
		public static readonly string indexLabelUssClassName = MultiColumnHeaderColumnSortIndicator.ussClassName + "__index-label";

		// Token: 0x04001074 RID: 4212
		private Label m_IndexLabel;
	}
}
