using System;
using Unity.Cloud.UserReporting.Client;
using UnityEngine;

namespace Unity.Cloud.UserReporting.Plugin
{
	// Token: 0x0200035C RID: 860
	public static class UnityUserReporting
	{
		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x000DF49F File Offset: 0x000DD69F
		// (set) Token: 0x060023B2 RID: 9138 RVA: 0x000DF4B2 File Offset: 0x000DD6B2
		public static UserReportingClient CurrentClient
		{
			get
			{
				if (UnityUserReporting.currentClient == null)
				{
					UnityUserReporting.Configure();
				}
				return UnityUserReporting.currentClient;
			}
			private set
			{
				UnityUserReporting.currentClient = value;
			}
		}

		// Token: 0x060023B3 RID: 9139 RVA: 0x000DF4BA File Offset: 0x000DD6BA
		public static void Configure(string endpoint, string projectIdentifier, IUserReportingPlatform platform, UserReportingClientConfiguration configuration)
		{
			UnityUserReporting.CurrentClient = new UserReportingClient(endpoint, projectIdentifier, platform, configuration);
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x000DF4CA File Offset: 0x000DD6CA
		public static void Configure(string endpoint, string projectIdentifier, UserReportingClientConfiguration configuration)
		{
			UnityUserReporting.CurrentClient = new UserReportingClient(endpoint, projectIdentifier, UnityUserReporting.GetPlatform(), configuration);
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x000DF4DE File Offset: 0x000DD6DE
		public static void Configure(string projectIdentifier, UserReportingClientConfiguration configuration)
		{
			UnityUserReporting.Configure("https://userreporting.cloud.unity3d.com", projectIdentifier, UnityUserReporting.GetPlatform(), configuration);
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x000DF4F1 File Offset: 0x000DD6F1
		public static void Configure(string projectIdentifier)
		{
			UnityUserReporting.Configure("https://userreporting.cloud.unity3d.com", projectIdentifier, UnityUserReporting.GetPlatform(), new UserReportingClientConfiguration());
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x000DF508 File Offset: 0x000DD708
		public static void Configure()
		{
			UnityUserReporting.Configure("https://userreporting.cloud.unity3d.com", Application.cloudProjectId, UnityUserReporting.GetPlatform(), new UserReportingClientConfiguration());
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x000DF523 File Offset: 0x000DD723
		public static void Configure(UserReportingClientConfiguration configuration)
		{
			UnityUserReporting.Configure("https://userreporting.cloud.unity3d.com", Application.cloudProjectId, UnityUserReporting.GetPlatform(), configuration);
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x000DF53A File Offset: 0x000DD73A
		public static void Configure(string projectIdentifier, IUserReportingPlatform platform, UserReportingClientConfiguration configuration)
		{
			UnityUserReporting.Configure("https://userreporting.cloud.unity3d.com", projectIdentifier, platform, configuration);
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x000DF549 File Offset: 0x000DD749
		public static void Configure(IUserReportingPlatform platform, UserReportingClientConfiguration configuration)
		{
			UnityUserReporting.Configure("https://userreporting.cloud.unity3d.com", Application.cloudProjectId, platform, configuration);
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000DF55C File Offset: 0x000DD75C
		public static void Configure(IUserReportingPlatform platform)
		{
			UnityUserReporting.Configure("https://userreporting.cloud.unity3d.com", Application.cloudProjectId, platform, new UserReportingClientConfiguration());
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000DF573 File Offset: 0x000DD773
		private static IUserReportingPlatform GetPlatform()
		{
			return new UnityUserReportingPlatform();
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000DF57A File Offset: 0x000DD77A
		public static void Use(UserReportingClient client)
		{
			if (client != null)
			{
				UnityUserReporting.CurrentClient = client;
			}
		}

		// Token: 0x04001849 RID: 6217
		private static UserReportingClient currentClient;
	}
}
