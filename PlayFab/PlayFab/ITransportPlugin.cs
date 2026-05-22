using System;

namespace PlayFab
{
	// Token: 0x02000026 RID: 38
	public interface ITransportPlugin : IPlayFabPlugin
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600034D RID: 845
		bool IsInitialized { get; }

		// Token: 0x0600034E RID: 846
		void Initialize();

		// Token: 0x0600034F RID: 847
		void Update();

		// Token: 0x06000350 RID: 848
		void OnDestroy();

		// Token: 0x06000351 RID: 849
		void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback);

		// Token: 0x06000352 RID: 850
		void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback);

		// Token: 0x06000353 RID: 851
		void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback);

		// Token: 0x06000354 RID: 852
		void MakeApiCall(object reqContainer);

		// Token: 0x06000355 RID: 853
		int GetPendingMessages();
	}
}
