using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000433 RID: 1075
	internal class MultiColumnHeaderColumnMovePreview : VisualElement
	{
		// Token: 0x06001CA5 RID: 7333 RVA: 0x000864A4 File Offset: 0x000846A4
		public MultiColumnHeaderColumnMovePreview()
		{
			base.AddToClassList(MultiColumnHeaderColumnMovePreview.ussClassName);
			base.pickingMode = PickingMode.Ignore;
		}

		// Token: 0x04001030 RID: 4144
		public static readonly string ussClassName = MultiColumnHeaderColumn.ussClassName + "__move-preview";
	}
}
