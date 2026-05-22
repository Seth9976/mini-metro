using System;
using PlayFab.SharedModels;

namespace PlayFab.Internal
{
	// Token: 0x0200028C RID: 652
	public class ApiProcessingEventArgs
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x00016FD9 File Offset: 0x000151D9
		public TRequest GetRequest<TRequest>() where TRequest : PlayFabRequestCommon
		{
			return this.Request as TRequest;
		}

		// Token: 0x04000DCD RID: 3533
		public string ApiEndpoint;

		// Token: 0x04000DCE RID: 3534
		public ApiProcessingEventType EventType;

		// Token: 0x04000DCF RID: 3535
		public PlayFabRequestCommon Request;

		// Token: 0x04000DD0 RID: 3536
		public PlayFabResultCommon Result;
	}
}
