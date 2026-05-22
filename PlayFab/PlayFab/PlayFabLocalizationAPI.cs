using System;
using System.Collections.Generic;
using PlayFab.Internal;
using PlayFab.LocalizationModels;

namespace PlayFab
{
	// Token: 0x02000019 RID: 25
	public static class PlayFabLocalizationAPI
	{
		// Token: 0x0600027C RID: 636 RVA: 0x00002105 File Offset: 0x00000305
		public static bool IsEntityLoggedIn()
		{
			return PlayFabSettings.staticPlayer.IsEntityLoggedIn();
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00002111 File Offset: 0x00000311
		public static void ForgetAllCredentials()
		{
			PlayFabSettings.staticPlayer.ForgetAllCredentials();
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000EB80 File Offset: 0x0000CD80
		public static void GetLanguageList(GetLanguageListRequest request, Action<GetLanguageListResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
		{
			PlayFabAuthenticationContext playFabAuthenticationContext = ((request == null) ? null : request.AuthenticationContext) ?? PlayFabSettings.staticPlayer;
			PlayFabApiSettings staticSettings = PlayFabSettings.staticSettings;
			if (!playFabAuthenticationContext.IsEntityLoggedIn())
			{
				throw new PlayFabException(PlayFabExceptionCode.NotLoggedIn, "Must be logged in to call this method");
			}
			PlayFabHttp.MakeApiCall<GetLanguageListResponse>("/Locale/GetLanguageList", request, AuthType.EntityToken, resultCallback, errorCallback, customData, extraHeaders, playFabAuthenticationContext, staticSettings, null);
		}
	}
}
