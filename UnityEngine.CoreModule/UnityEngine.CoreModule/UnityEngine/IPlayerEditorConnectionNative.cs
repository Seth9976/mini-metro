using System;

namespace UnityEngine
{
	// Token: 0x020000E7 RID: 231
	internal interface IPlayerEditorConnectionNative
	{
		// Token: 0x06000550 RID: 1360
		void Initialize();

		// Token: 0x06000551 RID: 1361
		void DisconnectAll();

		// Token: 0x06000552 RID: 1362
		void SendMessage(Guid messageId, byte[] data, int playerId);

		// Token: 0x06000553 RID: 1363
		bool TrySendMessage(Guid messageId, byte[] data, int playerId);

		// Token: 0x06000554 RID: 1364
		void Poll();

		// Token: 0x06000555 RID: 1365
		void RegisterInternal(Guid messageId);

		// Token: 0x06000556 RID: 1366
		void UnregisterInternal(Guid messageId);

		// Token: 0x06000557 RID: 1367
		bool IsConnected();
	}
}
