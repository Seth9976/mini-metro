using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Identifies the configuration settings for Web proxy server. This class cannot be inherited.</summary>
	// Token: 0x020005A1 RID: 1441
	public sealed class ProxyElement : ConfigurationElement
	{
		// Token: 0x06002659 RID: 9817 RVA: 0x00098A78 File Offset: 0x00096C78
		static ProxyElement()
		{
			ProxyElement.properties.Add(ProxyElement.autoDetectProp);
			ProxyElement.properties.Add(ProxyElement.bypassOnLocalProp);
			ProxyElement.properties.Add(ProxyElement.proxyAddressProp);
			ProxyElement.properties.Add(ProxyElement.scriptLocationProp);
			ProxyElement.properties.Add(ProxyElement.useSystemDefaultProp);
		}

		/// <summary>Gets or sets an <see cref="T:System.Net.Configuration.ProxyElement.AutoDetectValues" /> value that controls whether the Web proxy is automatically detected.</summary>
		/// <returns>
		///   <see cref="F:System.Net.Configuration.ProxyElement.AutoDetectValues.True" /> if the <see cref="T:System.Net.WebProxy" /> is automatically detected; <see cref="F:System.Net.Configuration.ProxyElement.AutoDetectValues.False" /> if the <see cref="T:System.Net.WebProxy" /> is not automatically detected; or <see cref="F:System.Net.Configuration.ProxyElement.AutoDetectValues.Unspecified" />.</returns>
		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600265B RID: 9819 RVA: 0x00098B6B File Offset: 0x00096D6B
		// (set) Token: 0x0600265C RID: 9820 RVA: 0x00098B7D File Offset: 0x00096D7D
		[ConfigurationProperty("autoDetect", DefaultValue = "Unspecified")]
		public ProxyElement.AutoDetectValues AutoDetect
		{
			get
			{
				return (ProxyElement.AutoDetectValues)base[ProxyElement.autoDetectProp];
			}
			set
			{
				base[ProxyElement.autoDetectProp] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether local resources are retrieved by using a Web proxy server.</summary>
		/// <returns>A <see cref="T:System.Net.Configuration.ProxyElement.BypassOnLocalValues" />.Avalue that indicates whether local resources are retrieved by using a Web proxy server.</returns>
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x00098B90 File Offset: 0x00096D90
		// (set) Token: 0x0600265E RID: 9822 RVA: 0x00098BA2 File Offset: 0x00096DA2
		[ConfigurationProperty("bypassonlocal", DefaultValue = "Unspecified")]
		public ProxyElement.BypassOnLocalValues BypassOnLocal
		{
			get
			{
				return (ProxyElement.BypassOnLocalValues)base[ProxyElement.bypassOnLocalProp];
			}
			set
			{
				base[ProxyElement.bypassOnLocalProp] = value;
			}
		}

		/// <summary>Gets or sets the URI that identifies the Web proxy server to use.</summary>
		/// <returns>A <see cref="T:System.String" /> containing a URI.</returns>
		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x00098BB5 File Offset: 0x00096DB5
		// (set) Token: 0x06002660 RID: 9824 RVA: 0x00098BC7 File Offset: 0x00096DC7
		[ConfigurationProperty("proxyaddress")]
		public Uri ProxyAddress
		{
			get
			{
				return (Uri)base[ProxyElement.proxyAddressProp];
			}
			set
			{
				base[ProxyElement.proxyAddressProp] = value;
			}
		}

		/// <summary>Gets or sets an <see cref="T:System.Uri" /> value that specifies the location of the automatic proxy detection script.</summary>
		/// <returns>A <see cref="T:System.Uri" /> specifying the location of the automatic proxy detection script.</returns>
		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x00098BD5 File Offset: 0x00096DD5
		// (set) Token: 0x06002662 RID: 9826 RVA: 0x00098BE7 File Offset: 0x00096DE7
		[ConfigurationProperty("scriptLocation")]
		public Uri ScriptLocation
		{
			get
			{
				return (Uri)base[ProxyElement.scriptLocationProp];
			}
			set
			{
				base[ProxyElement.scriptLocationProp] = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that controls whether the Internet Explorer Web proxy settings are used.</summary>
		/// <returns>true if the Internet Explorer LAN settings are used to detect and configure the default <see cref="T:System.Net.WebProxy" /> used for requests; otherwise, false.</returns>
		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002663 RID: 9827 RVA: 0x00098BF5 File Offset: 0x00096DF5
		// (set) Token: 0x06002664 RID: 9828 RVA: 0x00098C07 File Offset: 0x00096E07
		[ConfigurationProperty("usesystemdefault", DefaultValue = "Unspecified")]
		public ProxyElement.UseSystemDefaultValues UseSystemDefault
		{
			get
			{
				return (ProxyElement.UseSystemDefaultValues)base[ProxyElement.useSystemDefaultProp];
			}
			set
			{
				base[ProxyElement.useSystemDefaultProp] = value;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x00098C1A File Offset: 0x00096E1A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProxyElement.properties;
			}
		}

		// Token: 0x040018BB RID: 6331
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040018BC RID: 6332
		private static ConfigurationProperty autoDetectProp = new ConfigurationProperty("autoDetect", typeof(ProxyElement.AutoDetectValues), ProxyElement.AutoDetectValues.Unspecified);

		// Token: 0x040018BD RID: 6333
		private static ConfigurationProperty bypassOnLocalProp = new ConfigurationProperty("bypassonlocal", typeof(ProxyElement.BypassOnLocalValues), ProxyElement.BypassOnLocalValues.Unspecified);

		// Token: 0x040018BE RID: 6334
		private static ConfigurationProperty proxyAddressProp = new ConfigurationProperty("proxyaddress", typeof(Uri), null);

		// Token: 0x040018BF RID: 6335
		private static ConfigurationProperty scriptLocationProp = new ConfigurationProperty("scriptLocation", typeof(Uri), null);

		// Token: 0x040018C0 RID: 6336
		private static ConfigurationProperty useSystemDefaultProp = new ConfigurationProperty("usesystemdefault", typeof(ProxyElement.UseSystemDefaultValues), ProxyElement.UseSystemDefaultValues.Unspecified);

		/// <summary>Specifies whether the proxy is bypassed for local resources.</summary>
		// Token: 0x020005A2 RID: 1442
		public enum BypassOnLocalValues
		{
			/// <summary>Unspecified.</summary>
			// Token: 0x040018C2 RID: 6338
			Unspecified = -1,
			/// <summary>Access local resources directly.</summary>
			// Token: 0x040018C3 RID: 6339
			True = 1,
			/// <summary>All requests for local resources should go through the proxy</summary>
			// Token: 0x040018C4 RID: 6340
			False = 0
		}

		/// <summary>Specifies whether to use the local system proxy settings to determine whether the proxy is bypassed for local resources.</summary>
		// Token: 0x020005A3 RID: 1443
		public enum UseSystemDefaultValues
		{
			/// <summary>The system default proxy setting is unspecified.</summary>
			// Token: 0x040018C6 RID: 6342
			Unspecified = -1,
			/// <summary>Use system default proxy setting values.</summary>
			// Token: 0x040018C7 RID: 6343
			True = 1,
			/// <summary>Do not use system default proxy setting values</summary>
			// Token: 0x040018C8 RID: 6344
			False = 0
		}

		/// <summary>Specifies whether the proxy is automatically detected.</summary>
		// Token: 0x020005A4 RID: 1444
		public enum AutoDetectValues
		{
			/// <summary>Unspecified.</summary>
			// Token: 0x040018CA RID: 6346
			Unspecified = -1,
			/// <summary>The proxy is automatically detected.</summary>
			// Token: 0x040018CB RID: 6347
			True = 1,
			/// <summary>The proxy is not automatically detected.</summary>
			// Token: 0x040018CC RID: 6348
			False = 0
		}
	}
}
