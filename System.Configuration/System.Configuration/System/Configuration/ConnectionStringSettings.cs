using System;
using System.ComponentModel;

namespace System.Configuration
{
	/// <summary>Represents a single, named connection string in the connection strings configuration file section.</summary>
	// Token: 0x0200002A RID: 42
	public sealed class ConnectionStringSettings : ConfigurationElement
	{
		// Token: 0x06000143 RID: 323 RVA: 0x00006234 File Offset: 0x00004434
		static ConnectionStringSettings()
		{
			ConnectionStringSettings._properties.Add(ConnectionStringSettings._propName);
			ConnectionStringSettings._properties.Add(ConnectionStringSettings._propProviderName);
			ConnectionStringSettings._properties.Add(ConnectionStringSettings._propConnectionString);
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000062E1 File Offset: 0x000044E1
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ConnectionStringSettings._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Configuration.ConnectionStringSettings" /> name.</summary>
		/// <returns>The string value assigned to the <see cref="P:System.Configuration.ConnectionStringSettings.Name" /> property.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000062E8 File Offset: 0x000044E8
		[ConfigurationProperty("name", DefaultValue = "", Options = ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey)]
		public string Name
		{
			get
			{
				return (string)base[ConnectionStringSettings._propName];
			}
		}

		/// <summary>Gets or sets the connection string.</summary>
		/// <returns>The string value assigned to the <see cref="P:System.Configuration.ConnectionStringSettings.ConnectionString" /> property.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000062FA File Offset: 0x000044FA
		[ConfigurationProperty("connectionString", DefaultValue = "", Options = ConfigurationPropertyOptions.IsRequired)]
		public string ConnectionString
		{
			get
			{
				return (string)base[ConnectionStringSettings._propConnectionString];
			}
		}

		/// <summary>Returns a string representation of the object.</summary>
		/// <returns>A string representation of the object.</returns>
		// Token: 0x06000148 RID: 328 RVA: 0x0000630C File Offset: 0x0000450C
		public override string ToString()
		{
			return this.ConnectionString;
		}

		// Token: 0x0400009E RID: 158
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400009F RID: 159
		private static readonly ConfigurationProperty _propConnectionString = new ConfigurationProperty("connectionString", typeof(string), "", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040000A0 RID: 160
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, TypeDescriptor.GetConverter(typeof(string)), null, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x040000A1 RID: 161
		private static readonly ConfigurationProperty _propProviderName = new ConfigurationProperty("providerName", typeof(string), "", ConfigurationPropertyOptions.None);
	}
}
