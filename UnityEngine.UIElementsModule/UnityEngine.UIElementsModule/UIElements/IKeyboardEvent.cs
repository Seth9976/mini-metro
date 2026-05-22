using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A3 RID: 419
	public interface IKeyboardEvent
	{
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000AD0 RID: 2768
		EventModifiers modifiers { get; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000AD1 RID: 2769
		char character { get; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000AD2 RID: 2770
		KeyCode keyCode { get; }
	}
}
