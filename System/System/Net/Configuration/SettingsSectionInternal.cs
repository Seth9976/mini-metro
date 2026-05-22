using System;
using System.Configuration;
using System.Net.Security;
using System.Net.Sockets;

namespace System.Net.Configuration
{
	// Token: 0x02000589 RID: 1417
	internal sealed class SettingsSectionInternal
	{
		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x000974A4 File Offset: 0x000956A4
		internal static SettingsSectionInternal Section
		{
			get
			{
				return SettingsSectionInternal.instance;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x000974AB File Offset: 0x000956AB
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x000974B3 File Offset: 0x000956B3
		internal bool UseNagleAlgorithm { get; set; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x000974BC File Offset: 0x000956BC
		// (set) Token: 0x060025AA RID: 9642 RVA: 0x000974C4 File Offset: 0x000956C4
		internal bool Expect100Continue { get; set; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x000974CD File Offset: 0x000956CD
		// (set) Token: 0x060025AC RID: 9644 RVA: 0x000974D5 File Offset: 0x000956D5
		internal bool CheckCertificateName { get; private set; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x000974DE File Offset: 0x000956DE
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x000974E6 File Offset: 0x000956E6
		internal int DnsRefreshTimeout { get; set; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x000974EF File Offset: 0x000956EF
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x000974F7 File Offset: 0x000956F7
		internal bool EnableDnsRoundRobin { get; set; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00097500 File Offset: 0x00095700
		// (set) Token: 0x060025B2 RID: 9650 RVA: 0x00097508 File Offset: 0x00095708
		internal bool CheckCertificateRevocationList { get; set; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x00097511 File Offset: 0x00095711
		// (set) Token: 0x060025B4 RID: 9652 RVA: 0x00097519 File Offset: 0x00095719
		internal EncryptionPolicy EncryptionPolicy { get; private set; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x00097524 File Offset: 0x00095724
		internal bool Ipv6Enabled
		{
			get
			{
				try
				{
					SettingsSection settingsSection = (SettingsSection)ConfigurationManager.GetSection("system.net/settings");
					if (settingsSection != null)
					{
						return settingsSection.Ipv6.Enabled;
					}
				}
				catch
				{
				}
				return true;
			}
		}

		// Token: 0x0400188A RID: 6282
		private static readonly SettingsSectionInternal instance = new SettingsSectionInternal();

		// Token: 0x0400188B RID: 6283
		internal UnicodeEncodingConformance WebUtilityUnicodeEncodingConformance;

		// Token: 0x0400188C RID: 6284
		internal UnicodeDecodingConformance WebUtilityUnicodeDecodingConformance;

		// Token: 0x0400188D RID: 6285
		internal readonly bool HttpListenerUnescapeRequestUrl = true;

		// Token: 0x0400188E RID: 6286
		internal readonly IPProtectionLevel IPProtectionLevel = IPProtectionLevel.Unspecified;
	}
}
