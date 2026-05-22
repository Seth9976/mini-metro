using System;

namespace System.Configuration
{
	/// <summary>Provides the configuration setting for International Domain Name (IDN) processing in the <see cref="T:System.Uri" /> class.</summary>
	// Token: 0x02000145 RID: 325
	public sealed class IdnElement : ConfigurationElement
	{
		// Token: 0x06000683 RID: 1667 RVA: 0x0002061D File Offset: 0x0001E81D
		static IdnElement()
		{
			IdnElement.properties.Add(IdnElement.enabled_prop);
		}

		/// <summary>Gets or sets the value of the <see cref="T:System.Configuration.IdnElement" /> configuration setting. </summary>
		/// <returns>A <see cref="T:System.UriIdnScope" /> that contains the current configuration setting for IDN processing.</returns>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00020660 File Offset: 0x0001E860
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x00020672 File Offset: 0x0001E872
		[ConfigurationProperty("enabled", DefaultValue = UriIdnScope.None, Options = ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey)]
		public UriIdnScope Enabled
		{
			get
			{
				return (UriIdnScope)base[IdnElement.enabled_prop];
			}
			set
			{
				base[IdnElement.enabled_prop] = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00020685 File Offset: 0x0001E885
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IdnElement.properties;
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0002068C File Offset: 0x0001E88C
		public override bool Equals(object o)
		{
			IdnElement idnElement = o as IdnElement;
			return idnElement != null && idnElement.Enabled == this.Enabled;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000206B3 File Offset: 0x0001E8B3
		public override int GetHashCode()
		{
			return (int)(this.Enabled ^ (UriIdnScope)127);
		}

		// Token: 0x0400058D RID: 1421
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400058E RID: 1422
		private static ConfigurationProperty enabled_prop = new ConfigurationProperty("enabled", typeof(UriIdnScope), UriIdnScope.None, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x0400058F RID: 1423
		internal const UriIdnScope EnabledDefaultValue = UriIdnScope.None;
	}
}
