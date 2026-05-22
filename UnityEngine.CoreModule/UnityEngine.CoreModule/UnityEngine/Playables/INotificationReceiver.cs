using System;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x0200027F RID: 639
	[RequiredByNativeCode]
	public interface INotificationReceiver
	{
		// Token: 0x06000960 RID: 2400
		[RequiredByNativeCode]
		void OnNotify(Playable origin, INotification notification, object context);
	}
}
