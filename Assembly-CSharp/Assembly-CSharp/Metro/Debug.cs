using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using AOT;
using JetBrains.Annotations;
using UnityEngine;

namespace Metro
{
	// Token: 0x020003EA RID: 1002
	public static class Debug
	{
		// Token: 0x0600292F RID: 10543 RVA: 0x00004B87 File Offset: 0x00002D87
		public static void Awake()
		{
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002930 RID: 10544 RVA: 0x0002987E File Offset: 0x00027A7E
		public static string RemoteId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x000FBF69 File Offset: 0x000FA169
		public static void Assert(bool condition)
		{
			if (!condition)
			{
				Debug.LogWarning("Assertion failed!", Array.Empty<object>());
				Debug.LogWarning(Environment.StackTrace, Array.Empty<object>());
			}
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x000FBF8C File Offset: 0x000FA18C
		[StringFormatMethod("message")]
		public static void Assert(bool condition, string message, params object[] args)
		{
			if (!condition)
			{
				Debug.Log(message, args);
				Debug.Log(Environment.StackTrace);
			}
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x000FBFA2 File Offset: 0x000FA1A2
		[MonoPInvokeCallback(typeof(Action<string>))]
		public static void Log(string message)
		{
			Debug.Log("{0}", new object[] { message });
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x000FBFB8 File Offset: 0x000FA1B8
		[StringFormatMethod("message")]
		public static void Log(string message, params object[] args)
		{
			Debug.WriteLog(Debug.LogType.Generic, message, args);
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x000FBFC2 File Offset: 0x000FA1C2
		[Conditional("LOG_VERBOSE")]
		[StringFormatMethod("message")]
		public static void Log(Debug.LogType type, string message, params object[] args)
		{
			Debug.WriteLog(type, message, args);
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x000FBFCC File Offset: 0x000FA1CC
		[StringFormatMethod("message")]
		private static void WriteLog(Debug.LogType type, string message, params object[] args)
		{
			try
			{
				if (type == Debug.LogType.Generic)
				{
					Debug.Log(string.Format(message, args));
				}
			}
			catch (Exception ex)
			{
				Debug.Log(string.Format("Unable to log message! {0}", ex.ToString()));
			}
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x000FC014 File Offset: 0x000FA214
		[StringFormatMethod("message")]
		public static void LogWarning(string message, params object[] args)
		{
			Debug.LogWarning(string.Format(message, args));
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x00004B87 File Offset: 0x00002D87
		[Conditional("LOG_VERBOSE")]
		public static void StartLogBlock(Debug.LogType type)
		{
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x00004B87 File Offset: 0x00002D87
		[Conditional("LOG_VERBOSE")]
		[StringFormatMethod("message")]
		public static void StartLogBlock(Debug.LogType type, string message, params object[] args)
		{
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x00004B87 File Offset: 0x00002D87
		[Conditional("LOG_VERBOSE")]
		public static void EndLogBlock(Debug.LogType type)
		{
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x00004B87 File Offset: 0x00002D87
		[Conditional("LOG_VERBOSE")]
		public static void FlushLogs()
		{
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x000FC024 File Offset: 0x000FA224
		private static void WriteRemoteLog(string condition, string stackTrace, global::UnityEngine.LogType type)
		{
			if (Debug.logMessages == null)
			{
				Debug.logMessages = new List<string>();
			}
			Debug.logMessages.Add(string.Format("[{0:F4}] {1} {2}\n{3}", new object[]
			{
				Time.realtimeSinceStartup,
				type,
				condition,
				stackTrace
			}));
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x000FC07C File Offset: 0x000FA27C
		[Conditional("LOG_REMOTE")]
		public static void SendRemoteLog()
		{
			if (Debug.logMessages != null && Debug.logMessages.Count > 0)
			{
				Diagnostics.Report report = new Diagnostics.Report();
				report.Motive = "log";
				report.SetMetadata("session_id", Debug.RemoteId, false);
				report.AttachFile("log.txt", Encoding.UTF8.GetBytes(string.Join("\n", Debug.logMessages)));
				report.Upload();
			}
		}

		// Token: 0x04001C48 RID: 7240
		private static List<string> logMessages;

		// Token: 0x020003EB RID: 1003
		public enum LogType
		{
			// Token: 0x04001C4A RID: 7242
			Generic,
			// Token: 0x04001C4B RID: 7243
			Audio,
			// Token: 0x04001C4C RID: 7244
			Train,
			// Token: 0x04001C4D RID: 7245
			Line
		}

		// Token: 0x020003EC RID: 1004
		public class AuditTrail
		{
			// Token: 0x170009F2 RID: 2546
			// (get) Token: 0x0600293E RID: 10558 RVA: 0x000FC0E8 File Offset: 0x000FA2E8
			// (set) Token: 0x0600293F RID: 10559 RVA: 0x000FC0F0 File Offset: 0x000FA2F0
			public bool IsRecordingEvents { get; set; }

			// Token: 0x06002940 RID: 10560 RVA: 0x000FC0F9 File Offset: 0x000FA2F9
			public void RecordEvent(string name, Debug.AuditTrail.PopulateMetadata populateMetadata = null)
			{
				if (!this.IsRecordingEvents)
				{
					return;
				}
				this.CreateEvent(name, populateMetadata);
			}

			// Token: 0x06002941 RID: 10561 RVA: 0x000FC110 File Offset: 0x000FA310
			public Debug.AuditTrail.EventBlock OpenEvent(string name, Debug.AuditTrail.PopulateMetadata populateMetadata = null)
			{
				if (!this.IsRecordingEvents)
				{
					return this._emptyEventBlock;
				}
				Debug.AuditTrailEvent auditTrailEvent = this.CreateEvent(name, populateMetadata);
				this._openEvents.Push(auditTrailEvent);
				return new Debug.AuditTrail.EventBlock(this, auditTrailEvent);
			}

			// Token: 0x06002942 RID: 10562 RVA: 0x000FC148 File Offset: 0x000FA348
			public string ToJson()
			{
				List<object> list = new List<object>();
				foreach (Debug.AuditTrailEvent auditTrailEvent in this._rootEvents)
				{
					list.Add(auditTrailEvent.ToJson());
				}
				return Json.Serialize(list);
			}

			// Token: 0x06002943 RID: 10563 RVA: 0x000FC1AC File Offset: 0x000FA3AC
			private Debug.AuditTrailEvent CreateEvent(string name, Debug.AuditTrail.PopulateMetadata populateMetadata)
			{
				Debug.AuditTrailEvent auditTrailEvent = new Debug.AuditTrailEvent(name, populateMetadata);
				if (this._openEvents.Count > 0)
				{
					this._openEvents.Peek().AddChild(auditTrailEvent);
				}
				else
				{
					this._rootEvents.Add(auditTrailEvent);
				}
				this._allEvents.Add(auditTrailEvent);
				return auditTrailEvent;
			}

			// Token: 0x04001C4F RID: 7247
			private Stack<Debug.AuditTrailEvent> _openEvents = new Stack<Debug.AuditTrailEvent>();

			// Token: 0x04001C50 RID: 7248
			private List<Debug.AuditTrailEvent> _rootEvents = new List<Debug.AuditTrailEvent>();

			// Token: 0x04001C51 RID: 7249
			private List<Debug.AuditTrailEvent> _allEvents = new List<Debug.AuditTrailEvent>();

			// Token: 0x04001C52 RID: 7250
			private Debug.AuditTrail.EventBlock _emptyEventBlock = new Debug.AuditTrail.EventBlock();

			// Token: 0x020003ED RID: 1005
			// (Invoke) Token: 0x06002946 RID: 10566
			public delegate void PopulateMetadata(Dictionary<string, string> metadata);

			// Token: 0x020003EE RID: 1006
			public class EventBlock : IDisposable
			{
				// Token: 0x06002949 RID: 10569 RVA: 0x000FC22F File Offset: 0x000FA42F
				public EventBlock(Debug.AuditTrail auditTrail, Debug.AuditTrailEvent openEvent)
				{
					this._auditTrail = auditTrail;
					this._openEvent = openEvent;
				}

				// Token: 0x0600294A RID: 10570 RVA: 0x000FC245 File Offset: 0x000FA445
				public EventBlock()
				{
					this._auditTrail = null;
					this._openEvent = null;
					this._hasClosed = true;
				}

				// Token: 0x0600294B RID: 10571 RVA: 0x000FC264 File Offset: 0x000FA464
				public void Close()
				{
					if (!this._hasClosed)
					{
						this._hasClosed = true;
						if (this._auditTrail._openEvents.Count > 0 && this._auditTrail._openEvents.Peek() == this._openEvent)
						{
							this._auditTrail._openEvents.Pop();
						}
					}
				}

				// Token: 0x0600294C RID: 10572 RVA: 0x000FC2BC File Offset: 0x000FA4BC
				public void Dispose()
				{
					this.Close();
				}

				// Token: 0x04001C53 RID: 7251
				private readonly Debug.AuditTrail _auditTrail;

				// Token: 0x04001C54 RID: 7252
				private readonly Debug.AuditTrailEvent _openEvent;

				// Token: 0x04001C55 RID: 7253
				private bool _hasClosed;
			}
		}

		// Token: 0x020003EF RID: 1007
		public class AuditTrailEvent
		{
			// Token: 0x170009F3 RID: 2547
			// (get) Token: 0x0600294D RID: 10573 RVA: 0x000FC2C4 File Offset: 0x000FA4C4
			public int Id { get; }

			// Token: 0x170009F4 RID: 2548
			// (get) Token: 0x0600294E RID: 10574 RVA: 0x000FC2CC File Offset: 0x000FA4CC
			public DateTime Timestamp { get; }

			// Token: 0x170009F5 RID: 2549
			// (get) Token: 0x0600294F RID: 10575 RVA: 0x000FC2D4 File Offset: 0x000FA4D4
			public string Name { get; }

			// Token: 0x170009F6 RID: 2550
			// (get) Token: 0x06002950 RID: 10576 RVA: 0x000FC2DC File Offset: 0x000FA4DC
			public IReadOnlyDictionary<string, string> Metadata
			{
				get
				{
					return this._metadata;
				}
			}

			// Token: 0x170009F7 RID: 2551
			// (get) Token: 0x06002951 RID: 10577 RVA: 0x000FC2E4 File Offset: 0x000FA4E4
			// (set) Token: 0x06002952 RID: 10578 RVA: 0x000FC2EC File Offset: 0x000FA4EC
			public Debug.AuditTrailEvent Parent { get; private set; }

			// Token: 0x170009F8 RID: 2552
			// (get) Token: 0x06002953 RID: 10579 RVA: 0x000FC2F5 File Offset: 0x000FA4F5
			public IReadOnlyList<Debug.AuditTrailEvent> Children
			{
				get
				{
					return this._children;
				}
			}

			// Token: 0x06002954 RID: 10580 RVA: 0x000FC300 File Offset: 0x000FA500
			public AuditTrailEvent(string name, Debug.AuditTrail.PopulateMetadata populateMetadata)
			{
				this.Id = Debug.AuditTrailEvent.NextId;
				Debug.AuditTrailEvent.NextId++;
				this.Timestamp = DateTime.Now;
				this.Name = name;
				if (populateMetadata != null)
				{
					populateMetadata(this._metadata);
				}
			}

			// Token: 0x06002955 RID: 10581 RVA: 0x000FC361 File Offset: 0x000FA561
			public void AddChild(Debug.AuditTrailEvent childEvent)
			{
				childEvent.Parent = this;
				this._children.Add(childEvent);
			}

			// Token: 0x06002956 RID: 10582 RVA: 0x000FC378 File Offset: 0x000FA578
			public object ToJson()
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["name"] = this.Name;
				dictionary["timestamp"] = this.Timestamp.ToString(DateTimeFormatInfo.InvariantInfo);
				if (this._metadata.Count > 0)
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary["metadata"] = dictionary2;
					foreach (KeyValuePair<string, string> keyValuePair in this._metadata)
					{
						dictionary2[keyValuePair.Key] = keyValuePair.Value;
					}
				}
				if (this._children.Count > 0)
				{
					List<object> list = new List<object>();
					dictionary["children"] = list;
					foreach (Debug.AuditTrailEvent auditTrailEvent in this._children)
					{
						list.Add(auditTrailEvent.ToJson());
					}
				}
				return dictionary;
			}

			// Token: 0x04001C5A RID: 7258
			private readonly Dictionary<string, string> _metadata = new Dictionary<string, string>();

			// Token: 0x04001C5B RID: 7259
			private readonly List<Debug.AuditTrailEvent> _children = new List<Debug.AuditTrailEvent>();

			// Token: 0x04001C5C RID: 7260
			private static int NextId = 1;
		}

		// Token: 0x020003F0 RID: 1008
		public class StorageAuditTrail : Debug.AuditTrail
		{
			// Token: 0x170009F9 RID: 2553
			// (get) Token: 0x06002958 RID: 10584 RVA: 0x000FC4A4 File Offset: 0x000FA6A4
			public static Debug.StorageAuditTrail Instance
			{
				get
				{
					if (Debug.StorageAuditTrail._instance == null)
					{
						Debug.StorageAuditTrail._instance = new Debug.StorageAuditTrail();
					}
					return Debug.StorageAuditTrail._instance;
				}
			}

			// Token: 0x04001C5D RID: 7261
			private static Debug.StorageAuditTrail _instance;
		}
	}
}
