using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000150 RID: 336
	internal readonly struct HandleDragAndDropArgs
	{
		// Token: 0x0600093E RID: 2366 RVA: 0x00029F7C File Offset: 0x0002817C
		internal HandleDragAndDropArgs(Vector2 position, DragAndDropArgs dragAndDropArgs)
		{
			this.<position>k__BackingField = position;
			this.m_DragAndDropArgs = dragAndDropArgs;
		}

		// Token: 0x04000524 RID: 1316
		private readonly DragAndDropArgs m_DragAndDropArgs;
	}
}
