using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Determines whether Internet Protocol version 6 is enabled on the local computer. This class cannot be inherited.</summary>
	// Token: 0x0200059A RID: 1434
	public sealed class Ipv6Element : ConfigurationElement
	{
		// Token: 0x0600263A RID: 9786 RVA: 0x00098524 File Offset: 0x00096724
		static Ipv6Element()
		{
			Ipv6Element.properties.Add(Ipv6Element.enabledProp);
		}

		/// <summary>Gets or sets a Boolean value that indicates whether Internet Protocol version 6 is enabled on the local computer.</summary>
		/// <returns>true if IPv6 is enabled; otherwise, false.</returns>
		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x0600263C RID: 9788 RVA: 0x0009855E File Offset: 0x0009675E
		// (set) Token: 0x0600263D RID: 9789 RVA: 0x00098570 File Offset: 0x00096770
		[ConfigurationProperty("enabled", DefaultValue = "False")]
		public bool Enabled
		{
			get
			{
				return (bool)base[Ipv6Element.enabledProp];
			}
			set
			{
				base[Ipv6Element.enabledProp] = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x00098583 File Offset: 0x00096783
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return Ipv6Element.properties;
			}
		}

		// Token: 0x040018B5 RID: 6325
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040018B6 RID: 6326
		private static ConfigurationProperty enabledProp = new ConfigurationProperty("enabled", typeof(bool), false);
	}
}
