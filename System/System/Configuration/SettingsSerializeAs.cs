using System;

namespace System.Configuration
{
	/// <summary>Determines the serialization scheme used to store application settings.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000167 RID: 359
	public enum SettingsSerializeAs
	{
		/// <summary>The settings property is serialized as plain text.</summary>
		// Token: 0x040005C1 RID: 1473
		String,
		/// <summary>The settings property is serialized as XML using XML serialization.</summary>
		// Token: 0x040005C2 RID: 1474
		Xml,
		/// <summary>The settings property is serialized using binary object serialization.</summary>
		// Token: 0x040005C3 RID: 1475
		Binary,
		/// <summary>The settings provider has implicit knowledge of the property or its type and picks an appropriate serialization mechanism. Often used for custom serialization.</summary>
		// Token: 0x040005C4 RID: 1476
		ProviderSpecific
	}
}
