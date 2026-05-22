using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000B6 RID: 182
	internal interface IEditableElement
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600052A RID: 1322
		Action editingStarted { get; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600052B RID: 1323
		Action editingEnded { get; }
	}
}
