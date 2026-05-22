using System;
using System.Reflection;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.ConnectionStringSettings" /> objects.</summary>
	// Token: 0x0200002B RID: 43
	[ConfigurationCollection(typeof(ConnectionStringSettings), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap)]
	[DefaultMember("Item")]
	public sealed class ConnectionStringSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x06000149 RID: 329 RVA: 0x00006314 File Offset: 0x00004514
		protected override ConfigurationElement CreateNewElement()
		{
			return new ConnectionStringSettings();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000631B File Offset: 0x0000451B
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ConnectionStringSettings)element).Name;
		}
	}
}
