using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the address information for resources that are not retrieved using a proxy server. This class cannot be inherited.</summary>
	// Token: 0x0200058D RID: 1421
	public sealed class BypassElement : ConfigurationElement
	{
		// Token: 0x060025D1 RID: 9681 RVA: 0x000976A3 File Offset: 0x000958A3
		static BypassElement()
		{
			BypassElement.properties.Add(BypassElement.addressProp);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.BypassElement" /> class. </summary>
		// Token: 0x060025D2 RID: 9682 RVA: 0x00020658 File Offset: 0x0001E858
		public BypassElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.BypassElement" /> class with the specified type information.</summary>
		/// <param name="address">A string that identifies the address of a resource.</param>
		// Token: 0x060025D3 RID: 9683 RVA: 0x000976D9 File Offset: 0x000958D9
		public BypassElement(string address)
		{
			this.Address = address;
		}

		/// <summary>Gets or sets the addresses of resources that bypass the proxy server.</summary>
		/// <returns>A string that identifies a resource.</returns>
		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x000976E8 File Offset: 0x000958E8
		// (set) Token: 0x060025D5 RID: 9685 RVA: 0x000976FA File Offset: 0x000958FA
		[ConfigurationProperty("address", Options = ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey)]
		public string Address
		{
			get
			{
				return (string)base[BypassElement.addressProp];
			}
			set
			{
				base[BypassElement.addressProp] = value;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x00097708 File Offset: 0x00095908
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BypassElement.properties;
			}
		}

		// Token: 0x0400189A RID: 6298
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400189B RID: 6299
		private static ConfigurationProperty addressProp = new ConfigurationProperty("address", typeof(string), null, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);
	}
}
