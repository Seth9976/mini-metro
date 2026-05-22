using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for connection management. This class cannot be inherited.</summary>
	// Token: 0x02000594 RID: 1428
	public sealed class ConnectionManagementSection : ConfigurationSection
	{
		// Token: 0x06002607 RID: 9735 RVA: 0x00097BE2 File Offset: 0x00095DE2
		static ConnectionManagementSection()
		{
			ConnectionManagementSection.properties.Add(ConnectionManagementSection.connectionManagementProp);
		}

		/// <summary>Gets the collection of connection management objects in the section.</summary>
		/// <returns>A <see cref="T:System.Net.Configuration.ConnectionManagementElementCollection" /> that contains the connection management information for the local computer. </returns>
		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x00097C18 File Offset: 0x00095E18
		[ConfigurationProperty("", Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public ConnectionManagementElementCollection ConnectionManagement
		{
			get
			{
				return (ConnectionManagementElementCollection)base[ConnectionManagementSection.connectionManagementProp];
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x00097C2A File Offset: 0x00095E2A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ConnectionManagementSection.properties;
			}
		}

		// Token: 0x040018A1 RID: 6305
		private static ConfigurationProperty connectionManagementProp = new ConfigurationProperty("ConnectionManagement", typeof(ConnectionManagementElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x040018A2 RID: 6306
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
