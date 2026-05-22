using System;

namespace System.Xml
{
	/// <summary>Specifies how white space is handled.</summary>
	// Token: 0x02000037 RID: 55
	public enum WhitespaceHandling
	{
		/// <summary>Return Whitespace and SignificantWhitespace nodes. This is the default.</summary>
		// Token: 0x040000A4 RID: 164
		All,
		/// <summary>Return SignificantWhitespace nodes only.</summary>
		// Token: 0x040000A5 RID: 165
		Significant,
		/// <summary>Return no Whitespace and no SignificantWhitespace nodes.</summary>
		// Token: 0x040000A6 RID: 166
		None
	}
}
