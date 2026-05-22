using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents an SMTP pickup directory configuration element.</summary>
	// Token: 0x020005AA RID: 1450
	public sealed class SmtpSpecifiedPickupDirectoryElement : ConfigurationElement
	{
		// Token: 0x060026B0 RID: 9904 RVA: 0x0009933B File Offset: 0x0009753B
		static SmtpSpecifiedPickupDirectoryElement()
		{
			SmtpSpecifiedPickupDirectoryElement.properties.Add(SmtpSpecifiedPickupDirectoryElement.pickupDirectoryLocationProp);
		}

		/// <summary>Gets or sets the folder where applications save mail messages to be processed by the SMTP server.</summary>
		/// <returns>A string that specifies the pickup directory for e-mail messages.</returns>
		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x0009936F File Offset: 0x0009756F
		// (set) Token: 0x060026B2 RID: 9906 RVA: 0x00099381 File Offset: 0x00097581
		[ConfigurationProperty("pickupDirectoryLocation")]
		public string PickupDirectoryLocation
		{
			get
			{
				return (string)base[SmtpSpecifiedPickupDirectoryElement.pickupDirectoryLocationProp];
			}
			set
			{
				base[SmtpSpecifiedPickupDirectoryElement.pickupDirectoryLocationProp] = value;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x0009938F File Offset: 0x0009758F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SmtpSpecifiedPickupDirectoryElement.properties;
			}
		}

		// Token: 0x040018E2 RID: 6370
		private static ConfigurationProperty pickupDirectoryLocationProp = new ConfigurationProperty("pickupDirectoryLocation", typeof(string));

		// Token: 0x040018E3 RID: 6371
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
