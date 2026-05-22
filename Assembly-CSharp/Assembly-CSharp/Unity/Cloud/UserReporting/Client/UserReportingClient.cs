using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace Unity.Cloud.UserReporting.Client
{
	// Token: 0x0200037C RID: 892
	public class UserReportingClient
	{
		// Token: 0x060024AE RID: 9390 RVA: 0x000E30C4 File Offset: 0x000E12C4
		public UserReportingClient(string endpoint, string projectIdentifier, IUserReportingPlatform platform, UserReportingClientConfiguration configuration)
		{
			this.Endpoint = endpoint;
			this.ProjectIdentifier = projectIdentifier;
			this.Platform = platform;
			this.Configuration = configuration;
			this.Configuration.FramesPerMeasure = ((this.Configuration.FramesPerMeasure > 0) ? this.Configuration.FramesPerMeasure : 1);
			this.Configuration.MaximumEventCount = ((this.Configuration.MaximumEventCount > 0) ? this.Configuration.MaximumEventCount : 1);
			this.Configuration.MaximumMeasureCount = ((this.Configuration.MaximumMeasureCount > 0) ? this.Configuration.MaximumMeasureCount : 1);
			this.Configuration.MaximumScreenshotCount = ((this.Configuration.MaximumScreenshotCount > 0) ? this.Configuration.MaximumScreenshotCount : 1);
			this.clientMetrics = new Dictionary<string, UserReportMetric>();
			this.currentMeasureMetadata = new Dictionary<string, string>();
			this.currentMetrics = new Dictionary<string, UserReportMetric>();
			this.events = new CyclicalList<UserReportEvent>(configuration.MaximumEventCount);
			this.measures = new CyclicalList<UserReportMeasure>(configuration.MaximumMeasureCount);
			this.screenshots = new CyclicalList<UserReportScreenshot>(configuration.MaximumScreenshotCount);
			this.deviceMetadata = new List<UserReportNamedValue>();
			foreach (KeyValuePair<string, string> keyValuePair in this.Platform.GetDeviceMetadata())
			{
				this.AddDeviceMetadata(keyValuePair.Key, keyValuePair.Value);
			}
			this.AddDeviceMetadata("UserReportingClientVersion", "2.0");
			this.synchronizedActions = new List<Action>();
			this.currentSynchronizedActions = new List<Action>();
			this.updateStopwatch = new Stopwatch();
			this.IsConnectedToLogger = true;
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x000E327C File Offset: 0x000E147C
		// (set) Token: 0x060024B0 RID: 9392 RVA: 0x000E3284 File Offset: 0x000E1484
		public UserReportingClientConfiguration Configuration { get; private set; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060024B1 RID: 9393 RVA: 0x000E328D File Offset: 0x000E148D
		// (set) Token: 0x060024B2 RID: 9394 RVA: 0x000E3295 File Offset: 0x000E1495
		public string Endpoint { get; private set; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060024B3 RID: 9395 RVA: 0x000E329E File Offset: 0x000E149E
		// (set) Token: 0x060024B4 RID: 9396 RVA: 0x000E32A6 File Offset: 0x000E14A6
		public bool IsConnectedToLogger { get; set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060024B5 RID: 9397 RVA: 0x000E32AF File Offset: 0x000E14AF
		// (set) Token: 0x060024B6 RID: 9398 RVA: 0x000E32B7 File Offset: 0x000E14B7
		public bool IsSelfReporting { get; set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060024B7 RID: 9399 RVA: 0x000E32C0 File Offset: 0x000E14C0
		// (set) Token: 0x060024B8 RID: 9400 RVA: 0x000E32C8 File Offset: 0x000E14C8
		public IUserReportingPlatform Platform { get; private set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060024B9 RID: 9401 RVA: 0x000E32D1 File Offset: 0x000E14D1
		// (set) Token: 0x060024BA RID: 9402 RVA: 0x000E32D9 File Offset: 0x000E14D9
		public string ProjectIdentifier { get; private set; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x000E32E2 File Offset: 0x000E14E2
		// (set) Token: 0x060024BC RID: 9404 RVA: 0x000E32EA File Offset: 0x000E14EA
		public bool SendEventsToAnalytics { get; set; }

		// Token: 0x060024BD RID: 9405 RVA: 0x000E32F4 File Offset: 0x000E14F4
		public void AddDeviceMetadata(string name, string value)
		{
			List<UserReportNamedValue> list = this.deviceMetadata;
			lock (list)
			{
				UserReportNamedValue userReportNamedValue = default(UserReportNamedValue);
				userReportNamedValue.Name = name;
				userReportNamedValue.Value = value;
				this.deviceMetadata.Add(userReportNamedValue);
			}
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x000E3354 File Offset: 0x000E1554
		public void AddMeasureMetadata(string name, string value)
		{
			if (this.currentMeasureMetadata.ContainsKey(name))
			{
				this.currentMeasureMetadata[name] = value;
				return;
			}
			this.currentMeasureMetadata.Add(name, value);
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x000E3380 File Offset: 0x000E1580
		public void ClearScreenshots()
		{
			CyclicalList<UserReportScreenshot> cyclicalList = this.screenshots;
			lock (cyclicalList)
			{
				this.screenshots.Clear();
			}
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x000E33C8 File Offset: 0x000E15C8
		public void CreateUserReport(Action<UserReport> callback)
		{
			this.LogEvent(UserReportEventLevel.Info, "Creating user report.");
			Func<object> <>9__1;
			Action<object> <>9__2;
			this.WaitForPerforation(this.screenshotsTaken, delegate
			{
				IUserReportingPlatform platform = this.Platform;
				Func<object> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = delegate
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						UserReport userReport = new UserReport();
						userReport.ProjectIdentifier = this.ProjectIdentifier;
						List<UserReportNamedValue> list = this.deviceMetadata;
						lock (list)
						{
							userReport.DeviceMetadata = this.deviceMetadata.ToList<UserReportNamedValue>();
						}
						CyclicalList<UserReportEvent> cyclicalList = this.events;
						lock (cyclicalList)
						{
							userReport.Events = this.events.ToList<UserReportEvent>();
						}
						CyclicalList<UserReportMeasure> cyclicalList2 = this.measures;
						lock (cyclicalList2)
						{
							userReport.Measures = this.measures.ToList<UserReportMeasure>();
						}
						CyclicalList<UserReportScreenshot> cyclicalList3 = this.screenshots;
						lock (cyclicalList3)
						{
							userReport.Screenshots = this.screenshots.ToList<UserReportScreenshot>();
						}
						userReport.Complete();
						this.Platform.ModifyUserReport(userReport);
						stopwatch.Stop();
						this.SampleClientMetric("UserReportingClient.CreateUserReport.Task", (double)stopwatch.ElapsedMilliseconds);
						foreach (KeyValuePair<string, UserReportMetric> keyValuePair in this.clientMetrics)
						{
							userReport.ClientMetrics.Add(keyValuePair.Value);
						}
						return userReport;
					});
				}
				Action<object> action;
				if ((action = <>9__2) == null)
				{
					action = (<>9__2 = delegate(object result)
					{
						callback(result as UserReport);
					});
				}
				platform.RunTask(func, action);
			});
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x000E340D File Offset: 0x000E160D
		public string GetEndpoint()
		{
			if (this.Endpoint == null)
			{
				return "https://localhost";
			}
			return this.Endpoint.Trim();
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x000E3428 File Offset: 0x000E1628
		public void LogEvent(UserReportEventLevel level, string message)
		{
			this.LogEvent(level, message, null, null);
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x000E3434 File Offset: 0x000E1634
		public void LogEvent(UserReportEventLevel level, string message, string stackTrace)
		{
			this.LogEvent(level, message, stackTrace, null);
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x000E3440 File Offset: 0x000E1640
		private void LogEvent(UserReportEventLevel level, string message, string stackTrace, Exception exception)
		{
			CyclicalList<UserReportEvent> cyclicalList = this.events;
			lock (cyclicalList)
			{
				UserReportEvent userReportEvent = default(UserReportEvent);
				userReportEvent.Level = level;
				userReportEvent.Message = message;
				userReportEvent.FrameNumber = this.frameNumber;
				userReportEvent.StackTrace = stackTrace;
				userReportEvent.Timestamp = DateTime.UtcNow;
				if (exception != null)
				{
					userReportEvent.Exception = new SerializableException(exception);
				}
				this.events.Add(userReportEvent);
			}
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000E34D4 File Offset: 0x000E16D4
		public void LogException(Exception exception)
		{
			this.LogEvent(UserReportEventLevel.Error, null, null, exception);
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000E34E0 File Offset: 0x000E16E0
		public void SampleClientMetric(string name, double value)
		{
			if (double.IsInfinity(value) || double.IsNaN(value))
			{
				return;
			}
			if (!this.clientMetrics.ContainsKey(name))
			{
				UserReportMetric userReportMetric = default(UserReportMetric);
				userReportMetric.Name = name;
				this.clientMetrics.Add(name, userReportMetric);
			}
			UserReportMetric userReportMetric2 = this.clientMetrics[name];
			userReportMetric2.Sample(value);
			this.clientMetrics[name] = userReportMetric2;
			if (this.IsSelfReporting)
			{
				this.SampleMetric(name, value);
			}
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x000E355C File Offset: 0x000E175C
		public void SampleMetric(string name, double value)
		{
			if (this.Configuration.MetricsGatheringMode == MetricsGatheringMode.Disabled)
			{
				return;
			}
			if (double.IsInfinity(value) || double.IsNaN(value))
			{
				return;
			}
			if (!this.currentMetrics.ContainsKey(name))
			{
				UserReportMetric userReportMetric = default(UserReportMetric);
				userReportMetric.Name = name;
				this.currentMetrics.Add(name, userReportMetric);
			}
			UserReportMetric userReportMetric2 = this.currentMetrics[name];
			userReportMetric2.Sample(value);
			this.currentMetrics[name] = userReportMetric2;
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000E35D8 File Offset: 0x000E17D8
		public void SaveUserReportToDisk(UserReport userReport)
		{
			this.LogEvent(UserReportEventLevel.Info, "Saving user report to disk.");
			string text = this.Platform.SerializeJson(userReport);
			File.WriteAllText("UserReport.json", text);
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000E3609 File Offset: 0x000E1809
		public void SendUserReport(UserReport userReport, Action<bool, UserReport> callback)
		{
			this.SendUserReport(userReport, null, callback);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x000E3614 File Offset: 0x000E1814
		public void SendUserReport(UserReport userReport, Action<float, float> progressCallback, Action<bool, UserReport> callback)
		{
			try
			{
				if (userReport != null)
				{
					if (userReport.Identifier != null)
					{
						this.LogEvent(UserReportEventLevel.Warning, "Identifier cannot be set on the client side. The value provided was discarded.");
					}
					else if (userReport.ContentLength != 0L)
					{
						this.LogEvent(UserReportEventLevel.Warning, "ContentLength cannot be set on the client side. The value provided was discarded.");
					}
					else if (userReport.ReceivedOn != default(DateTime))
					{
						this.LogEvent(UserReportEventLevel.Warning, "ReceivedOn cannot be set on the client side. The value provided was discarded.");
					}
					else if (userReport.ExpiresOn != default(DateTime))
					{
						this.LogEvent(UserReportEventLevel.Warning, "ExpiresOn cannot be set on the client side. The value provided was discarded.");
					}
					else
					{
						this.LogEvent(UserReportEventLevel.Info, "Sending user report.");
						string text = this.Platform.SerializeJson(userReport);
						byte[] bytes = Encoding.UTF8.GetBytes(text);
						string endpoint = this.GetEndpoint();
						string text2 = string.Format(string.Format("{0}/api/userreporting", endpoint), Array.Empty<object>());
						this.Platform.Post(text2, "application/json", bytes, delegate(float uploadProgress, float downloadProgress)
						{
							if (progressCallback != null)
							{
								progressCallback(uploadProgress, downloadProgress);
							}
						}, delegate(bool success, byte[] result)
						{
							this.synchronizedActions.Add(delegate
							{
								if (success)
								{
									try
									{
										string @string = Encoding.UTF8.GetString(result);
										UserReport userReport2 = this.Platform.DeserializeJson<UserReport>(@string);
										if (userReport2 != null)
										{
											if (this.SendEventsToAnalytics)
											{
												Dictionary<string, object> dictionary = new Dictionary<string, object>();
												dictionary.Add("UserReportIdentifier", userReport.Identifier);
												this.Platform.SendAnalyticsEvent("UserReportingClient.SendUserReport", dictionary);
											}
											callback(success, userReport2);
										}
										else
										{
											callback(false, null);
										}
										return;
									}
									catch (Exception ex2)
									{
										this.LogEvent(UserReportEventLevel.Error, string.Format("Sending user report failed: {0}", ex2.ToString()));
										callback(false, null);
										return;
									}
								}
								this.LogEvent(UserReportEventLevel.Error, "Sending user report failed.");
								callback(false, null);
							});
						});
					}
				}
			}
			catch (Exception ex)
			{
				this.LogEvent(UserReportEventLevel.Error, string.Format("Sending user report failed: {0}", ex.ToString()));
				callback(false, null);
			}
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000E37A0 File Offset: 0x000E19A0
		public void TakeScreenshot(int maximumWidth, int maximumHeight, Action<UserReportScreenshot> callback)
		{
			this.TakeScreenshotFromSource(maximumWidth, maximumHeight, null, callback);
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x000E37AC File Offset: 0x000E19AC
		public void TakeScreenshotFromSource(int maximumWidth, int maximumHeight, object source, Action<UserReportScreenshot> callback)
		{
			this.LogEvent(UserReportEventLevel.Info, "Taking screenshot.");
			this.screenshotsTaken++;
			this.Platform.TakeScreenshot(this.frameNumber, maximumWidth, maximumHeight, source, delegate(int passedFrameNumber, byte[] data)
			{
				this.synchronizedActions.Add(delegate
				{
					CyclicalList<UserReportScreenshot> cyclicalList = this.screenshots;
					lock (cyclicalList)
					{
						UserReportScreenshot userReportScreenshot = default(UserReportScreenshot);
						userReportScreenshot.FrameNumber = passedFrameNumber;
						userReportScreenshot.DataBase64 = Convert.ToBase64String(data);
						this.screenshots.Add(userReportScreenshot);
						this.screenshotsSaved++;
						callback(userReportScreenshot);
					}
				});
			});
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x000E3808 File Offset: 0x000E1A08
		public void Update()
		{
			this.updateStopwatch.Reset();
			this.updateStopwatch.Start();
			this.Platform.Update(this);
			if (this.Configuration.MetricsGatheringMode != MetricsGatheringMode.Disabled)
			{
				this.isMeasureBoundary = false;
				int framesPerMeasure = this.Configuration.FramesPerMeasure;
				if (this.measureFrames >= framesPerMeasure)
				{
					CyclicalList<UserReportMeasure> cyclicalList = this.measures;
					lock (cyclicalList)
					{
						UserReportMeasure userReportMeasure = default(UserReportMeasure);
						userReportMeasure.StartFrameNumber = this.frameNumber - framesPerMeasure;
						userReportMeasure.EndFrameNumber = this.frameNumber - 1;
						UserReportMeasure nextEviction = this.measures.GetNextEviction();
						if (nextEviction.Metrics != null)
						{
							userReportMeasure.Metadata = nextEviction.Metadata;
							userReportMeasure.Metrics = nextEviction.Metrics;
						}
						else
						{
							userReportMeasure.Metadata = new List<UserReportNamedValue>();
							userReportMeasure.Metrics = new List<UserReportMetric>();
						}
						userReportMeasure.Metadata.Clear();
						userReportMeasure.Metrics.Clear();
						foreach (KeyValuePair<string, string> keyValuePair in this.currentMeasureMetadata)
						{
							UserReportNamedValue userReportNamedValue = default(UserReportNamedValue);
							userReportNamedValue.Name = keyValuePair.Key;
							userReportNamedValue.Value = keyValuePair.Value;
							userReportMeasure.Metadata.Add(userReportNamedValue);
						}
						foreach (KeyValuePair<string, UserReportMetric> keyValuePair2 in this.currentMetrics)
						{
							userReportMeasure.Metrics.Add(keyValuePair2.Value);
						}
						this.currentMetrics.Clear();
						this.measures.Add(userReportMeasure);
						this.measureFrames = 0;
						this.isMeasureBoundary = true;
					}
				}
				this.measureFrames++;
			}
			else
			{
				this.isMeasureBoundary = true;
			}
			foreach (Action action in this.synchronizedActions)
			{
				this.currentSynchronizedActions.Add(action);
			}
			this.synchronizedActions.Clear();
			foreach (Action action2 in this.currentSynchronizedActions)
			{
				action2();
			}
			this.currentSynchronizedActions.Clear();
			this.frameNumber++;
			this.updateStopwatch.Stop();
			this.SampleClientMetric("UserReportingClient.Update", (double)this.updateStopwatch.ElapsedMilliseconds);
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x000E3B28 File Offset: 0x000E1D28
		public void UpdateOnEndOfFrame()
		{
			this.updateStopwatch.Reset();
			this.updateStopwatch.Start();
			this.Platform.OnEndOfFrame(this);
			this.updateStopwatch.Stop();
			this.SampleClientMetric("UserReportingClient.UpdateOnEndOfFrame", (double)this.updateStopwatch.ElapsedMilliseconds);
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x000E3B7C File Offset: 0x000E1D7C
		private void WaitForPerforation(int currentScreenshotsTaken, Action callback)
		{
			if (this.screenshotsSaved >= currentScreenshotsTaken && this.isMeasureBoundary)
			{
				callback();
				return;
			}
			this.synchronizedActions.Add(delegate
			{
				this.WaitForPerforation(currentScreenshotsTaken, callback);
			});
		}

		// Token: 0x0400189D RID: 6301
		private Dictionary<string, UserReportMetric> clientMetrics;

		// Token: 0x0400189E RID: 6302
		private Dictionary<string, string> currentMeasureMetadata;

		// Token: 0x0400189F RID: 6303
		private Dictionary<string, UserReportMetric> currentMetrics;

		// Token: 0x040018A0 RID: 6304
		private List<Action> currentSynchronizedActions;

		// Token: 0x040018A1 RID: 6305
		private List<UserReportNamedValue> deviceMetadata;

		// Token: 0x040018A2 RID: 6306
		private CyclicalList<UserReportEvent> events;

		// Token: 0x040018A3 RID: 6307
		private int frameNumber;

		// Token: 0x040018A4 RID: 6308
		private bool isMeasureBoundary;

		// Token: 0x040018A5 RID: 6309
		private int measureFrames;

		// Token: 0x040018A6 RID: 6310
		private CyclicalList<UserReportMeasure> measures;

		// Token: 0x040018A7 RID: 6311
		private CyclicalList<UserReportScreenshot> screenshots;

		// Token: 0x040018A8 RID: 6312
		private int screenshotsSaved;

		// Token: 0x040018A9 RID: 6313
		private int screenshotsTaken;

		// Token: 0x040018AA RID: 6314
		private List<Action> synchronizedActions;

		// Token: 0x040018AB RID: 6315
		private Stopwatch updateStopwatch;
	}
}
