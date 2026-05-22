using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A7 RID: 423
	internal static class KeyboardEventExtensions
	{
		// Token: 0x06000AEB RID: 2795 RVA: 0x000303B0 File Offset: 0x0002E5B0
		internal static bool ShouldSendNavigationMoveEvent(this KeyDownEvent e)
		{
			return e.keyCode == KeyCode.Tab && !e.ctrlKey && !e.altKey && !e.commandKey && !e.functionKey;
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x000303F0 File Offset: 0x0002E5F0
		internal static bool ShouldSendNavigationMoveEventRuntime(this Event e)
		{
			return e.type == EventType.KeyDown && e.keyCode == KeyCode.Tab;
		}
	}
}
