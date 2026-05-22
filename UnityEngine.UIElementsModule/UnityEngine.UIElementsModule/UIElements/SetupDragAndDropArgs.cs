using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200014F RID: 335
	internal readonly struct SetupDragAndDropArgs
	{
		// Token: 0x0600093D RID: 2365 RVA: 0x00029F64 File Offset: 0x00028164
		internal SetupDragAndDropArgs(VisualElement draggedElement, IEnumerable<int> selectedIds, StartDragArgs startDragArgs)
		{
			this.draggedElement = draggedElement;
			this.selectedIds = selectedIds;
			this.startDragArgs = startDragArgs;
		}

		// Token: 0x04000521 RID: 1313
		public readonly VisualElement draggedElement;

		// Token: 0x04000522 RID: 1314
		public readonly IEnumerable<int> selectedIds;

		// Token: 0x04000523 RID: 1315
		public readonly StartDragArgs startDragArgs;
	}
}
