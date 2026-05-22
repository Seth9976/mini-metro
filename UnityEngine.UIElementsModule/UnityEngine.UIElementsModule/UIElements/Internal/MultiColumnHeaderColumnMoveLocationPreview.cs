using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000434 RID: 1076
	internal class MultiColumnHeaderColumnMoveLocationPreview : VisualElement
	{
		// Token: 0x06001CA7 RID: 7335 RVA: 0x000864D8 File Offset: 0x000846D8
		public MultiColumnHeaderColumnMoveLocationPreview()
		{
			base.AddToClassList(MultiColumnHeaderColumnMoveLocationPreview.ussClassName);
			base.pickingMode = PickingMode.Ignore;
			VisualElement visualElement = new VisualElement();
			visualElement.AddToClassList(MultiColumnHeaderColumnMoveLocationPreview.visualUssClassName);
			visualElement.pickingMode = PickingMode.Ignore;
			base.Add(visualElement);
		}

		// Token: 0x04001031 RID: 4145
		public static readonly string ussClassName = MultiColumnHeaderColumn.ussClassName + "__move-location-preview";

		// Token: 0x04001032 RID: 4146
		public static readonly string visualUssClassName = MultiColumnHeaderColumnMoveLocationPreview.ussClassName + "__visual";
	}
}
