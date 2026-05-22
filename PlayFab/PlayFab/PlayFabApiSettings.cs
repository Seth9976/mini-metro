using System;
using System.Collections.Generic;

namespace PlayFab
{
	// Token: 0x02000027 RID: 39
	public class PlayFabApiSettings
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00012C3E File Offset: 0x00010E3E
		public virtual Dictionary<string, string> RequestGetParams
		{
			get
			{
				return this._requestGetParams;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00012C46 File Offset: 0x00010E46
		// (set) Token: 0x06000358 RID: 856 RVA: 0x00012C4E File Offset: 0x00010E4E
		public virtual string ProductionEnvironmentUrl
		{
			get
			{
				return this._ProductionEnvironmentUrl;
			}
			set
			{
				this._ProductionEnvironmentUrl = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00012C57 File Offset: 0x00010E57
		// (set) Token: 0x0600035A RID: 858 RVA: 0x00012C5F File Offset: 0x00010E5F
		public virtual string TitleId { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00012C68 File Offset: 0x00010E68
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00012C70 File Offset: 0x00010E70
		internal virtual string VerticalName { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00012C79 File Offset: 0x00010E79
		// (set) Token: 0x0600035E RID: 862 RVA: 0x00012C81 File Offset: 0x00010E81
		public virtual bool DisableDeviceInfo { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00012C8A File Offset: 0x00010E8A
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00012C92 File Offset: 0x00010E92
		public virtual bool DisableFocusTimeCollection { get; set; }

		// Token: 0x06000361 RID: 865 RVA: 0x00012C9B File Offset: 0x00010E9B
		public virtual string GetFullUrl(string apiCall, Dictionary<string, string> getParams)
		{
			return PlayFabSettings.GetFullUrl(apiCall, getParams, this);
		}

		// Token: 0x040002FC RID: 764
		private string _ProductionEnvironmentUrl = "playfabapi.com";

		// Token: 0x040002FD RID: 765
		public readonly Dictionary<string, string> _requestGetParams = new Dictionary<string, string> { { "sdk", "UnitySDK-2.154.221107" } };
	}
}
