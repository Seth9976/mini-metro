using System;
using System.Configuration;

namespace System.Xml.Serialization.Configuration
{
	/// <summary>Handles the XML elements used to configure XML serialization. </summary>
	// Token: 0x020001A3 RID: 419
	public sealed class XmlSerializerSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.XmlSerializerSection" /> class. </summary>
		// Token: 0x06001659 RID: 5721 RVA: 0x00081638 File Offset: 0x0007F838
		public XmlSerializerSection()
		{
			this.properties.Add(this.checkDeserializeAdvances);
			this.properties.Add(this.tempFilesLocation);
			this.properties.Add(this.useLegacySerializerGeneration);
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x000816ED File Offset: 0x0007F8ED
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets a value that determines whether an additional check of progress of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is done.</summary>
		/// <returns>true if the check is made; otherwise, false. The default is true.</returns>
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600165B RID: 5723 RVA: 0x000816F5 File Offset: 0x0007F8F5
		// (set) Token: 0x0600165C RID: 5724 RVA: 0x00081708 File Offset: 0x0007F908
		[ConfigurationProperty("checkDeserializeAdvances", DefaultValue = false)]
		public bool CheckDeserializeAdvances
		{
			get
			{
				return (bool)base[this.checkDeserializeAdvances];
			}
			set
			{
				base[this.checkDeserializeAdvances] = value;
			}
		}

		/// <summary>Returns the location that was specified for the creation of the temporary file.</summary>
		/// <returns>The location that was specified for the creation of the temporary file.</returns>
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600165D RID: 5725 RVA: 0x0008171C File Offset: 0x0007F91C
		// (set) Token: 0x0600165E RID: 5726 RVA: 0x0008172F File Offset: 0x0007F92F
		[ConfigurationProperty("tempFilesLocation", DefaultValue = null)]
		public string TempFilesLocation
		{
			get
			{
				return (string)base[this.tempFilesLocation];
			}
			set
			{
				base[this.tempFilesLocation] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the specified object uses legacy serializer generation.</summary>
		/// <returns>true if the object uses legacy serializer generation; otherwise, false.</returns>
		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x0600165F RID: 5727 RVA: 0x0008173E File Offset: 0x0007F93E
		// (set) Token: 0x06001660 RID: 5728 RVA: 0x00081751 File Offset: 0x0007F951
		[ConfigurationProperty("useLegacySerializerGeneration", DefaultValue = false)]
		public bool UseLegacySerializerGeneration
		{
			get
			{
				return (bool)base[this.useLegacySerializerGeneration];
			}
			set
			{
				base[this.useLegacySerializerGeneration] = value;
			}
		}

		// Token: 0x0400088D RID: 2189
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400088E RID: 2190
		private readonly ConfigurationProperty checkDeserializeAdvances = new ConfigurationProperty("checkDeserializeAdvances", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400088F RID: 2191
		private readonly ConfigurationProperty tempFilesLocation = new ConfigurationProperty("tempFilesLocation", typeof(string), null, null, new RootedPathValidator(), ConfigurationPropertyOptions.None);

		// Token: 0x04000890 RID: 2192
		private readonly ConfigurationProperty useLegacySerializerGeneration = new ConfigurationProperty("useLegacySerializerGeneration", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
