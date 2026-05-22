using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000149 RID: 329
	internal interface IListDragAndDropArgs
	{
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000925 RID: 2341
		int insertAtIndex { get; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000926 RID: 2342
		int parentId { get; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000927 RID: 2343
		int childIndex { get; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000928 RID: 2344
		DragAndDropData dragAndDropData { get; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000929 RID: 2345
		DragAndDropPosition dragAndDropPosition { get; }
	}
}
