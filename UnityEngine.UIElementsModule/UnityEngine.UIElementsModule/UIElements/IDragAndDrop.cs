using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000147 RID: 327
	internal interface IDragAndDrop
	{
		// Token: 0x0600091C RID: 2332
		void StartDrag(StartDragArgs args, Vector3 pointerPosition);

		// Token: 0x0600091D RID: 2333
		void UpdateDrag(Vector3 pointerPosition);

		// Token: 0x0600091E RID: 2334
		void AcceptDrag();

		// Token: 0x0600091F RID: 2335
		void DragCleanup();

		// Token: 0x06000920 RID: 2336
		void SetVisualMode(DragVisualMode visualMode);

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000921 RID: 2337
		DragAndDropData data { get; }
	}
}
