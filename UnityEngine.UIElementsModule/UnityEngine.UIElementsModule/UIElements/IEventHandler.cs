using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000191 RID: 401
	public interface IEventHandler
	{
		// Token: 0x06000A7F RID: 2687
		void SendEvent(EventBase e);

		// Token: 0x06000A80 RID: 2688
		void HandleEvent(EventBase evt);
	}
}
