using System;
using System.Collections.Generic;
using PlayFab.Internal;
using PlayFab.LocalizationModels;
using PlayFab.SharedModels;

namespace PlayFab
{
	// Token: 0x0200001A RID: 26
	public class PlayFabLocalizationInstanceAPI : IPlayFabInstanceApi
	{
		// Token: 0x0600027F RID: 639 RVA: 0x0000EBD1 File Offset: 0x0000CDD1
		public PlayFabLocalizationInstanceAPI(PlayFabAuthenticationContext context)
		{
			if (context == null)
			{
				throw new PlayFabException(PlayFabExceptionCode.AuthContextRequired, "Context cannot be null, create a PlayFabAuthenticationContext for each player in advance, or call <PlayFabClientInstanceAPI>.GetAuthenticationContext()");
			}
			this.authenticationContext = context;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000EBEF File Offset: 0x0000CDEF
		public PlayFabLocalizationInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context)
		{
			if (context == null)
			{
				throw new PlayFabException(PlayFabExceptionCode.AuthContextRequired, "Context cannot be null, create a PlayFabAuthenticationContext for each player in advance, or call <PlayFabClientInstanceAPI>.GetAuthenticationContext()");
			}
			this.apiSettings = settings;
			this.authenticationContext = context;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000EC14 File Offset: 0x0000CE14
		public bool IsEntityLoggedIn()
		{
			return this.authenticationContext != null && this.authenticationContext.IsEntityLoggedIn();
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000EC2B File Offset: 0x0000CE2B
		public void ForgetAllCredentials()
		{
			if (this.authenticationContext != null)
			{
				this.authenticationContext.ForgetAllCredentials();
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000EC40 File Offset: 0x0000CE40
		public void GetLanguageList(GetLanguageListRequest request, Action<GetLanguageListResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
		{
			PlayFabAuthenticationContext playFabAuthenticationContext = ((request == null) ? null : request.AuthenticationContext) ?? this.authenticationContext;
			PlayFabApiSettings playFabApiSettings = this.apiSettings ?? PlayFabSettings.staticSettings;
			if (!playFabAuthenticationContext.IsEntityLoggedIn())
			{
				throw new PlayFabException(PlayFabExceptionCode.NotLoggedIn, "Must be logged in to call this method");
			}
			PlayFabHttp.MakeApiCall<GetLanguageListResponse>("/Locale/GetLanguageList", request, AuthType.EntityToken, resultCallback, errorCallback, customData, extraHeaders, playFabAuthenticationContext, playFabApiSettings, this);
		}

		// Token: 0x04000027 RID: 39
		public readonly PlayFabApiSettings apiSettings;

		// Token: 0x04000028 RID: 40
		public readonly PlayFabAuthenticationContext authenticationContext;
	}
}
