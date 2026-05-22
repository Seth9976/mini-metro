using System;
using System.Reflection;

namespace System.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Configuration.ProviderSettings" /> objects.</summary>
	// Token: 0x02000040 RID: 64
	[ConfigurationCollection(typeof(ProviderSettings), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap)]
	[DefaultMember("Item")]
	public sealed class ProviderSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x060001BA RID: 442 RVA: 0x00006FD0 File Offset: 0x000051D0
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProviderSettings();
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00006FD7 File Offset: 0x000051D7
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProviderSettings)element).Name;
		}

		// Token: 0x040000C9 RID: 201
		private static ConfigurationPropertyCollection props = new ConfigurationPropertyCollection();
	}
}
