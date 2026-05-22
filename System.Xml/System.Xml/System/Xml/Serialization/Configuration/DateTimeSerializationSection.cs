using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Xml.Serialization.Configuration
{
	/// <summary>Handles configuration settings for XML serialization of <see cref="T:System.DateTime" /> instances.</summary>
	// Token: 0x0200019B RID: 411
	public sealed class DateTimeSerializationSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.DateTimeSerializationSection" /> class.</summary>
		// Token: 0x0600162D RID: 5677 RVA: 0x00080F0C File Offset: 0x0007F10C
		public DateTimeSerializationSection()
		{
			this.properties.Add(this.mode);
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x00080F6C File Offset: 0x0007F16C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets a value that determines the serialization format.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Serialization.Configuration.DateTimeSerializationSection.DateTimeSerializationMode" /> values.</returns>
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x00080F74 File Offset: 0x0007F174
		// (set) Token: 0x06001630 RID: 5680 RVA: 0x00080F87 File Offset: 0x0007F187
		[ConfigurationProperty("mode", DefaultValue = DateTimeSerializationSection.DateTimeSerializationMode.Roundtrip)]
		public DateTimeSerializationSection.DateTimeSerializationMode Mode
		{
			get
			{
				return (DateTimeSerializationSection.DateTimeSerializationMode)base[this.mode];
			}
			set
			{
				base[this.mode] = value;
			}
		}

		// Token: 0x04000880 RID: 2176
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000881 RID: 2177
		private readonly ConfigurationProperty mode = new ConfigurationProperty("mode", typeof(DateTimeSerializationSection.DateTimeSerializationMode), DateTimeSerializationSection.DateTimeSerializationMode.Roundtrip, new EnumConverter(typeof(DateTimeSerializationSection.DateTimeSerializationMode)), null, ConfigurationPropertyOptions.None);

		/// <summary>Determines XML serialization format of <see cref="T:System.DateTime" /> objects.</summary>
		// Token: 0x0200019C RID: 412
		public enum DateTimeSerializationMode
		{
			/// <summary>Same as Roundtrip.</summary>
			// Token: 0x04000883 RID: 2179
			Default,
			/// <summary>The serializer examines individual <see cref="T:System.DateTime" />  instances to determine the serialization format: UTC, local, or unspecified.</summary>
			// Token: 0x04000884 RID: 2180
			Roundtrip,
			/// <summary>The serializer formats all <see cref="T:System.DateTime" /> objects as local time. This is for version 1.0 and 1.1 compatibility.</summary>
			// Token: 0x04000885 RID: 2181
			Local
		}
	}
}
