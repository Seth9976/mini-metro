using System;

namespace PlayFab.Public
{
	// Token: 0x020001AB RID: 427
	public interface IScreenTimeTracker
	{
		// Token: 0x06000589 RID: 1417
		void OnEnable();

		// Token: 0x0600058A RID: 1418
		void OnDisable();

		// Token: 0x0600058B RID: 1419
		void OnDestroy();

		// Token: 0x0600058C RID: 1420
		void OnApplicationQuit();

		// Token: 0x0600058D RID: 1421
		void OnApplicationFocus(bool isFocused);

		// Token: 0x0600058E RID: 1422
		void ClientSessionStart(string entityId, string entityType, string playFabUserId);

		// Token: 0x0600058F RID: 1423
		void Send();
	}
}
