using System;
using System.Collections.Generic;
using PlayFab.EventsModels;
using UnityEngine;

namespace PlayFab.Public
{
	// Token: 0x020001AC RID: 428
	public class ScreenTimeTracker : IScreenTimeTracker
	{
		// Token: 0x06000590 RID: 1424 RVA: 0x00015A84 File Offset: 0x00013C84
		public ScreenTimeTracker()
		{
			this.eventApi = new PlayFabEventsInstanceAPI(PlayFabSettings.staticPlayer);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00015AE5 File Offset: 0x00013CE5
		private void EnsureSingleGameSessionId()
		{
			if (this.gameSessionID == Guid.Empty)
			{
				this.gameSessionID = Guid.NewGuid();
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00015B04 File Offset: 0x00013D04
		public void ClientSessionStart(string entityId, string entityType, string playFabUserId)
		{
			this.EnsureSingleGameSessionId();
			this.entityKey.Id = entityId;
			this.entityKey.Type = entityType;
			EventContents eventContents = new EventContents();
			eventContents.Name = "client_session_start";
			eventContents.EventNamespace = "com.playfab.events.sessions";
			eventContents.Entity = this.entityKey;
			eventContents.OriginalTimestamp = new DateTime?(DateTime.UtcNow);
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "UserID", playFabUserId },
				{
					"DeviceType",
					SystemInfo.deviceType
				},
				{
					"DeviceModel",
					SystemInfo.deviceModel
				},
				{
					"OS",
					SystemInfo.operatingSystem
				},
				{ "ClientSessionID", this.gameSessionID }
			};
			eventContents.Payload = dictionary;
			this.eventsRequests.Enqueue(eventContents);
			this.OnApplicationFocus(true);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00015BE0 File Offset: 0x00013DE0
		public void OnApplicationFocus(bool isFocused)
		{
			this.EnsureSingleGameSessionId();
			EventContents eventContents = new EventContents();
			DateTime utcNow = DateTime.UtcNow;
			eventContents.Name = "client_focus_change";
			eventContents.EventNamespace = "com.playfab.events.sessions";
			eventContents.Entity = this.entityKey;
			double num = 0.0;
			if (this.initialFocus)
			{
				this.focusId = Guid.NewGuid();
			}
			if (isFocused)
			{
				this.focusOnDateTime = utcNow;
				this.focusId = Guid.NewGuid();
				if (!this.initialFocus)
				{
					num = (utcNow - this.focusOffDateTime).TotalSeconds;
					if (num < 0.0)
					{
						num = 0.0;
					}
				}
			}
			else
			{
				num = (utcNow - this.focusOnDateTime).TotalSeconds;
				if (num < 0.0)
				{
					num = 0.0;
				}
				this.focusOffDateTime = utcNow;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "FocusID", this.focusId },
				{ "FocusState", isFocused },
				{ "FocusStateDuration", num },
				{ "EventTimestamp", utcNow },
				{ "ClientSessionID", this.gameSessionID }
			};
			eventContents.OriginalTimestamp = new DateTime?(utcNow);
			eventContents.Payload = dictionary;
			this.eventsRequests.Enqueue(eventContents);
			this.initialFocus = false;
			if (!isFocused)
			{
				this.Send();
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00015D50 File Offset: 0x00013F50
		public void Send()
		{
			if (PlayFabSettings.staticPlayer.IsClientLoggedIn() && !this.isSending)
			{
				this.isSending = true;
				WriteEventsRequest writeEventsRequest = new WriteEventsRequest();
				writeEventsRequest.Events = new List<EventContents>();
				while (this.eventsRequests.Count > 0 && writeEventsRequest.Events.Count < 10)
				{
					EventContents eventContents = this.eventsRequests.Dequeue();
					writeEventsRequest.Events.Add(eventContents);
				}
				if (writeEventsRequest.Events.Count > 0)
				{
					this.eventApi.WriteEvents(writeEventsRequest, new Action<WriteEventsResponse>(this.EventSentSuccessfulCallback), new Action<PlayFabError>(this.EventSentErrorCallback), null, null);
				}
				this.isSending = false;
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00002103 File Offset: 0x00000303
		private void EventSentSuccessfulCallback(WriteEventsResponse response)
		{
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00015E01 File Offset: 0x00014001
		private void EventSentErrorCallback(PlayFabError response)
		{
			Debug.LogWarning("Failed to send session data. Error: " + response.GenerateErrorReport());
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00002103 File Offset: 0x00000303
		public void OnEnable()
		{
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00002103 File Offset: 0x00000303
		public void OnDisable()
		{
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00002103 File Offset: 0x00000303
		public void OnDestroy()
		{
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00015E18 File Offset: 0x00014018
		public void OnApplicationQuit()
		{
			this.Send();
		}

		// Token: 0x040008C2 RID: 2242
		private Guid focusId;

		// Token: 0x040008C3 RID: 2243
		private Guid gameSessionID = Guid.NewGuid();

		// Token: 0x040008C4 RID: 2244
		private bool initialFocus = true;

		// Token: 0x040008C5 RID: 2245
		private bool isSending;

		// Token: 0x040008C6 RID: 2246
		private DateTime focusOffDateTime = DateTime.UtcNow;

		// Token: 0x040008C7 RID: 2247
		private DateTime focusOnDateTime = DateTime.UtcNow;

		// Token: 0x040008C8 RID: 2248
		private Queue<EventContents> eventsRequests = new Queue<EventContents>();

		// Token: 0x040008C9 RID: 2249
		private EntityKey entityKey = new EntityKey();

		// Token: 0x040008CA RID: 2250
		private const string eventNamespace = "com.playfab.events.sessions";

		// Token: 0x040008CB RID: 2251
		private const int maxBatchSizeInEvents = 10;

		// Token: 0x040008CC RID: 2252
		private PlayFabEventsInstanceAPI eventApi;
	}
}
