using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200021D RID: 541
	internal static class RuntimeEventDispatcher
	{
		// Token: 0x06000D97 RID: 3479 RVA: 0x00036CB8 File Offset: 0x00034EB8
		public static EventDispatcher Create()
		{
			return EventDispatcher.CreateForRuntime(new List<IEventDispatchingStrategy>
			{
				new PointerCaptureDispatchingStrategy(),
				new MouseCaptureDispatchingStrategy(),
				new KeyboardEventDispatchingStrategy(),
				new PointerEventDispatchingStrategy(),
				new MouseEventDispatchingStrategy(),
				new NavigationEventDispatchingStrategy(),
				new DefaultDispatchingStrategy()
			});
		}
	}
}
