using System;

namespace System.Configuration
{
	/// <summary>Provides programmatic access to the connection strings configuration-file section. </summary>
	// Token: 0x0200002C RID: 44
	public sealed class ConnectionStringsSection : ConfigurationSection
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00006328 File Offset: 0x00004528
		static ConnectionStringsSection()
		{
			ConnectionStringsSection._properties.Add(ConnectionStringsSection._propConnectionStrings);
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> collection of <see cref="T:System.Configuration.ConnectionStringSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> collection of <see cref="T:System.Configuration.ConnectionStringSettings" /> objects.</returns>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000635E File Offset: 0x0000455E
		[ConfigurationProperty("", Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return (ConnectionStringSettingsCollection)base[ConnectionStringsSection._propConnectionStrings];
			}
		}

		// Token: 0x040000A2 RID: 162
		private static readonly ConfigurationProperty _propConnectionStrings = new ConfigurationProperty("", typeof(ConnectionStringSettingsCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x040000A3 RID: 163
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
