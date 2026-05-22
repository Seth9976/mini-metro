using System;

namespace System.Configuration
{
	/// <summary>Represents a group of user-scoped application settings in a configuration file.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200012B RID: 299
	public sealed class ClientSettingsSection : ConfigurationSection
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x0001DE29 File Offset: 0x0001C029
		static ClientSettingsSection()
		{
			ClientSettingsSection.properties.Add(ClientSettingsSection.settings_prop);
		}

		/// <summary>Gets the collection of client settings for the section.</summary>
		/// <returns>A <see cref="T:System.Configuration.SettingElementCollection" /> containing all the client settings found in the current configuration section.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001DE67 File Offset: 0x0001C067
		[ConfigurationProperty("", Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public SettingElementCollection Settings
		{
			get
			{
				return (SettingElementCollection)base[ClientSettingsSection.settings_prop];
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001DE79 File Offset: 0x0001C079
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientSettingsSection.properties;
			}
		}

		// Token: 0x0400053A RID: 1338
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400053B RID: 1339
		private static ConfigurationProperty settings_prop = new ConfigurationProperty("", typeof(SettingElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
