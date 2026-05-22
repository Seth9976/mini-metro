using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using PlayFab.AuthenticationModels;
using PlayFab.ClientModels;
using PlayFab.Public;
using PlayFab.SharedModels;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x02000286 RID: 646
	public class PlayFabHttp : SingletonMonoBehaviour<PlayFabHttp>
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600068A RID: 1674 RVA: 0x00016564 File Offset: 0x00014764
		// (remove) Token: 0x0600068B RID: 1675 RVA: 0x00016598 File Offset: 0x00014798
		public static event PlayFabHttp.ApiProcessingEvent<ApiProcessingEventArgs> ApiProcessingEventHandler;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600068C RID: 1676 RVA: 0x000165CC File Offset: 0x000147CC
		// (remove) Token: 0x0600068D RID: 1677 RVA: 0x00016600 File Offset: 0x00014800
		public static event PlayFabHttp.ApiProcessErrorEvent ApiProcessingErrorEventHandler;

		// Token: 0x0600068E RID: 1678 RVA: 0x00016634 File Offset: 0x00014834
		public static int GetPendingMessages()
		{
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (!plugin.IsInitialized)
			{
				return 0;
			}
			return plugin.GetPendingMessages();
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00016660 File Offset: 0x00014860
		public static void InitializeHttp()
		{
			if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
			{
				throw new PlayFabException(PlayFabExceptionCode.TitleNotSet, "You must set PlayFabSettings.TitleId before making API Calls.");
			}
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (plugin.IsInitialized)
			{
				return;
			}
			plugin.Initialize();
			SingletonMonoBehaviour<PlayFabHttp>.CreateInstance();
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x000166A5 File Offset: 0x000148A5
		public static void InitializeLogger(IPlayFabLogger setLogger = null)
		{
			if (PlayFabHttp._logger != null)
			{
				throw new InvalidOperationException("Once initialized, the logger cannot be reset.");
			}
			if (setLogger == null)
			{
				setLogger = new PlayFabLogger();
			}
			PlayFabHttp._logger = setLogger;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000166C9 File Offset: 0x000148C9
		public static void InitializeScreenTimeTracker(string entityId, string entityType, string playFabUserId)
		{
			PlayFabHttp.screenTimeTracker.ClientSessionStart(entityId, entityType, playFabUserId);
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(PlayFabHttp.SendScreenTimeEvents(5f));
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000166ED File Offset: 0x000148ED
		private static IEnumerator SendScreenTimeEvents(float secondsBetweenBatches)
		{
			WaitForSeconds delay = new WaitForSeconds(secondsBetweenBatches);
			while (!PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.Send();
				yield return delay;
			}
			yield break;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000166FC File Offset: 0x000148FC
		public static void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			PlayFabHttp.InitializeHttp();
			PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "").SimpleGetCall(fullUrl, successCallback, errorCallback);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00016716 File Offset: 0x00014916
		public static void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			PlayFabHttp.InitializeHttp();
			PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "").SimplePutCall(fullUrl, payload, successCallback, errorCallback);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00016731 File Offset: 0x00014931
		public static void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			PlayFabHttp.InitializeHttp();
			PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "").SimplePostCall(fullUrl, payload, successCallback, errorCallback);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001674C File Offset: 0x0001494C
		protected internal static void MakeApiCall<TResult>(string apiEndpoint, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) where TResult : PlayFabResultCommon
		{
			apiSettings = apiSettings ?? PlayFabSettings.staticSettings;
			string fullUrl = apiSettings.GetFullUrl(apiEndpoint, apiSettings.RequestGetParams);
			PlayFabHttp._MakeApiCall<TResult>(apiEndpoint, fullUrl, request, authType, resultCallback, errorCallback, customData, extraHeaders, false, authenticationContext, apiSettings, instanceApi);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00016790 File Offset: 0x00014990
		protected internal static void MakeApiCallWithFullUri<TResult>(string fullUri, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) where TResult : PlayFabResultCommon
		{
			apiSettings = apiSettings ?? PlayFabSettings.staticSettings;
			PlayFabHttp._MakeApiCall<TResult>(null, fullUri, request, authType, resultCallback, errorCallback, customData, extraHeaders, false, authenticationContext, apiSettings, instanceApi);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000167C4 File Offset: 0x000149C4
		private static void _MakeApiCall<TResult>(string apiEndpoint, string fullUrl, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData, Dictionary<string, string> extraHeaders, bool allowQueueing, PlayFabAuthenticationContext authenticationContext, PlayFabApiSettings apiSettings, IPlayFabInstanceApi instanceApi) where TResult : PlayFabResultCommon
		{
			PlayFabHttp.InitializeHttp();
			PlayFabHttp.SendEvent(apiEndpoint, request, null, ApiProcessingEventType.Pre);
			ISerializerPlugin serializer = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
			CallRequestContainer reqContainer = new CallRequestContainer
			{
				ApiEndpoint = apiEndpoint,
				FullUrl = fullUrl,
				settings = apiSettings,
				context = authenticationContext,
				CustomData = customData,
				Payload = Encoding.UTF8.GetBytes(serializer.SerializeObject(request)),
				ApiRequest = request,
				ErrorCallback = errorCallback,
				RequestHeaders = (extraHeaders ?? new Dictionary<string, string>()),
				instanceApi = instanceApi
			};
			foreach (KeyValuePair<string, string> keyValuePair in PlayFabHttp.GlobalHeaderInjection)
			{
				if (!reqContainer.RequestHeaders.ContainsKey(keyValuePair.Key))
				{
					reqContainer.RequestHeaders[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			reqContainer.RequestHeaders["X-ReportErrorAsSuccess"] = "true";
			reqContainer.RequestHeaders["X-PlayFabSDK"] = "UnitySDK-2.154.221107";
			if (authType != AuthType.LoginSession)
			{
				if (authType == AuthType.EntityToken)
				{
					if (authenticationContext != null)
					{
						reqContainer.RequestHeaders["X-EntityToken"] = authenticationContext.EntityToken;
					}
				}
			}
			else if (authenticationContext != null)
			{
				reqContainer.RequestHeaders["X-Authorization"] = authenticationContext.ClientSessionTicket;
			}
			reqContainer.DeserializeResultJson = delegate
			{
				reqContainer.ApiResult = serializer.DeserializeObject<TResult>(reqContainer.JsonResponse);
			};
			reqContainer.InvokeSuccessCallback = delegate
			{
				if (resultCallback != null)
				{
					resultCallback((TResult)((object)reqContainer.ApiResult));
				}
			};
			if (allowQueueing && PlayFabHttp._apiCallQueue != null)
			{
				for (int i = PlayFabHttp._apiCallQueue.Count - 1; i >= 0; i--)
				{
					if (PlayFabHttp._apiCallQueue[i].ApiEndpoint == apiEndpoint)
					{
						PlayFabHttp._apiCallQueue.RemoveAt(i);
					}
				}
				PlayFabHttp._apiCallQueue.Add(reqContainer);
				return;
			}
			plugin.MakeApiCall(reqContainer);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00016A0C File Offset: 0x00014C0C
		internal void OnPlayFabApiResult(CallRequestContainer reqContainer)
		{
			PlayFabResultCommon apiResult = reqContainer.ApiResult;
			GetEntityTokenResponse getEntityTokenResponse = apiResult as GetEntityTokenResponse;
			if (getEntityTokenResponse != null)
			{
				PlayFabSettings.staticPlayer.EntityToken = getEntityTokenResponse.EntityToken;
			}
			LoginResult loginResult = apiResult as LoginResult;
			RegisterPlayFabUserResult registerPlayFabUserResult = apiResult as RegisterPlayFabUserResult;
			if (loginResult != null)
			{
				loginResult.AuthenticationContext = new PlayFabAuthenticationContext(loginResult.SessionTicket, loginResult.EntityToken.EntityToken, loginResult.PlayFabId, loginResult.EntityToken.Entity.Id, loginResult.EntityToken.Entity.Type);
				if (reqContainer.context != null)
				{
					reqContainer.context.CopyFrom(loginResult.AuthenticationContext);
					return;
				}
			}
			else if (registerPlayFabUserResult != null)
			{
				registerPlayFabUserResult.AuthenticationContext = new PlayFabAuthenticationContext(registerPlayFabUserResult.SessionTicket, registerPlayFabUserResult.EntityToken.EntityToken, registerPlayFabUserResult.PlayFabId, registerPlayFabUserResult.EntityToken.Entity.Id, registerPlayFabUserResult.EntityToken.Entity.Type);
				if (reqContainer.context != null)
				{
					reqContainer.context.CopyFrom(registerPlayFabUserResult.AuthenticationContext);
				}
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00016B03 File Offset: 0x00014D03
		private void OnEnable()
		{
			if (PlayFabHttp._logger != null)
			{
				PlayFabHttp._logger.OnEnable();
			}
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnEnable();
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00016B2E File Offset: 0x00014D2E
		private void OnDisable()
		{
			if (PlayFabHttp._logger != null)
			{
				PlayFabHttp._logger.OnDisable();
			}
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnDisable();
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00016B5C File Offset: 0x00014D5C
		private void OnDestroy()
		{
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (plugin.IsInitialized)
			{
				plugin.OnDestroy();
			}
			if (PlayFabHttp._logger != null)
			{
				PlayFabHttp._logger.OnDestroy();
			}
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnDestroy();
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00016BAC File Offset: 0x00014DAC
		public void OnApplicationFocus(bool isFocused)
		{
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnApplicationFocus(isFocused);
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00016BC7 File Offset: 0x00014DC7
		public void OnApplicationQuit()
		{
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnApplicationQuit();
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00016BE4 File Offset: 0x00014DE4
		private void Update()
		{
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (plugin.IsInitialized)
			{
				if (PlayFabHttp._apiCallQueue != null)
				{
					foreach (CallRequestContainer callRequestContainer in PlayFabHttp._apiCallQueue)
					{
						plugin.MakeApiCall(callRequestContainer);
					}
					PlayFabHttp._apiCallQueue = null;
				}
				plugin.Update();
			}
			while (this._injectedCoroutines.Count > 0)
			{
				base.StartCoroutine(this._injectedCoroutines.Dequeue());
			}
			while (this._injectedAction.Count > 0)
			{
				Action action = this._injectedAction.Dequeue();
				if (action != null)
				{
					action();
				}
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00016CA4 File Offset: 0x00014EA4
		protected internal static PlayFabError GeneratePlayFabError(string apiEndpoint, string json, object customData)
		{
			Dictionary<string, object> dictionary = null;
			Dictionary<string, List<string>> dictionary2 = null;
			ISerializerPlugin plugin = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
			try
			{
				dictionary = plugin.DeserializeObject<Dictionary<string, object>>(json);
			}
			catch (Exception)
			{
			}
			try
			{
				object obj;
				if (dictionary != null && dictionary.TryGetValue("errorDetails", out obj))
				{
					dictionary2 = plugin.DeserializeObject<Dictionary<string, List<string>>>(obj.ToString());
				}
			}
			catch (Exception)
			{
			}
			return new PlayFabError
			{
				ApiEndpoint = apiEndpoint,
				HttpCode = ((dictionary != null && dictionary.ContainsKey("code")) ? Convert.ToInt32(dictionary["code"]) : 400),
				HttpStatus = ((dictionary != null && dictionary.ContainsKey("status")) ? ((string)dictionary["status"]) : "BadRequest"),
				Error = (PlayFabErrorCode)((dictionary != null && dictionary.ContainsKey("errorCode")) ? Convert.ToInt32(dictionary["errorCode"]) : 1123),
				ErrorMessage = ((dictionary != null && dictionary.ContainsKey("errorMessage")) ? ((string)dictionary["errorMessage"]) : json),
				ErrorDetails = dictionary2,
				CustomData = customData,
				RetryAfterSeconds = ((dictionary != null && dictionary.ContainsKey("retryAfterSeconds")) ? new uint?(Convert.ToUInt32(dictionary["retryAfterSeconds"])) : null)
			};
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00016E10 File Offset: 0x00015010
		protected internal static void SendErrorEvent(PlayFabRequestCommon request, PlayFabError error)
		{
			if (PlayFabHttp.ApiProcessingErrorEventHandler == null)
			{
				return;
			}
			try
			{
				PlayFabHttp.ApiProcessingErrorEventHandler(request, error);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00016E4C File Offset: 0x0001504C
		protected internal static void SendEvent(string apiEndpoint, PlayFabRequestCommon request, PlayFabResultCommon result, ApiProcessingEventType eventType)
		{
			if (PlayFabHttp.ApiProcessingEventHandler == null)
			{
				return;
			}
			try
			{
				PlayFabHttp.ApiProcessingEventHandler(new ApiProcessingEventArgs
				{
					ApiEndpoint = apiEndpoint,
					EventType = eventType,
					Request = request,
					Result = result
				});
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00016EA8 File Offset: 0x000150A8
		public static void ClearAllEvents()
		{
			PlayFabHttp.ApiProcessingEventHandler = null;
			PlayFabHttp.ApiProcessingErrorEventHandler = null;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00016EB6 File Offset: 0x000150B6
		public void InjectInUnityThread(IEnumerator x)
		{
			this._injectedCoroutines.Enqueue(x);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00016EC4 File Offset: 0x000150C4
		public void InjectInUnityThread(Action action)
		{
			this._injectedAction.Enqueue(action);
		}

		// Token: 0x04000DBA RID: 3514
		private static List<CallRequestContainer> _apiCallQueue = new List<CallRequestContainer>();

		// Token: 0x04000DBD RID: 3517
		public static readonly Dictionary<string, string> GlobalHeaderInjection = new Dictionary<string, string>();

		// Token: 0x04000DBE RID: 3518
		private static IPlayFabLogger _logger;

		// Token: 0x04000DBF RID: 3519
		private static IScreenTimeTracker screenTimeTracker = new ScreenTimeTracker();

		// Token: 0x04000DC0 RID: 3520
		private const float delayBetweenBatches = 5f;

		// Token: 0x04000DC1 RID: 3521
		private readonly Queue<IEnumerator> _injectedCoroutines = new Queue<IEnumerator>();

		// Token: 0x04000DC2 RID: 3522
		private readonly Queue<Action> _injectedAction = new Queue<Action>();

		// Token: 0x02000287 RID: 647
		// (Invoke) Token: 0x060006A9 RID: 1705
		public delegate void ApiProcessingEvent<in TEventArgs>(TEventArgs e);

		// Token: 0x02000288 RID: 648
		// (Invoke) Token: 0x060006AD RID: 1709
		public delegate void ApiProcessErrorEvent(PlayFabRequestCommon request, PlayFabError error);
	}
}
