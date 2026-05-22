using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200019D RID: 413
	internal interface IEventDispatchingStrategy
	{
		// Token: 0x06000ABA RID: 2746
		bool CanDispatchEvent(EventBase evt);

		// Token: 0x06000ABB RID: 2747
		void DispatchEvent(EventBase evt, IPanel panel);
	}
}
