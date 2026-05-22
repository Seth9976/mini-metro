using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A8 RID: 424
	public class KeyUpEvent : KeyboardEventBase<KeyUpEvent>
	{
		// Token: 0x06000AED RID: 2797 RVA: 0x00030418 File Offset: 0x0002E618
		static KeyUpEvent()
		{
			EventBase<KeyUpEvent>.SetCreateFunction(() => new KeyUpEvent());
		}
	}
}
