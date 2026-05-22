using System;
using Metro;
using UnityEngine;

// Token: 0x0200033B RID: 827
public class WebPlayer : MonoBehaviour
{
	// Token: 0x060022C6 RID: 8902 RVA: 0x000DD835 File Offset: 0x000DBA35
	public void Start()
	{
		WebPlayer.instance = this;
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x000DD840 File Offset: 0x000DBA40
	public void ReceiveURL(string hostUrl)
	{
		this.hostUrl = hostUrl.ToLower();
		this.domain = new Uri(this.hostUrl).Host;
		global::Metro.Debug.Log("WebPlayer: Hosted at URL {0}. Is domain '{1}' local? {2}.", new object[] { this.hostUrl, this.domain, this.IsLocal });
	}

	// Token: 0x170008C2 RID: 2242
	// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000DD89F File Offset: 0x000DBA9F
	public bool IsLocal
	{
		get
		{
			return this.domain != null && this.domain.EndsWith("dinopoloclub.com");
		}
	}

	// Token: 0x170008C3 RID: 2243
	// (get) Token: 0x060022C9 RID: 8905 RVA: 0x000DD8BB File Offset: 0x000DBABB
	public static WebPlayer Instance
	{
		get
		{
			return WebPlayer.instance;
		}
	}

	// Token: 0x040017BC RID: 6076
	private string hostUrl;

	// Token: 0x040017BD RID: 6077
	private string domain;

	// Token: 0x040017BE RID: 6078
	private static WebPlayer instance;
}
