using System;
using System.Collections;
using PlayFab.SharedModels;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayFab.Internal
{
	// Token: 0x0200028D RID: 653
	public class PlayFabUnityHttp : ITransportPlugin, IPlayFabPlugin
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00016FEB File Offset: 0x000151EB
		public bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00016FF3 File Offset: 0x000151F3
		public void Initialize()
		{
			this._isInitialized = true;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00002103 File Offset: 0x00000303
		public void Update()
		{
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00002103 File Offset: 0x00000303
		public void OnDestroy()
		{
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00016FFC File Offset: 0x000151FC
		public void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(PlayFabUnityHttp.SimpleCallCoroutine("get", fullUrl, null, successCallback, errorCallback));
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00017017 File Offset: 0x00015217
		public void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(PlayFabUnityHttp.SimpleCallCoroutine("put", fullUrl, payload, successCallback, errorCallback));
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00017033 File Offset: 0x00015233
		public void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(PlayFabUnityHttp.SimpleCallCoroutine("post", fullUrl, payload, successCallback, errorCallback));
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001704F File Offset: 0x0001524F
		private static IEnumerator SimpleCallCoroutine(string method, string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			if (payload == null)
			{
				using (UnityWebRequest www = UnityWebRequest.Get(fullUrl))
				{
					yield return www.SendWebRequest();
					if (!string.IsNullOrEmpty(www.error))
					{
						errorCallback(www.error);
					}
					else
					{
						successCallback(www.downloadHandler.data);
					}
				}
				UnityWebRequest www = null;
			}
			else
			{
				UnityWebRequest www;
				if (method == "put")
				{
					www = UnityWebRequest.Put(fullUrl, payload);
				}
				else
				{
					www = new UnityWebRequest(fullUrl, "POST");
					www.uploadHandler = new UploadHandlerRaw(payload);
					www.downloadHandler = new DownloadHandlerBuffer();
					www.SetRequestHeader("Content-Type", "application/json");
				}
				yield return www.SendWebRequest();
				if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
				{
					errorCallback(www.error);
				}
				else
				{
					successCallback(www.downloadHandler.data);
				}
				www.Dispose();
				www = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0001707C File Offset: 0x0001527C
		public void MakeApiCall(object reqContainerObj)
		{
			CallRequestContainer callRequestContainer = (CallRequestContainer)reqContainerObj;
			callRequestContainer.RequestHeaders["Content-Type"] = "application/json";
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(this.Post(callRequestContainer));
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000170B7 File Offset: 0x000152B7
		private IEnumerator Post(CallRequestContainer reqContainer)
		{
			PlayFabUnityHttp.<Post>d__12 <Post>d__ = new PlayFabUnityHttp.<Post>d__12(0);
			<Post>d__.<>4__this = this;
			<Post>d__.reqContainer = reqContainer;
			return <Post>d__;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x000170CD File Offset: 0x000152CD
		public int GetPendingMessages()
		{
			return this._pendingWwwMessages;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x000170D8 File Offset: 0x000152D8
		public void OnResponse(string response, CallRequestContainer reqContainer)
		{
			try
			{
				ISerializerPlugin plugin = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
				HttpResponseObject httpResponseObject = plugin.DeserializeObject<HttpResponseObject>(response);
				if (httpResponseObject.code == 200)
				{
					reqContainer.JsonResponse = plugin.SerializeObject(httpResponseObject.data);
					reqContainer.DeserializeResultJson();
					reqContainer.ApiResult.Request = reqContainer.ApiRequest;
					reqContainer.ApiResult.CustomData = reqContainer.CustomData;
					SingletonMonoBehaviour<PlayFabHttp>.instance.OnPlayFabApiResult(reqContainer);
					PlayFabDeviceUtil.OnPlayFabLogin(reqContainer.ApiResult, reqContainer.settings, reqContainer.instanceApi);
					try
					{
						PlayFabHttp.SendEvent(reqContainer.ApiEndpoint, reqContainer.ApiRequest, reqContainer.ApiResult, ApiProcessingEventType.Post);
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
					}
					try
					{
						reqContainer.InvokeSuccessCallback();
						goto IL_00FD;
					}
					catch (Exception ex2)
					{
						Debug.LogException(ex2);
						goto IL_00FD;
					}
				}
				if (reqContainer.ErrorCallback != null)
				{
					reqContainer.Error = PlayFabHttp.GeneratePlayFabError(reqContainer.ApiEndpoint, response, reqContainer.CustomData);
					PlayFabHttp.SendErrorEvent(reqContainer.ApiRequest, reqContainer.Error);
					reqContainer.ErrorCallback(reqContainer.Error);
				}
				IL_00FD:;
			}
			catch (Exception ex3)
			{
				Debug.LogException(ex3);
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00017214 File Offset: 0x00015414
		public void OnError(string error, CallRequestContainer reqContainer)
		{
			reqContainer.JsonResponse = error;
			if (reqContainer.ErrorCallback != null)
			{
				reqContainer.Error = PlayFabHttp.GeneratePlayFabError(reqContainer.ApiEndpoint, reqContainer.JsonResponse, reqContainer.CustomData);
				PlayFabHttp.SendErrorEvent(reqContainer.ApiRequest, reqContainer.Error);
				reqContainer.ErrorCallback(reqContainer.Error);
			}
		}

		// Token: 0x04000DD1 RID: 3537
		private bool _isInitialized;

		// Token: 0x04000DD2 RID: 3538
		private readonly int _pendingWwwMessages;
	}
}
