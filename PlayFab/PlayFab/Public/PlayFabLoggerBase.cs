using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading;
using PlayFab.Internal;
using UnityEngine;

namespace PlayFab.Public
{
	// Token: 0x020001AE RID: 430
	public abstract class PlayFabLoggerBase : IPlayFabLogger
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x00015E20 File Offset: 0x00014020
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x00015E28 File Offset: 0x00014028
		public IPAddress ip { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x00015E31 File Offset: 0x00014031
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x00015E39 File Offset: 0x00014039
		public int port { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00015E42 File Offset: 0x00014042
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x00015E4A File Offset: 0x0001404A
		public string url { get; set; }

		// Token: 0x060005AA RID: 1450 RVA: 0x00015E54 File Offset: 0x00014054
		protected PlayFabLoggerBase()
		{
			string text = new PlayFabDataGatherer().GenerateReport();
			Queue<string> logMessageQueue = this.LogMessageQueue;
			lock (logMessageQueue)
			{
				this.LogMessageQueue.Enqueue(text);
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00015EE0 File Offset: 0x000140E0
		public virtual void OnEnable()
		{
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(this.RegisterLogger());
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00015EF3 File Offset: 0x000140F3
		private IEnumerator RegisterLogger()
		{
			yield return new WaitForEndOfFrame();
			if (!string.IsNullOrEmpty(PlayFabSettings.LoggerHost))
			{
				Application.logMessageReceivedThreaded += this.HandleUnityLog;
			}
			yield break;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00015F02 File Offset: 0x00014102
		public virtual void OnDisable()
		{
			if (!string.IsNullOrEmpty(PlayFabSettings.LoggerHost))
			{
				Application.logMessageReceivedThreaded -= this.HandleUnityLog;
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00015F21 File Offset: 0x00014121
		public virtual void OnDestroy()
		{
			this._isApplicationPlaying = false;
		}

		// Token: 0x060005AF RID: 1455
		protected abstract void BeginUploadLog();

		// Token: 0x060005B0 RID: 1456
		protected abstract void UploadLog(string message);

		// Token: 0x060005B1 RID: 1457
		protected abstract void EndUploadLog();

		// Token: 0x060005B2 RID: 1458 RVA: 0x00015F2C File Offset: 0x0001412C
		private void HandleUnityLog(string message, string stacktrace, LogType type)
		{
			if (!PlayFabSettings.EnableRealTimeLogging)
			{
				return;
			}
			PlayFabLoggerBase.Sb.Length = 0;
			if (type == LogType.Log || type == LogType.Warning)
			{
				PlayFabLoggerBase.Sb.Append(type).Append(": ").Append(message);
				message = PlayFabLoggerBase.Sb.ToString();
				Queue<string> queue = this.LogMessageQueue;
				lock (queue)
				{
					this.LogMessageQueue.Enqueue(message);
					goto IL_00EB;
				}
			}
			if (type == LogType.Error || type == LogType.Exception)
			{
				PlayFabLoggerBase.Sb.Append(type).Append(": ").Append(message)
					.Append("\n")
					.Append(stacktrace)
					.Append(StackTraceUtility.ExtractStackTrace());
				message = PlayFabLoggerBase.Sb.ToString();
				Queue<string> queue = this.LogMessageQueue;
				lock (queue)
				{
					this.LogMessageQueue.Enqueue(message);
				}
			}
			IL_00EB:
			this.ActivateThreadWorker();
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00016048 File Offset: 0x00014248
		private void ActivateThreadWorker()
		{
			object threadLock = this._threadLock;
			lock (threadLock)
			{
				if (this._writeLogThread == null)
				{
					this._writeLogThread = new Thread(new ThreadStart(this.WriteLogThreadWorker));
					this._writeLogThread.Start();
				}
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x000160B0 File Offset: 0x000142B0
		private void WriteLogThreadWorker()
		{
			try
			{
				object obj = this._threadLock;
				lock (obj)
				{
					this._threadKillTime = DateTime.UtcNow + PlayFabLoggerBase._threadKillTimeout;
				}
				Queue<string> queue = new Queue<string>();
				bool flag2;
				do
				{
					Queue<string> logMessageQueue = this.LogMessageQueue;
					lock (logMessageQueue)
					{
						this._pendingLogsCount = this.LogMessageQueue.Count;
						while (this.LogMessageQueue.Count > 0)
						{
							queue.Enqueue(this.LogMessageQueue.Dequeue());
						}
					}
					this.BeginUploadLog();
					while (queue.Count > 0)
					{
						this.UploadLog(queue.Dequeue());
					}
					this.EndUploadLog();
					obj = this._threadLock;
					lock (obj)
					{
						DateTime utcNow = DateTime.UtcNow;
						if (this._pendingLogsCount > 0 && this._isApplicationPlaying)
						{
							this._threadKillTime = utcNow + PlayFabLoggerBase._threadKillTimeout;
						}
						flag2 = utcNow <= this._threadKillTime;
						if (!flag2)
						{
							this._writeLogThread = null;
						}
					}
					Thread.Sleep(10000);
				}
				while (flag2);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				this._writeLogThread = null;
			}
		}

		// Token: 0x040008CD RID: 2253
		private static readonly StringBuilder Sb = new StringBuilder();

		// Token: 0x040008CE RID: 2254
		private readonly Queue<string> LogMessageQueue = new Queue<string>();

		// Token: 0x040008CF RID: 2255
		private const int LOG_CACHE_INTERVAL_MS = 10000;

		// Token: 0x040008D0 RID: 2256
		private Thread _writeLogThread;

		// Token: 0x040008D1 RID: 2257
		private readonly object _threadLock = new object();

		// Token: 0x040008D2 RID: 2258
		private static readonly TimeSpan _threadKillTimeout = TimeSpan.FromSeconds(60.0);

		// Token: 0x040008D3 RID: 2259
		private DateTime _threadKillTime = DateTime.UtcNow + PlayFabLoggerBase._threadKillTimeout;

		// Token: 0x040008D4 RID: 2260
		private bool _isApplicationPlaying = true;

		// Token: 0x040008D5 RID: 2261
		private int _pendingLogsCount;
	}
}
