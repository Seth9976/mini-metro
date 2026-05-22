using System;

namespace System.Configuration
{
	/// <summary>Provides the configuration setting for International Resource Identifier (IRI) processing in the <see cref="T:System.Uri" /> class.</summary>
	// Token: 0x02000147 RID: 327
	public sealed class IriParsingElement : ConfigurationElement
	{
		// Token: 0x0600068C RID: 1676 RVA: 0x000206BE File Offset: 0x0001E8BE
		static IriParsingElement()
		{
			IriParsingElement.properties.Add(IriParsingElement.enabled_prop);
		}

		/// <summary>Gets or sets the value of the <see cref="T:System.Configuration.IriParsingElement" /> configuration setting.</summary>
		/// <returns>A Boolean that indicates if International Resource Identifier (IRI) processing is enabled. </returns>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x000206F9 File Offset: 0x0001E8F9
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x0002070B File Offset: 0x0001E90B
		[ConfigurationProperty("enabled", DefaultValue = false, Options = ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey)]
		public bool Enabled
		{
			get
			{
				return (bool)base[IriParsingElement.enabled_prop];
			}
			set
			{
				base[IriParsingElement.enabled_prop] = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0002071E File Offset: 0x0001E91E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IriParsingElement.properties;
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00020728 File Offset: 0x0001E928
		public override bool Equals(object o)
		{
			IriParsingElement iriParsingElement = o as IriParsingElement;
			return iriParsingElement != null && iriParsingElement.Enabled == this.Enabled;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0002074F File Offset: 0x0001E94F
		public override int GetHashCode()
		{
			return Convert.ToInt32(this.Enabled) ^ 127;
		}

		// Token: 0x04000590 RID: 1424
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000591 RID: 1425
		private static ConfigurationProperty enabled_prop = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);
	}
}
