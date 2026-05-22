using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Unity.Cloud.UserReporting.Client;
using Unity.Cloud.UserReporting.Plugin.SimpleJson;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Networking;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace Unity.Cloud.UserReporting.Plugin
{
	// Token: 0x0200035D RID: 861
	public class UnityUserReportingPlatform : IUserReportingPlatform
	{
		// Token: 0x060023BE RID: 9150 RVA: 0x000DF588 File Offset: 0x000DD788
		public UnityUserReportingPlatform()
		{
			this.logMessages = new List<UnityUserReportingPlatform.LogMessage>();
			this.postOperations = new List<UnityUserReportingPlatform.PostOperation>();
			this.screenshotOperations = new List<UnityUserReportingPlatform.ScreenshotOperation>();
			this.screenshotStopwatch = new Stopwatch();
			this.profilerSamplers = new List<UnityUserReportingPlatform.ProfilerSampler>();
			foreach (KeyValuePair<string, string> keyValuePair in this.GetSamplerNames())
			{
				Sampler sampler = Sampler.Get(keyValuePair.Key);
				if (sampler.isValid)
				{
					Recorder recorder = sampler.GetRecorder();
					recorder.enabled = true;
					UnityUserReportingPlatform.ProfilerSampler profilerSampler = default(UnityUserReportingPlatform.ProfilerSampler);
					profilerSampler.Name = keyValuePair.Value;
					profilerSampler.Recorder = recorder;
					this.profilerSamplers.Add(profilerSampler);
				}
			}
			Application.logMessageReceivedThreaded += delegate(string logString, string stackTrace, LogType logType)
			{
				List<UnityUserReportingPlatform.LogMessage> list = this.logMessages;
				lock (list)
				{
					UnityUserReportingPlatform.LogMessage logMessage = default(UnityUserReportingPlatform.LogMessage);
					logMessage.LogString = logString;
					logMessage.StackTrace = stackTrace;
					logMessage.LogType = logType;
					this.logMessages.Add(logMessage);
				}
			};
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x000DF670 File Offset: 0x000DD870
		public T DeserializeJson<T>(string json)
		{
			return SimpleJson.DeserializeObject<T>(json);
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000DF678 File Offset: 0x000DD878
		public void OnEndOfFrame(UserReportingClient client)
		{
			int i = 0;
			while (i < this.screenshotOperations.Count)
			{
				UnityUserReportingPlatform.ScreenshotOperation screenshotOperation = this.screenshotOperations[i];
				if (screenshotOperation.Stage == UnityUserReportingPlatform.ScreenshotStage.Render && screenshotOperation.WaitFrames < 1)
				{
					Camera camera = screenshotOperation.Source as Camera;
					if (camera != null)
					{
						this.screenshotStopwatch.Reset();
						this.screenshotStopwatch.Start();
						RenderTexture renderTexture = new RenderTexture(screenshotOperation.MaximumWidth, screenshotOperation.MaximumHeight, 24);
						RenderTexture targetTexture = camera.targetTexture;
						camera.targetTexture = renderTexture;
						camera.Render();
						camera.targetTexture = targetTexture;
						this.screenshotStopwatch.Stop();
						client.SampleClientMetric("Screenshot.Render", (double)this.screenshotStopwatch.ElapsedMilliseconds);
						screenshotOperation.Source = renderTexture;
						screenshotOperation.Stage = UnityUserReportingPlatform.ScreenshotStage.ReadPixels;
						screenshotOperation.WaitFrames = 15;
						i++;
						continue;
					}
					screenshotOperation.Stage = UnityUserReportingPlatform.ScreenshotStage.ReadPixels;
				}
				if (screenshotOperation.Stage == UnityUserReportingPlatform.ScreenshotStage.ReadPixels && screenshotOperation.WaitFrames < 1)
				{
					this.screenshotStopwatch.Reset();
					this.screenshotStopwatch.Start();
					RenderTexture renderTexture2 = screenshotOperation.Source as RenderTexture;
					if (renderTexture2 != null)
					{
						RenderTexture active = RenderTexture.active;
						RenderTexture.active = renderTexture2;
						screenshotOperation.Texture = new Texture2D(renderTexture2.width, renderTexture2.height, TextureFormat.ARGB32, true);
						screenshotOperation.Texture.ReadPixels(new Rect(0f, 0f, (float)renderTexture2.width, (float)renderTexture2.height), 0, 0);
						screenshotOperation.Texture.Apply();
						RenderTexture.active = active;
					}
					else
					{
						screenshotOperation.Texture = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, true);
						screenshotOperation.Texture.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0);
						screenshotOperation.Texture.Apply();
					}
					this.screenshotStopwatch.Stop();
					client.SampleClientMetric("Screenshot.ReadPixels", (double)this.screenshotStopwatch.ElapsedMilliseconds);
					screenshotOperation.Stage = UnityUserReportingPlatform.ScreenshotStage.GetPixels;
					screenshotOperation.WaitFrames = 15;
					i++;
				}
				else if (screenshotOperation.Stage == UnityUserReportingPlatform.ScreenshotStage.GetPixels && screenshotOperation.WaitFrames < 1)
				{
					this.screenshotStopwatch.Reset();
					this.screenshotStopwatch.Start();
					int num = ((screenshotOperation.MaximumWidth > 32) ? screenshotOperation.MaximumWidth : 32);
					int num2 = ((screenshotOperation.MaximumHeight > 32) ? screenshotOperation.MaximumHeight : 32);
					int num3 = screenshotOperation.Texture.width;
					int num4 = screenshotOperation.Texture.height;
					int num5 = 0;
					while (num3 > num || num4 > num2)
					{
						num3 /= 2;
						num4 /= 2;
						num5++;
					}
					screenshotOperation.TextureResized = new Texture2D(num3, num4);
					screenshotOperation.TextureResized.SetPixels(screenshotOperation.Texture.GetPixels(num5));
					screenshotOperation.TextureResized.Apply();
					this.screenshotStopwatch.Stop();
					client.SampleClientMetric("Screenshot.GetPixels", (double)this.screenshotStopwatch.ElapsedMilliseconds);
					screenshotOperation.Stage = UnityUserReportingPlatform.ScreenshotStage.EncodeToPNG;
					screenshotOperation.WaitFrames = 15;
					i++;
				}
				else if (screenshotOperation.Stage == UnityUserReportingPlatform.ScreenshotStage.EncodeToPNG && screenshotOperation.WaitFrames < 1)
				{
					this.screenshotStopwatch.Reset();
					this.screenshotStopwatch.Start();
					screenshotOperation.PngData = screenshotOperation.TextureResized.EncodeToPNG();
					this.screenshotStopwatch.Stop();
					client.SampleClientMetric("Screenshot.EncodeToPNG", (double)this.screenshotStopwatch.ElapsedMilliseconds);
					screenshotOperation.Stage = UnityUserReportingPlatform.ScreenshotStage.Done;
					i++;
				}
				else
				{
					if (screenshotOperation.Stage == UnityUserReportingPlatform.ScreenshotStage.Done && screenshotOperation.WaitFrames < 1)
					{
						screenshotOperation.Callback(screenshotOperation.FrameNumber, screenshotOperation.PngData);
						global::UnityEngine.Object.Destroy(screenshotOperation.Texture);
						global::UnityEngine.Object.Destroy(screenshotOperation.TextureResized);
						this.screenshotOperations.Remove(screenshotOperation);
					}
					UnityUserReportingPlatform.ScreenshotOperation screenshotOperation2 = screenshotOperation;
					int waitFrames = screenshotOperation2.WaitFrames;
					screenshotOperation2.WaitFrames = waitFrames - 1;
				}
			}
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000DFA60 File Offset: 0x000DDC60
		public void Post(string endpoint, string contentType, byte[] content, Action<float, float> progressCallback, Action<bool, byte[]> callback)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(endpoint, "POST");
			unityWebRequest.uploadHandler = new UploadHandlerRaw(content);
			unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
			unityWebRequest.SetRequestHeader("Content-Type", contentType);
			unityWebRequest.SendWebRequest();
			UnityUserReportingPlatform.PostOperation postOperation = new UnityUserReportingPlatform.PostOperation();
			postOperation.WebRequest = unityWebRequest;
			postOperation.Callback = callback;
			postOperation.ProgressCallback = progressCallback;
			this.postOperations.Add(postOperation);
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000DFACC File Offset: 0x000DDCCC
		public void RunTask(Func<object> task, Action<object> callback)
		{
			callback(task());
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000DFADA File Offset: 0x000DDCDA
		public void SendAnalyticsEvent(string eventName, Dictionary<string, object> eventData)
		{
			Analytics.CustomEvent(eventName, eventData);
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000DFAE4 File Offset: 0x000DDCE4
		public string SerializeJson(object instance)
		{
			return SimpleJson.SerializeObject(instance);
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x000DFAEC File Offset: 0x000DDCEC
		public void TakeScreenshot(int frameNumber, int maximumWidth, int maximumHeight, object source, Action<int, byte[]> callback)
		{
			UnityUserReportingPlatform.ScreenshotOperation screenshotOperation = new UnityUserReportingPlatform.ScreenshotOperation();
			screenshotOperation.FrameNumber = frameNumber;
			screenshotOperation.MaximumWidth = maximumWidth;
			screenshotOperation.MaximumHeight = maximumHeight;
			screenshotOperation.Source = source;
			screenshotOperation.Callback = callback;
			screenshotOperation.UnityFrame = Time.frameCount;
			this.screenshotOperations.Add(screenshotOperation);
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x000DFB3C File Offset: 0x000DDD3C
		public void Update(UserReportingClient client)
		{
			List<UnityUserReportingPlatform.LogMessage> list = this.logMessages;
			lock (list)
			{
				foreach (UnityUserReportingPlatform.LogMessage logMessage in this.logMessages)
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
				foreach (UnityUserReportingPlatform.ProfilerSampler profilerSampler in this.profilerSamplers)
				{
					client.SampleMetric(profilerSampler.Name, profilerSampler.GetValue());
				}
			}
			int i = 0;
			while (i < this.postOperations.Count)
			{
				UnityUserReportingPlatform.PostOperation postOperation = this.postOperations[i];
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

		// Token: 0x060023C7 RID: 9159 RVA: 0x000DFD8C File Offset: 0x000DDF8C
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

		// Token: 0x060023C8 RID: 9160 RVA: 0x000E006C File Offset: 0x000DE26C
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

		// Token: 0x060023C9 RID: 9161 RVA: 0x000E01C0 File Offset: 0x000DE3C0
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

		// Token: 0x060023CA RID: 9162 RVA: 0x000E0320 File Offset: 0x000DE520
		public virtual void SampleAutomaticMetrics(UserReportingClient client)
		{
			client.SampleMetric("Graphics.FramesPerSecond", (double)(1f / Time.deltaTime));
			client.SampleMetric("Memory.MonoUsedSizeInBytes", (double)Profiler.GetMonoUsedSizeLong());
			client.SampleMetric("Memory.TotalAllocatedMemoryInBytes", (double)Profiler.GetTotalAllocatedMemoryLong());
			client.SampleMetric("Memory.TotalReservedMemoryInBytes", (double)Profiler.GetTotalReservedMemoryLong());
			client.SampleMetric("Memory.TotalUnusedReservedMemoryInBytes", (double)Profiler.GetTotalUnusedReservedMemoryLong());
			client.SampleMetric("Battery.BatteryLevelInPercent", (double)SystemInfo.batteryLevel);
		}

		// Token: 0x0400184A RID: 6218
		private List<UnityUserReportingPlatform.LogMessage> logMessages;

		// Token: 0x0400184B RID: 6219
		private List<UnityUserReportingPlatform.PostOperation> postOperations;

		// Token: 0x0400184C RID: 6220
		private List<UnityUserReportingPlatform.ProfilerSampler> profilerSamplers;

		// Token: 0x0400184D RID: 6221
		private List<UnityUserReportingPlatform.ScreenshotOperation> screenshotOperations;

		// Token: 0x0400184E RID: 6222
		private Stopwatch screenshotStopwatch;

		// Token: 0x0400184F RID: 6223
		private List<UnityUserReportingPlatform.PostOperation> taskOperations;

		// Token: 0x0200035E RID: 862
		private struct LogMessage
		{
			// Token: 0x04001850 RID: 6224
			public string LogString;

			// Token: 0x04001851 RID: 6225
			public LogType LogType;

			// Token: 0x04001852 RID: 6226
			public string StackTrace;
		}

		// Token: 0x0200035F RID: 863
		private class PostOperation
		{
			// Token: 0x17000914 RID: 2324
			// (get) Token: 0x060023CC RID: 9164 RVA: 0x000E0404 File Offset: 0x000DE604
			// (set) Token: 0x060023CD RID: 9165 RVA: 0x000E040C File Offset: 0x000DE60C
			public Action<bool, byte[]> Callback { get; set; }

			// Token: 0x17000915 RID: 2325
			// (get) Token: 0x060023CE RID: 9166 RVA: 0x000E0415 File Offset: 0x000DE615
			// (set) Token: 0x060023CF RID: 9167 RVA: 0x000E041D File Offset: 0x000DE61D
			public Action<float, float> ProgressCallback { get; set; }

			// Token: 0x17000916 RID: 2326
			// (get) Token: 0x060023D0 RID: 9168 RVA: 0x000E0426 File Offset: 0x000DE626
			// (set) Token: 0x060023D1 RID: 9169 RVA: 0x000E042E File Offset: 0x000DE62E
			public UnityWebRequest WebRequest { get; set; }
		}

		// Token: 0x02000360 RID: 864
		private struct ProfilerSampler
		{
			// Token: 0x060023D3 RID: 9171 RVA: 0x000E0437 File Offset: 0x000DE637
			public double GetValue()
			{
				if (this.Recorder == null)
				{
					return 0.0;
				}
				return (double)this.Recorder.elapsedNanoseconds / 1000000.0;
			}

			// Token: 0x04001856 RID: 6230
			public string Name;

			// Token: 0x04001857 RID: 6231
			public Recorder Recorder;
		}

		// Token: 0x02000361 RID: 865
		private class ScreenshotOperation
		{
			// Token: 0x17000917 RID: 2327
			// (get) Token: 0x060023D4 RID: 9172 RVA: 0x000E0461 File Offset: 0x000DE661
			// (set) Token: 0x060023D5 RID: 9173 RVA: 0x000E0469 File Offset: 0x000DE669
			public Action<int, byte[]> Callback { get; set; }

			// Token: 0x17000918 RID: 2328
			// (get) Token: 0x060023D6 RID: 9174 RVA: 0x000E0472 File Offset: 0x000DE672
			// (set) Token: 0x060023D7 RID: 9175 RVA: 0x000E047A File Offset: 0x000DE67A
			public int FrameNumber { get; set; }

			// Token: 0x17000919 RID: 2329
			// (get) Token: 0x060023D8 RID: 9176 RVA: 0x000E0483 File Offset: 0x000DE683
			// (set) Token: 0x060023D9 RID: 9177 RVA: 0x000E048B File Offset: 0x000DE68B
			public int MaximumHeight { get; set; }

			// Token: 0x1700091A RID: 2330
			// (get) Token: 0x060023DA RID: 9178 RVA: 0x000E0494 File Offset: 0x000DE694
			// (set) Token: 0x060023DB RID: 9179 RVA: 0x000E049C File Offset: 0x000DE69C
			public int MaximumWidth { get; set; }

			// Token: 0x1700091B RID: 2331
			// (get) Token: 0x060023DC RID: 9180 RVA: 0x000E04A5 File Offset: 0x000DE6A5
			// (set) Token: 0x060023DD RID: 9181 RVA: 0x000E04AD File Offset: 0x000DE6AD
			public byte[] PngData { get; set; }

			// Token: 0x1700091C RID: 2332
			// (get) Token: 0x060023DE RID: 9182 RVA: 0x000E04B6 File Offset: 0x000DE6B6
			// (set) Token: 0x060023DF RID: 9183 RVA: 0x000E04BE File Offset: 0x000DE6BE
			public object Source { get; set; }

			// Token: 0x1700091D RID: 2333
			// (get) Token: 0x060023E0 RID: 9184 RVA: 0x000E04C7 File Offset: 0x000DE6C7
			// (set) Token: 0x060023E1 RID: 9185 RVA: 0x000E04CF File Offset: 0x000DE6CF
			public UnityUserReportingPlatform.ScreenshotStage Stage { get; set; }

			// Token: 0x1700091E RID: 2334
			// (get) Token: 0x060023E2 RID: 9186 RVA: 0x000E04D8 File Offset: 0x000DE6D8
			// (set) Token: 0x060023E3 RID: 9187 RVA: 0x000E04E0 File Offset: 0x000DE6E0
			public Texture2D Texture { get; set; }

			// Token: 0x1700091F RID: 2335
			// (get) Token: 0x060023E4 RID: 9188 RVA: 0x000E04E9 File Offset: 0x000DE6E9
			// (set) Token: 0x060023E5 RID: 9189 RVA: 0x000E04F1 File Offset: 0x000DE6F1
			public Texture2D TextureResized { get; set; }

			// Token: 0x17000920 RID: 2336
			// (get) Token: 0x060023E6 RID: 9190 RVA: 0x000E04FA File Offset: 0x000DE6FA
			// (set) Token: 0x060023E7 RID: 9191 RVA: 0x000E0502 File Offset: 0x000DE702
			public int UnityFrame { get; set; }

			// Token: 0x17000921 RID: 2337
			// (get) Token: 0x060023E8 RID: 9192 RVA: 0x000E050B File Offset: 0x000DE70B
			// (set) Token: 0x060023E9 RID: 9193 RVA: 0x000E0513 File Offset: 0x000DE713
			public int WaitFrames { get; set; }
		}

		// Token: 0x02000362 RID: 866
		private enum ScreenshotStage
		{
			// Token: 0x04001864 RID: 6244
			Render,
			// Token: 0x04001865 RID: 6245
			ReadPixels,
			// Token: 0x04001866 RID: 6246
			GetPixels,
			// Token: 0x04001867 RID: 6247
			EncodeToPNG,
			// Token: 0x04001868 RID: 6248
			Done
		}
	}
}
