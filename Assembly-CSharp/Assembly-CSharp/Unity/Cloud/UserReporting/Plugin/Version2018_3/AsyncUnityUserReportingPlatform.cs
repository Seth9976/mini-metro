using System;
using System.Collections.Generic;
using System.Globalization;
using Unity.Cloud.UserReporting.Client;
using Unity.Cloud.UserReporting.Plugin.SimpleJson;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Networking;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace Unity.Cloud.UserReporting.Plugin.Version2018_3
{
	// Token: 0x02000365 RID: 869
	public class AsyncUnityUserReportingPlatform : IUserReportingPlatform
	{
		// Token: 0x060023F2 RID: 9202 RVA: 0x000E05CC File Offset: 0x000DE7CC
		public AsyncUnityUserReportingPlatform()
		{
			this.logMessages = new List<AsyncUnityUserReportingPlatform.LogMessage>();
			this.postOperations = new List<AsyncUnityUserReportingPlatform.PostOperation>();
			this.profilerSamplers = new List<AsyncUnityUserReportingPlatform.ProfilerSampler>();
			foreach (KeyValuePair<string, string> keyValuePair in this.GetSamplerNames())
			{
				Sampler sampler = Sampler.Get(keyValuePair.Key);
				if (sampler.isValid)
				{
					Recorder recorder = sampler.GetRecorder();
					recorder.enabled = true;
					AsyncUnityUserReportingPlatform.ProfilerSampler profilerSampler = default(AsyncUnityUserReportingPlatform.ProfilerSampler);
					profilerSampler.Name = keyValuePair.Value;
					profilerSampler.Recorder = recorder;
					this.profilerSamplers.Add(profilerSampler);
				}
			}
			Application.logMessageReceivedThreaded += delegate(string logString, string stackTrace, LogType logType)
			{
				List<AsyncUnityUserReportingPlatform.LogMessage> list = this.logMessages;
				lock (list)
				{
					AsyncUnityUserReportingPlatform.LogMessage logMessage = default(AsyncUnityUserReportingPlatform.LogMessage);
					logMessage.LogString = logString;
					logMessage.StackTrace = stackTrace;
					logMessage.LogType = logType;
					this.logMessages.Add(logMessage);
				}
			};
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x000DF670 File Offset: 0x000DD870
		public T DeserializeJson<T>(string json)
		{
			return SimpleJson.DeserializeObject<T>(json);
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x00004B87 File Offset: 0x00002D87
		public void OnEndOfFrame(UserReportingClient client)
		{
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x000E06A0 File Offset: 0x000DE8A0
		public void Post(string endpoint, string contentType, byte[] content, Action<float, float> progressCallback, Action<bool, byte[]> callback)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(endpoint, "POST");
			unityWebRequest.uploadHandler = new UploadHandlerRaw(content);
			unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
			unityWebRequest.SetRequestHeader("Content-Type", contentType);
			unityWebRequest.SendWebRequest();
			AsyncUnityUserReportingPlatform.PostOperation postOperation = new AsyncUnityUserReportingPlatform.PostOperation();
			postOperation.WebRequest = unityWebRequest;
			postOperation.Callback = callback;
			postOperation.ProgressCallback = progressCallback;
			this.postOperations.Add(postOperation);
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x000DFACC File Offset: 0x000DDCCC
		public void RunTask(Func<object> task, Action<object> callback)
		{
			callback(task());
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x000DFADA File Offset: 0x000DDCDA
		public void SendAnalyticsEvent(string eventName, Dictionary<string, object> eventData)
		{
			Analytics.CustomEvent(eventName, eventData);
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x000DFAE4 File Offset: 0x000DDCE4
		public string SerializeJson(object instance)
		{
			return SimpleJson.SerializeObject(instance);
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x00004B87 File Offset: 0x00002D87
		public void TakeScreenshot(int frameNumber, int maximumWidth, int maximumHeight, object source, Action<int, byte[]> callback)
		{
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x000E070C File Offset: 0x000DE90C
		public void Update(UserReportingClient client)
		{
			List<AsyncUnityUserReportingPlatform.LogMessage> list = this.logMessages;
			lock (list)
			{
				foreach (AsyncUnityUserReportingPlatform.LogMessage logMessage in this.logMessages)
				{
					UserReportEventLevel userReportEventLevel = UserReportEventLevel.Info;
					if (logMessage.LogType == LogType.Warning)
					{
						userReportEventLevel = UserReportEventLevel.Warning;
					}
					else if (logMessage.LogType == LogType.Error)
					{
						userReportEventLevel = UserReportEventLevel.Error;
					}
					else if (logMessage.LogType == LogType.Exception)
					{
						userReportEventLevel = UserReportEventLevel.Error;
					}
					else if (logMessage.LogType == LogType.Assert)
					{
						userReportEventLevel = UserReportEventLevel.Error;
					}
					if (client.IsConnectedToLogger)
					{
						client.LogEvent(userReportEventLevel, logMessage.LogString, logMessage.StackTrace);
					}
				}
				this.logMessages.Clear();
			}
			if (client.Configuration.MetricsGatheringMode == MetricsGatheringMode.Automatic)
			{
				this.SampleAutomaticMetrics(client);
				foreach (AsyncUnityUserReportingPlatform.ProfilerSampler profilerSampler in this.profilerSamplers)
				{
					client.SampleMetric(profilerSampler.Name, profilerSampler.GetValue());
				}
			}
			int i = 0;
			while (i < this.postOperations.Count)
			{
				AsyncUnityUserReportingPlatform.PostOperation postOperation = this.postOperations[i];
				if (postOperation.WebRequest.isDone)
				{
					bool flag2 = postOperation.WebRequest.error != null && postOperation.WebRequest.responseCode != 200L;
					if (flag2)
					{
						string text = string.Format("UnityUserReportingPlatform.Post: {0} {1}", postOperation.WebRequest.responseCode, postOperation.WebRequest.error);
						Debug.Log(text);
						client.LogEvent(UserReportEventLevel.Error, text);
					}
					postOperation.ProgressCallback(1f, 1f);
					postOperation.Callback(!flag2, postOperation.WebRequest.downloadHandler.data);
					this.postOperations.Remove(postOperation);
				}
				else
				{
					postOperation.ProgressCallback(postOperation.WebRequest.uploadProgress, postOperation.WebRequest.downloadProgress);
					i++;
				}
			}
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x000E095C File Offset: 0x000DEB5C
		public virtual IDictionary<string, string> GetDeviceMetadata()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("BuildGUID", Application.buildGUID);
			dictionary.Add("DeviceModel", SystemInfo.deviceModel);
			dictionary.Add("DeviceType", SystemInfo.deviceType.ToString());
			dictionary.Add("DeviceUniqueIdentifier", SystemInfo.deviceUniqueIdentifier);
			dictionary.Add("DPI", Screen.dpi.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("GraphicsDeviceName", SystemInfo.graphicsDeviceName);
			dictionary.Add("GraphicsDeviceType", SystemInfo.graphicsDeviceType.ToString());
			dictionary.Add("GraphicsDeviceVendor", SystemInfo.graphicsDeviceVendor);
			dictionary.Add("GraphicsDeviceVersion", SystemInfo.graphicsDeviceVersion);
			dictionary.Add("GraphicsMemorySize", SystemInfo.graphicsMemorySize.ToString());
			dictionary.Add("InstallerName", Application.installerName);
			dictionary.Add("InstallMode", Application.installMode.ToString());
			dictionary.Add("IsEditor", Application.isEditor.ToString());
			dictionary.Add("IsFullScreen", Screen.fullScreen.ToString());
			dictionary.Add("OperatingSystem", SystemInfo.operatingSystem);
			dictionary.Add("OperatingSystemFamily", SystemInfo.operatingSystemFamily.ToString());
			dictionary.Add("Orientation", Screen.orientation.ToString());
			dictionary.Add("Platform", Application.platform.ToString());
			try
			{
				dictionary.Add("QualityLevel", QualitySettings.names[QualitySettings.GetQualityLevel()]);
			}
			catch
			{
			}
			dictionary.Add("ResolutionWidth", Screen.currentResolution.width.ToString());
			dictionary.Add("ResolutionHeight", Screen.currentResolution.height.ToString());
			dictionary.Add("ResolutionRefreshRate", Screen.currentResolution.refreshRate.ToString());
			dictionary.Add("SystemLanguage", Application.systemLanguage.ToString());
			dictionary.Add("SystemMemorySize", SystemInfo.systemMemorySize.ToString());
			dictionary.Add("TargetFrameRate", Application.targetFrameRate.ToString());
			dictionary.Add("UnityVersion", Application.unityVersion);
			dictionary.Add("Version", Application.version);
			dictionary.Add("Source", "Unity");
			Type type = base.GetType();
			dictionary.Add("IUserReportingPlatform", type.Name);
			return dictionary;
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x000E0C3C File Offset: 0x000DEE3C
		public virtual Dictionary<string, string> GetSamplerNames()
		{
			return new Dictionary<string, string>
			{
				{ "AudioManager.FixedUpdate", "AudioManager.FixedUpdateInMilliseconds" },
				{ "AudioManager.Update", "AudioManager.UpdateInMilliseconds" },
				{ "LateBehaviourUpdate", "Behaviors.LateUpdateInMilliseconds" },
				{ "BehaviourUpdate", "Behaviors.UpdateInMilliseconds" },
				{ "Camera.Render", "Camera.RenderInMilliseconds" },
				{ "Overhead", "Engine.OverheadInMilliseconds" },
				{ "WaitForRenderJobs", "Engine.WaitForRenderJobsInMilliseconds" },
				{ "WaitForTargetFPS", "Engine.WaitForTargetFPSInMilliseconds" },
				{ "GUI.Repaint", "GUI.RepaintInMilliseconds" },
				{ "Network.Update", "Network.UpdateInMilliseconds" },
				{ "ParticleSystem.EndUpdateAll", "ParticleSystem.EndUpdateAllInMilliseconds" },
				{ "ParticleSystem.Update", "ParticleSystem.UpdateInMilliseconds" },
				{ "Physics.FetchResults", "Physics.FetchResultsInMilliseconds" },
				{ "Physics.Processing", "Physics.ProcessingInMilliseconds" },
				{ "Physics.ProcessReports", "Physics.ProcessReportsInMilliseconds" },
				{ "Physics.Simulate", "Physics.SimulateInMilliseconds" },
				{ "Physics.UpdateBodies", "Physics.UpdateBodiesInMilliseconds" },
				{ "Physics.Interpolation", "Physics.InterpolationInMilliseconds" },
				{ "Physics2D.DynamicUpdate", "Physics2D.DynamicUpdateInMilliseconds" },
				{ "Physics2D.FixedUpdate", "Physics2D.FixedUpdateInMilliseconds" }
			};
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x000E0D90 File Offset: 0x000DEF90
		public virtual void ModifyUserReport(UserReport userReport)
		{
			global::UnityEngine.SceneManagement.Scene activeScene = SceneManager.GetActiveScene();
			userReport.DeviceMetadata.Add(new UserReportNamedValue("ActiveSceneName", activeScene.name));
			Camera main = Camera.main;
			if (main != null)
			{
				userReport.DeviceMetadata.Add(new UserReportNamedValue("MainCameraName", main.name));
				userReport.DeviceMetadata.Add(new UserReportNamedValue("MainCameraPosition", main.transform.position.ToString()));
				userReport.DeviceMetadata.Add(new UserReportNamedValue("MainCameraForward", main.transform.forward.ToString()));
				RaycastHit raycastHit;
				if (Physics.Raycast(main.transform.position, main.transform.forward, out raycastHit))
				{
					GameObject gameObject = raycastHit.transform.gameObject;
					userReport.DeviceMetadata.Add(new UserReportNamedValue("LookingAt", raycastHit.point.ToString()));
					userReport.DeviceMetadata.Add(new UserReportNamedValue("LookingAtGameObject", gameObject.name));
					userReport.DeviceMetadata.Add(new UserReportNamedValue("LookingAtGameObjectPosition", gameObject.transform.position.ToString()));
				}
			}
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x000E0EF0 File Offset: 0x000DF0F0
		public virtual void SampleAutomaticMetrics(UserReportingClient client)
		{
			client.SampleMetric("Graphics.FramesPerSecond", (double)(1f / Time.deltaTime));
			client.SampleMetric("Memory.MonoUsedSizeInBytes", (double)Profiler.GetMonoUsedSizeLong());
			client.SampleMetric("Memory.TotalAllocatedMemoryInBytes", (double)Profiler.GetTotalAllocatedMemoryLong());
			client.SampleMetric("Memory.TotalReservedMemoryInBytes", (double)Profiler.GetTotalReservedMemoryLong());
			client.SampleMetric("Memory.TotalUnusedReservedMemoryInBytes", (double)Profiler.GetTotalUnusedReservedMemoryLong());
			client.SampleMetric("Battery.BatteryLevelInPercent", (double)SystemInfo.batteryLevel);
		}

		// Token: 0x0400186C RID: 6252
		private List<AsyncUnityUserReportingPlatform.LogMessage> logMessages;

		// Token: 0x0400186D RID: 6253
		private List<AsyncUnityUserReportingPlatform.PostOperation> postOperations;

		// Token: 0x0400186E RID: 6254
		private List<AsyncUnityUserReportingPlatform.ProfilerSampler> profilerSamplers;

		// Token: 0x0400186F RID: 6255
		private List<AsyncUnityUserReportingPlatform.PostOperation> taskOperations;

		// Token: 0x02000366 RID: 870
		private struct LogMessage
		{
			// Token: 0x04001870 RID: 6256
			public string LogString;

			// Token: 0x04001871 RID: 6257
			public LogType LogType;

			// Token: 0x04001872 RID: 6258
			public string StackTrace;
		}

		// Token: 0x02000367 RID: 871
		private class PostOperation
		{
			// Token: 0x17000923 RID: 2339
			// (get) Token: 0x06002400 RID: 9216 RVA: 0x000E0FD4 File Offset: 0x000DF1D4
			// (set) Token: 0x06002401 RID: 9217 RVA: 0x000E0FDC File Offset: 0x000DF1DC
			public Action<bool, byte[]> Callback { get; set; }

			// Token: 0x17000924 RID: 2340
			// (get) Token: 0x06002402 RID: 9218 RVA: 0x000E0FE5 File Offset: 0x000DF1E5
			// (set) Token: 0x06002403 RID: 9219 RVA: 0x000E0FED File Offset: 0x000DF1ED
			public Action<float, float> ProgressCallback { get; set; }

			// Token: 0x17000925 RID: 2341
			// (get) Token: 0x06002404 RID: 9220 RVA: 0x000E0FF6 File Offset: 0x000DF1F6
			// (set) Token: 0x06002405 RID: 9221 RVA: 0x000E0FFE File Offset: 0x000DF1FE
			public UnityWebRequest WebRequest { get; set; }
		}

		// Token: 0x02000368 RID: 872
		private struct ProfilerSampler
		{
			// Token: 0x06002407 RID: 9223 RVA: 0x000E1007 File Offset: 0x000DF207
			public double GetValue()
			{
				if (this.Recorder == null)
				{
					return 0.0;
				}
				return (double)this.Recorder.elapsedNanoseconds / 1000000.0;
			}

			// Token: 0x04001876 RID: 6262
			public string Name;

			// Token: 0x04001877 RID: 6263
			public Recorder Recorder;
		}
	}
}
