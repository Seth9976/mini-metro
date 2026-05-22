using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x0200014C RID: 332
	internal interface IDragAndDropController<in TArgs>
	{
		// Token: 0x06000935 RID: 2357
		bool CanStartDrag(IEnumerable<int> itemIds);

		// Token: 0x06000936 RID: 2358
		StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIds, bool skipText = false);

		// Token: 0x06000937 RID: 2359
		DragVisualMode HandleDragAndDrop(TArgs args);

		// Token: 0x06000938 RID: 2360
		void OnDrop(TArgs args);

		// Token: 0x06000939 RID: 2361 RVA: 0x00002F4A File Offset: 0x0000114A
		void DragCleanup()
		{
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00002F4A File Offset: 0x0000114A
		void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition)
		{
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00029F45 File Offset: 0x00028145
		IEnumerable<int> GetSortedSelectedIds()
		{
			return Enumerable.Empty<int>();
		}
	}
}
