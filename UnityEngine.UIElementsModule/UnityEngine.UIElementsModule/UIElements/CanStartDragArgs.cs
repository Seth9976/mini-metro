using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200014E RID: 334
	internal readonly struct CanStartDragArgs
	{
		// Token: 0x0600093C RID: 2364 RVA: 0x00029F4C File Offset: 0x0002814C
		internal CanStartDragArgs(VisualElement draggedElement, int id, IEnumerable<int> selectedIds)
		{
			this.draggedElement = draggedElement;
			this.id = id;
			this.selectedIds = selectedIds;
		}

		// Token: 0x0400051E RID: 1310
		public readonly VisualElement draggedElement;

		// Token: 0x0400051F RID: 1311
		public readonly int id;

		// Token: 0x04000520 RID: 1312
		public readonly IEnumerable<int> selectedIds;
	}
}
