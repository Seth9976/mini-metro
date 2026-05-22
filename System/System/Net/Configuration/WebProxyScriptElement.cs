using System;
using System.Configuration;
using Unity;

namespace System.Net.Configuration
{
	/// <summary>Represents information used to configure Web proxy scripts. This class cannot be inherited.</summary>
	// Token: 0x020005AC RID: 1452
	public sealed class WebProxyScriptElement : ConfigurationElement
	{
		// Token: 0x060026BE RID: 9918 RVA: 0x00099480 File Offset: 0x00097680
		static WebProxyScriptElement()
		{
			WebProxyScriptElement.properties.Add(WebProxyScriptElement.downloadTimeoutProp);
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x0000306C File Offset: 0x0000126C
		protected override void PostDeserialize()
		{
		}

		/// <summary>Gets or sets the Web proxy script download timeout using the format hours:minutes:seconds.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> object that contains the timeout value. The default download timeout is one minute.</returns>
		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x000994CD File Offset: 0x000976CD
		// (set) Token: 0x060026C1 RID: 9921 RVA: 0x000994DF File Offset: 0x000976DF
		[ConfigurationProperty("downloadTimeout", DefaultValue = "00:02:00")]
		public TimeSpan DownloadTimeout
		{
			get
			{
				return (TimeSpan)base[WebProxyScriptElement.downloadTimeoutProp];
			}
			set
			{
				base[WebProxyScriptElement.downloadTimeoutProp] = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x060026C2 RID: 9922 RVA: 0x000994F2 File Offset: 0x000976F2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebProxyScriptElement.properties;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x000994FC File Offset: 0x000976FC
		// (set) Token: 0x060026C5 RID: 9925 RVA: 0x00021D6C File Offset: 0x0001FF6C
		public int AutoConfigUrlRetryInterval
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x040018E7 RID: 6375
		private static ConfigurationProperty downloadTimeoutProp = new ConfigurationProperty("downloadTimeout", typeof(TimeSpan), new TimeSpan(0, 0, 2, 0));

		// Token: 0x040018E8 RID: 6376
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
