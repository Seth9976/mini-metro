using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies whether a mapping is read, write, or both.</summary>
	// Token: 0x0200015A RID: 346
	[Flags]
	public enum XmlMappingAccess
	{
		/// <summary>Both read and write methods are generated.</summary>
		// Token: 0x04000712 RID: 1810
		None = 0,
		/// <summary>Read methods are generated.</summary>
		// Token: 0x04000713 RID: 1811
		Read = 1,
		/// <summary>Write methods are generated.</summary>
		// Token: 0x04000714 RID: 1812
		Write = 2
	}
}
