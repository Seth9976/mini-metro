using System;
using System.Collections.Generic;
using System.Net;
using PlayFab.SharedModels;

namespace PlayFab.Internal
{
	// Token: 0x02000285 RID: 645
	public class CallRequestContainer
	{
		// Token: 0x04000DA9 RID: 3497
		public HttpRequestState HttpState = HttpRequestState.Idle;

		// Token: 0x04000DAA RID: 3498
		public HttpWebRequest HttpRequest;

		// Token: 0x04000DAB RID: 3499
		public string ApiEndpoint;

		// Token: 0x04000DAC RID: 3500
		public string FullUrl;

		// Token: 0x04000DAD RID: 3501
		public byte[] Payload;

		// Token: 0x04000DAE RID: 3502
		public string JsonResponse;

		// Token: 0x04000DAF RID: 3503
		public PlayFabRequestCommon ApiRequest;

		// Token: 0x04000DB0 RID: 3504
		public Dictionary<string, string> RequestHeaders;

		// Token: 0x04000DB1 RID: 3505
		public PlayFabResultCommon ApiResult;

		// Token: 0x04000DB2 RID: 3506
		public PlayFabError Error;

		// Token: 0x04000DB3 RID: 3507
		public Action DeserializeResultJson;

		// Token: 0x04000DB4 RID: 3508
		public Action InvokeSuccessCallback;

		// Token: 0x04000DB5 RID: 3509
		public Action<PlayFabError> ErrorCallback;

		// Token: 0x04000DB6 RID: 3510
		public object CustomData;

		// Token: 0x04000DB7 RID: 3511
		public PlayFabApiSettings settings;

		// Token: 0x04000DB8 RID: 3512
		public PlayFabAuthenticationContext context;

		// Token: 0x04000DB9 RID: 3513
		public IPlayFabInstanceApi instanceApi;
	}
}
