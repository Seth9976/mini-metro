using System;

namespace PlayFab
{
	// Token: 0x02000028 RID: 40
	internal class PlayFabSettingsRedirect : PlayFabApiSettings
	{
		// Token: 0x06000363 RID: 867 RVA: 0x00012CD3 File Offset: 0x00010ED3
		public PlayFabSettingsRedirect(Func<PlayFabSharedSettings> getSO)
		{
			this.GetSO = getSO;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00012CE4 File Offset: 0x00010EE4
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00012D14 File Offset: 0x00010F14
		public override string ProductionEnvironmentUrl
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.ProductionEnvironmentUrl;
				}
				return base.ProductionEnvironmentUrl;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.ProductionEnvironmentUrl = value;
				}
				base.ProductionEnvironmentUrl = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00012D44 File Offset: 0x00010F44
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00012D74 File Offset: 0x00010F74
		internal override string VerticalName
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.VerticalName;
				}
				return base.VerticalName;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.VerticalName = value;
				}
				base.VerticalName = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00012DA4 File Offset: 0x00010FA4
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00012DD4 File Offset: 0x00010FD4
		public override string TitleId
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.TitleId;
				}
				return base.TitleId;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.TitleId = value;
				}
				base.TitleId = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00012E04 File Offset: 0x00011004
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00012E34 File Offset: 0x00011034
		public override bool DisableDeviceInfo
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.DisableDeviceInfo;
				}
				return base.DisableDeviceInfo;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.DisableDeviceInfo = value;
				}
				base.DisableDeviceInfo = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00012E64 File Offset: 0x00011064
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00012E94 File Offset: 0x00011094
		public override bool DisableFocusTimeCollection
		{
			get
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (!(playFabSharedSettings == null))
				{
					return playFabSharedSettings.DisableFocusTimeCollection;
				}
				return base.DisableFocusTimeCollection;
			}
			set
			{
				PlayFabSharedSettings playFabSharedSettings = this.GetSO();
				if (playFabSharedSettings != null)
				{
					playFabSharedSettings.DisableFocusTimeCollection = value;
				}
				base.DisableFocusTimeCollection = value;
			}
		}

		// Token: 0x04000302 RID: 770
		private readonly Func<PlayFabSharedSettings> GetSO;
	}
}
