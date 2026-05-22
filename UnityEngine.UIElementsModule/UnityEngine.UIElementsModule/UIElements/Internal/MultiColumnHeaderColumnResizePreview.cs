using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000436 RID: 1078
	internal class MultiColumnHeaderColumnResizePreview : VisualElement
	{
		// Token: 0x06001CCA RID: 7370 RVA: 0x000871B0 File Offset: 0x000853B0
		public MultiColumnHeaderColumnResizePreview()
		{
			base.AddToClassList(MultiColumnHeaderColumnResizePreview.ussClassName);
			base.pickingMode = PickingMode.Ignore;
			VisualElement visualElement = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			visualElement.AddToClassList(MultiColumnHeaderColumnResizePreview.visualUssClassName);
			base.Add(visualElement);
		}

		// Token: 0x04001043 RID: 4163
		public static readonly string ussClassName = MultiColumnHeaderColumn.ussClassName + "__resize-preview";

		// Token: 0x04001044 RID: 4164
		public static readonly string visualUssClassName = MultiColumnHeaderColumnResizePreview.ussClassName + "__visual";
	}
}
