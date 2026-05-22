using System;

namespace System.Xml
{
	/// <summary>Represents the XML type for the string. This allows the string to be read as a particular XML type, for example a CDATA section type.</summary>
	// Token: 0x020000BC RID: 188
	public enum XmlTokenizedType
	{
		/// <summary>CDATA type.</summary>
		// Token: 0x040004C0 RID: 1216
		CDATA,
		/// <summary>ID type.</summary>
		// Token: 0x040004C1 RID: 1217
		ID,
		/// <summary>IDREF type.</summary>
		// Token: 0x040004C2 RID: 1218
		IDREF,
		/// <summary>IDREFS type.</summary>
		// Token: 0x040004C3 RID: 1219
		IDREFS,
		/// <summary>ENTITY type.</summary>
		// Token: 0x040004C4 RID: 1220
		ENTITY,
		/// <summary>ENTITIES type.</summary>
		// Token: 0x040004C5 RID: 1221
		ENTITIES,
		/// <summary>NMTOKEN type.</summary>
		// Token: 0x040004C6 RID: 1222
		NMTOKEN,
		/// <summary>NMTOKENS type.</summary>
		// Token: 0x040004C7 RID: 1223
		NMTOKENS,
		/// <summary>NOTATION type.</summary>
		// Token: 0x040004C8 RID: 1224
		NOTATION,
		/// <summary>ENUMERATION type.</summary>
		// Token: 0x040004C9 RID: 1225
		ENUMERATION,
		/// <summary>QName type.</summary>
		// Token: 0x040004CA RID: 1226
		QName,
		/// <summary>NCName type.</summary>
		// Token: 0x040004CB RID: 1227
		NCName,
		/// <summary>No type.</summary>
		// Token: 0x040004CC RID: 1228
		None
	}
}
