using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using PlayFab.SharedModels;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x02000290 RID: 656
	public class PlayFabWebRequest : ITransportPlugin, IPlayFabPlugin
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x0001776C File Offset: 0x0001596C
		public static void SkipCertificateValidation()
		{
			ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(PlayFabWebRequest.AcceptAllCertifications);
			PlayFabWebRequest.certValidationSet = true;
		}

		// Token: 0x17000038 RID: 56
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00017785 File Offset: 0x00015985
		public static RemoteCertificateValidationCallback CustomCertValidationHook
		{
			set
			{
				ServicePointManager.ServerCertificateValidationCallback = value;
				PlayFabWebRequest.certValidationSet = true;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00017793 File Offset: 0x00015993
		public bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001779B File Offset: 0x0001599B
		public void Initialize()
		{
			this.SetupCertificates();
			PlayFabWebRequest._isApplicationPlaying = true;
			PlayFabWebRequest._unityVersion = Application.unityVersion;
			this._isInitialized = true;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x000177BC File Offset: 0x000159BC
		public void OnDestroy()
		{
			PlayFabWebRequest._isApplicationPlaying = false;
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				PlayFabWebRequest.ResultQueueTransferThread.Clear();
			}
			List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
			lock (activeRequests)
			{
				PlayFabWebRequest.ActiveRequests.Clear();
			}
			object threadLock = PlayFabWebRequest._ThreadLock;
			lock (threadLock)
			{
				PlayFabWebRequest._requestQueueThread = null;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00017868 File Offset: 0x00015A68
		private void SetupCertificates()
		{
			ServicePointManager.DefaultConnectionLimit = 10;
			ServicePointManager.Expect100Continue = false;
			if (!PlayFabWebRequest.certValidationSet)
			{
				Debug.LogWarning("PlayFab API calls will likely fail because you have not set up a HttpWebRequest certificate validation mechanism");
				Debug.LogWarning("Please set a validation callback into PlayFab.Internal.PlayFabWebRequest.CustomCertValidationHook, or set PlayFab.Internal.PlayFabWebRequest.SkipCertificateValidation()");
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00017892 File Offset: 0x00015A92
		private static bool AcceptAllCertifications(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return true;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00017895 File Offset: 0x00015A95
		public void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			new Thread(delegate
			{
				this.SimpleHttpsWorker("GET", fullUrl, null, successCallback, errorCallback);
			}).Start();
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x000178CD File Offset: 0x00015ACD
		public void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			new Thread(delegate
			{
				this.SimpleHttpsWorker("PUT", fullUrl, payload, successCallback, errorCallback);
			}).Start();
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001790D File Offset: 0x00015B0D
		public void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			new Thread(delegate
			{
				this.SimpleHttpsWorker("POST", fullUrl, payload, successCallback, errorCallback);
			}).Start();
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00017950 File Offset: 0x00015B50
		private void SimpleHttpsWorker(string httpMethod, string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(fullUrl);
			httpWebRequest.UserAgent = "UnityEngine-Unity; Version: " + PlayFabWebRequest._unityVersion;
			httpWebRequest.Method = httpMethod;
			httpWebRequest.KeepAlive = PlayFabSettings.RequestKeepAlive;
			httpWebRequest.Timeout = PlayFabSettings.RequestTimeout;
			httpWebRequest.AllowWriteStreamBuffering = false;
			httpWebRequest.ReadWriteTimeout = PlayFabSettings.RequestTimeout;
			if (payload != null)
			{
				httpWebRequest.ContentLength = (long)payload.Length;
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					requestStream.Write(payload, 0, payload.Length);
				}
			}
			try
			{
				WebResponse response = httpWebRequest.GetResponse();
				byte[] array = null;
				using (Stream responseStream = response.GetResponseStream())
				{
					if (responseStream != null)
					{
						array = new byte[response.ContentLength];
						responseStream.Read(array, 0, array.Length);
					}
				}
				successCallback(array);
			}
			catch (WebException ex)
			{
				try
				{
					using (Stream responseStream2 = ex.Response.GetResponseStream())
					{
						if (responseStream2 != null)
						{
							using (StreamReader streamReader = new StreamReader(responseStream2))
							{
								errorCallback(streamReader.ReadToEnd());
							}
						}
					}
				}
				catch (Exception ex2)
				{
					Debug.LogException(ex2);
				}
			}
			catch (Exception ex3)
			{
				Debug.LogException(ex3);
			}
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00017AD0 File Offset: 0x00015CD0
		public void MakeApiCall(object reqContainerObj)
		{
			CallRequestContainer callRequestContainer = (CallRequestContainer)reqContainerObj;
			callRequestContainer.HttpState = HttpRequestState.Idle;
			List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
			lock (activeRequests)
			{
				PlayFabWebRequest.ActiveRequests.Insert(0, callRequestContainer);
			}
			PlayFabWebRequest.ActivateThreadWorker();
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00017B28 File Offset: 0x00015D28
		private static void ActivateThreadWorker()
		{
			object threadLock = PlayFabWebRequest._ThreadLock;
			lock (threadLock)
			{
				if (PlayFabWebRequest._requestQueueThread == null)
				{
					PlayFabWebRequest._requestQueueThread = new Thread(new ThreadStart(PlayFabWebRequest.WorkerThreadMainLoop));
					PlayFabWebRequest._requestQueueThread.Start();
				}
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00017B8C File Offset: 0x00015D8C
		private static void WorkerThreadMainLoop()
		{
			try
			{
				object obj = PlayFabWebRequest._ThreadLock;
				lock (obj)
				{
					PlayFabWebRequest._threadKillTime = DateTime.UtcNow + PlayFabWebRequest.ThreadKillTimeout;
				}
				List<CallRequestContainer> list = new List<CallRequestContainer>();
				bool flag2;
				do
				{
					List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
					lock (activeRequests)
					{
						list.AddRange(PlayFabWebRequest.ActiveRequests);
						PlayFabWebRequest.ActiveRequests.Clear();
						PlayFabWebRequest._activeCallCount = list.Count;
					}
					int count = list.Count;
					for (int i = count - 1; i >= 0; i--)
					{
						switch (list[i].HttpState)
						{
						case HttpRequestState.Sent:
							if (list[i].HttpRequest.HaveResponse)
							{
								PlayFabWebRequest.ProcessHttpResponse(list[i]);
							}
							break;
						case HttpRequestState.Received:
							PlayFabWebRequest.ProcessJsonResponse(list[i]);
							list.RemoveAt(i);
							break;
						case HttpRequestState.Idle:
							PlayFabWebRequest.Post(list[i]);
							break;
						case HttpRequestState.Error:
							list.RemoveAt(i);
							break;
						}
					}
					obj = PlayFabWebRequest._ThreadLock;
					lock (obj)
					{
						DateTime utcNow = DateTime.UtcNow;
						if (count > 0 && PlayFabWebRequest._isApplicationPlaying)
						{
							PlayFabWebRequest._threadKillTime = utcNow + PlayFabWebRequest.ThreadKillTimeout;
						}
						flag2 = utcNow <= PlayFabWebRequest._threadKillTime;
						if (!flag2)
						{
							PlayFabWebRequest._requestQueueThread = null;
						}
					}
					Thread.Sleep(1);
				}
				while (flag2);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				PlayFabWebRequest._requestQueueThread = null;
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00017D7C File Offset: 0x00015F7C
		private static void Post(CallRequestContainer reqContainer)
		{
			try
			{
				reqContainer.HttpRequest = (HttpWebRequest)WebRequest.Create(reqContainer.FullUrl);
				reqContainer.HttpRequest.UserAgent = "UnityEngine-Unity; Version: " + PlayFabWebRequest._unityVersion;
				reqContainer.HttpRequest.SendChunked = false;
				reqContainer.HttpRequest.Proxy = null;
				foreach (KeyValuePair<string, string> keyValuePair in reqContainer.RequestHeaders)
				{
					reqContainer.HttpRequest.Headers.Add(keyValuePair.Key, keyValuePair.Value);
				}
				reqContainer.HttpRequest.ContentType = "application/json";
				reqContainer.HttpRequest.Method = "POST";
				reqContainer.HttpRequest.KeepAlive = PlayFabSettings.RequestKeepAlive;
				reqContainer.HttpRequest.Timeout = PlayFabSettings.RequestTimeout;
				reqContainer.HttpRequest.AllowWriteStreamBuffering = false;
				reqContainer.HttpRequest.Proxy = null;
				reqContainer.HttpRequest.ContentLength = (long)reqContainer.Payload.Length;
				reqContainer.HttpRequest.ReadWriteTimeout = PlayFabSettings.RequestTimeout;
				using (Stream requestStream = reqContainer.HttpRequest.GetRequestStream())
				{
					requestStream.Write(reqContainer.Payload, 0, reqContainer.Payload.Length);
				}
				reqContainer.HttpState = HttpRequestState.Sent;
			}
			catch (WebException ex)
			{
				reqContainer.JsonResponse = PlayFabWebRequest.ResponseToString(ex.Response) ?? (ex.Status.ToString() + ": WebException making http request to: " + reqContainer.FullUrl);
				Debug.LogException(new WebException(reqContainer.JsonResponse, ex));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
			catch (Exception ex2)
			{
				reqContainer.JsonResponse = "Unhandled exception in Post : " + reqContainer.FullUrl;
				Debug.LogException(new Exception(reqContainer.JsonResponse, ex2));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00017FBC File Offset: 0x000161BC
		private static void ProcessHttpResponse(CallRequestContainer reqContainer)
		{
			try
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)reqContainer.HttpRequest.GetResponse();
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					reqContainer.JsonResponse = PlayFabWebRequest.ResponseToString(httpWebResponse);
				}
				if (httpWebResponse.StatusCode != HttpStatusCode.OK || string.IsNullOrEmpty(reqContainer.JsonResponse))
				{
					reqContainer.JsonResponse = reqContainer.JsonResponse ?? "No response from server";
					PlayFabWebRequest.QueueRequestError(reqContainer);
				}
				else
				{
					reqContainer.HttpState = HttpRequestState.Received;
				}
			}
			catch (Exception ex)
			{
				string text = "Unhandled exception in ProcessHttpResponse : " + reqContainer.FullUrl;
				reqContainer.JsonResponse = reqContainer.JsonResponse ?? text;
				Debug.LogException(new Exception(text, ex));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001807C File Offset: 0x0001627C
		private static void QueueRequestError(CallRequestContainer reqContainer)
		{
			reqContainer.Error = PlayFabHttp.GeneratePlayFabError(reqContainer.ApiEndpoint, reqContainer.JsonResponse, reqContainer.CustomData);
			reqContainer.HttpState = HttpRequestState.Error;
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				PlayFabWebRequest.ResultQueueTransferThread.Enqueue(delegate
				{
					PlayFabHttp.SendErrorEvent(reqContainer.ApiRequest, reqContainer.Error);
					if (reqContainer.ErrorCallback != null)
					{
						reqContainer.ErrorCallback(reqContainer.Error);
					}
				});
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00018118 File Offset: 0x00016318
		private static void ProcessJsonResponse(CallRequestContainer reqContainer)
		{
			try
			{
				ISerializerPlugin plugin = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
				HttpResponseObject httpResponseObject = plugin.DeserializeObject<HttpResponseObject>(reqContainer.JsonResponse);
				if (httpResponseObject == null || httpResponseObject.code != 200)
				{
					PlayFabWebRequest.QueueRequestError(reqContainer);
				}
				else
				{
					reqContainer.JsonResponse = plugin.SerializeObject(httpResponseObject.data);
					reqContainer.DeserializeResultJson();
					reqContainer.ApiResult.Request = reqContainer.ApiRequest;
					reqContainer.ApiResult.CustomData = reqContainer.CustomData;
					if (PlayFabWebRequest._isApplicationPlaying)
					{
						SingletonMonoBehaviour<PlayFabHttp>.instance.OnPlayFabApiResult(reqContainer);
					}
					Queue<Action> queue = PlayFabWebRequest.ResultQueueTransferThread;
					lock (queue)
					{
						PlayFabWebRequest.ResultQueueTransferThread.Enqueue(delegate
						{
							PlayFabDeviceUtil.OnPlayFabLogin(reqContainer.ApiResult, reqContainer.settings, reqContainer.instanceApi);
						});
					}
					queue = PlayFabWebRequest.ResultQueueTransferThread;
					lock (queue)
					{
						PlayFabWebRequest.ResultQueueTransferThread.Enqueue(delegate
						{
							try
							{
								PlayFabHttp.SendEvent(reqContainer.ApiEndpoint, reqContainer.ApiRequest, reqContainer.ApiResult, ApiProcessingEventType.Post);
								reqContainer.InvokeSuccessCallback();
							}
							catch (Exception ex2)
							{
								Debug.LogException(ex2);
							}
						});
					}
				}
			}
			catch (Exception ex)
			{
				string text = "Unhandled exception in ProcessJsonResponse : " + reqContainer.FullUrl;
				reqContainer.JsonResponse = reqContainer.JsonResponse ?? text;
				Debug.LogException(new Exception(text, ex));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000182EC File Offset: 0x000164EC
		public void Update()
		{
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				while (PlayFabWebRequest.ResultQueueTransferThread.Count > 0)
				{
					Action action = PlayFabWebRequest.ResultQueueTransferThread.Dequeue();
					PlayFabWebRequest.ResultQueueMainThread.Enqueue(action);
				}
				goto IL_0050;
			}
			IL_0041:
			PlayFabWebRequest.ResultQueueMainThread.Dequeue()();
			IL_0050:
			if (PlayFabWebRequest.ResultQueueMainThread.Count <= 0)
			{
				return;
			}
			goto IL_0041;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00018368 File Offset: 0x00016568
		private static string ResponseToString(WebResponse webResponse)
		{
			if (webResponse == null)
			{
				return null;
			}
			string text;
			try
			{
				using (Stream responseStream = webResponse.GetResponseStream())
				{
					if (responseStream == null)
					{
						text = null;
					}
					else
					{
						using (StreamReader streamReader = new StreamReader(responseStream))
						{
							text = streamReader.ReadToEnd();
						}
					}
				}
			}
			catch (WebException ex)
			{
				try
				{
					using (Stream responseStream2 = ex.Response.GetResponseStream())
					{
						if (responseStream2 == null)
						{
							text = null;
						}
						else
						{
							using (StreamReader streamReader2 = new StreamReader(responseStream2))
							{
								text = streamReader2.ReadToEnd();
							}
						}
					}
				}
				catch (Exception ex2)
				{
					Debug.LogException(ex2);
					text = null;
				}
			}
			catch (Exception ex3)
			{
				Debug.LogException(ex3);
				text = null;
			}
			return text;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001845C File Offset: 0x0001665C
		public int GetPendingMessages()
		{
			int num = 0;
			List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
			lock (activeRequests)
			{
				num += PlayFabWebRequest.ActiveRequests.Count + PlayFabWebRequest._activeCallCount;
			}
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				num += PlayFabWebRequest.ResultQueueTransferThread.Count;
			}
			return num;
		}

		// Token: 0x04000DE0 RID: 3552
		private static readonly Queue<Action> ResultQueueTransferThread = new Queue<Action>();

		// Token: 0x04000DE1 RID: 3553
		private static readonly Queue<Action> ResultQueueMainThread = new Queue<Action>();

		// Token: 0x04000DE2 RID: 3554
		private static readonly List<CallRequestContainer> ActiveRequests = new List<CallRequestContainer>();

		// Token: 0x04000DE3 RID: 3555
		private static bool certValidationSet = false;

		// Token: 0x04000DE4 RID: 3556
		private static Thread _requestQueueThread;

		// Token: 0x04000DE5 RID: 3557
		private static readonly object _ThreadLock = new object();

		// Token: 0x04000DE6 RID: 3558
		private static readonly TimeSpan ThreadKillTimeout = TimeSpan.FromSeconds(60.0);

		// Token: 0x04000DE7 RID: 3559
		private static DateTime _threadKillTime = DateTime.UtcNow + PlayFabWebRequest.ThreadKillTimeout;

		// Token: 0x04000DE8 RID: 3560
		private static bool _isApplicationPlaying;

		// Token: 0x04000DE9 RID: 3561
		private static int _activeCallCount;

		// Token: 0x04000DEA RID: 3562
		private static string _unityVersion;

		// Token: 0x04000DEB RID: 3563
		private bool _isInitialized;
	}
}
