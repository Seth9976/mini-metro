using System;
using Metro;
using UnityEngine.Networking;

// Token: 0x02000316 RID: 790
public class RemoteApi
{
	// Token: 0x06002165 RID: 8549 RVA: 0x000D7D14 File Offset: 0x000D5F14
	public RemoteApi(bool isEnabled)
	{
		if (!isEnabled)
		{
			this.IsEnabled = false;
			this.availability = RemoteApi.Availability.None;
			Debug.Log("RemoteApi: Disabling all calls and running silent.");
			return;
		}
		this.IsEnabled = true;
		this.handshake = RemoteApi.Handshake.SecurePing;
		this.ping = UnityWebRequest.Get("https://" + this.ApiDomain + this.PingRequest);
		this.ping.SendWebRequest();
		this.pingTimer = 0f;
		Debug.Log("RemoteApi: Sending secure ping to {0}.", new object[] { this.ping.url });
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x000D7DC0 File Offset: 0x000D5FC0
	public void Update(float deltaTime)
	{
		if (this.availability == RemoteApi.Availability.Handshaking)
		{
			this.pingTimer += deltaTime;
			if (this.ping != null && this.ping.isDone)
			{
				if (string.IsNullOrEmpty(this.ping.error))
				{
					this.availability = ((this.handshake == RemoteApi.Handshake.SecurePing) ? RemoteApi.Availability.HTTPS : RemoteApi.Availability.HTTP);
					this.handshake = RemoteApi.Handshake.Complete;
					this.apiUrl = ((this.availability == RemoteApi.Availability.HTTPS) ? "https" : "http") + "://" + this.ApiDomain;
					Debug.Log("RemoteApi: Ping response received in {0}s. API url set to {1}.", new object[] { this.pingTimer, this.apiUrl });
				}
				else
				{
					Debug.Log("RemoteApi: Ping response failed in {0}s with error {1}.", new object[]
					{
						this.pingTimer,
						this.ping.error
					});
					this.ping = null;
				}
			}
			if (this.handshake != RemoteApi.Handshake.Complete)
			{
				if (this.pingTimer > RemoteApi.PingTimeout)
				{
					Debug.Log("RemoteApi: Ping timed out.");
					this.ping = null;
				}
				if (this.ping == null)
				{
					if (this.handshake == RemoteApi.Handshake.SecurePing)
					{
						this.ping = UnityWebRequest.Get("http://" + this.ApiDomain + this.PingRequest);
						Debug.Log("RemoteApi: Sending insecure ping to {0}.", new object[] { this.ping.url });
						try
						{
							this.ping.SendWebRequest();
							this.pingTimer = 0f;
							this.handshake = RemoteApi.Handshake.InsecurePing;
							return;
						}
						catch (InvalidOperationException)
						{
							Debug.Log("RemoteApi: Unable to send insecure ping, no API access.");
							this.handshake = RemoteApi.Handshake.Complete;
							this.availability = RemoteApi.Availability.None;
							return;
						}
					}
					this.handshake = RemoteApi.Handshake.Complete;
					this.availability = RemoteApi.Availability.None;
					Debug.Log("RemoteApi: Unable to contact server via HTTPS or HTTP, no API access.");
				}
			}
		}
	}

	// Token: 0x17000850 RID: 2128
	// (get) Token: 0x06002167 RID: 8551 RVA: 0x000D7F94 File Offset: 0x000D6194
	public string Url
	{
		get
		{
			return this.apiUrl;
		}
	}

	// Token: 0x17000851 RID: 2129
	// (get) Token: 0x06002168 RID: 8552 RVA: 0x000D7F9C File Offset: 0x000D619C
	public bool IsHandshakeComplete
	{
		get
		{
			return this.handshake == RemoteApi.Handshake.Complete;
		}
	}

	// Token: 0x17000852 RID: 2130
	// (get) Token: 0x06002169 RID: 8553 RVA: 0x000D7FA7 File Offset: 0x000D61A7
	// (set) Token: 0x0600216A RID: 8554 RVA: 0x000D7FAF File Offset: 0x000D61AF
	public bool IsEnabled { get; private set; }

	// Token: 0x0400165D RID: 5725
	private string ApiDomain = "api.dinopoloclub.com";

	// Token: 0x0400165E RID: 5726
	private string PingRequest = "/1/ping/";

	// Token: 0x0400165F RID: 5727
	private static float PingTimeout = 4f;

	// Token: 0x04001660 RID: 5728
	private RemoteApi.Availability availability;

	// Token: 0x04001661 RID: 5729
	private string apiUrl;

	// Token: 0x04001662 RID: 5730
	private RemoteApi.Handshake handshake;

	// Token: 0x04001663 RID: 5731
	private UnityWebRequest ping;

	// Token: 0x04001664 RID: 5732
	private float pingTimer;

	// Token: 0x02000317 RID: 791
	private enum Availability
	{
		// Token: 0x04001667 RID: 5735
		Handshaking,
		// Token: 0x04001668 RID: 5736
		HTTPS,
		// Token: 0x04001669 RID: 5737
		HTTP,
		// Token: 0x0400166A RID: 5738
		None
	}

	// Token: 0x02000318 RID: 792
	private enum Handshake
	{
		// Token: 0x0400166C RID: 5740
		SecurePing,
		// Token: 0x0400166D RID: 5741
		InsecurePing,
		// Token: 0x0400166E RID: 5742
		Complete
	}
}
