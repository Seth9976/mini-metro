using System;
using System.Net;

namespace PlayFab.Public
{
	// Token: 0x020001AD RID: 429
	public interface IPlayFabLogger
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600059B RID: 1435
		// (set) Token: 0x0600059C RID: 1436
		IPAddress ip { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600059D RID: 1437
		// (set) Token: 0x0600059E RID: 1438
		int port { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600059F RID: 1439
		// (set) Token: 0x060005A0 RID: 1440
		string url { get; set; }

		// Token: 0x060005A1 RID: 1441
		void OnEnable();

		// Token: 0x060005A2 RID: 1442
		void OnDisable();

		// Token: 0x060005A3 RID: 1443
		void OnDestroy();
	}
}
