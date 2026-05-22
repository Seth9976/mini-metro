using System;

namespace System.Xml.XPath
{
	/// <summary>Specifies the return type of the XPath expression.</summary>
	// Token: 0x020000E4 RID: 228
	public enum XPathResultType
	{
		/// <summary>A numeric value.</summary>
		// Token: 0x04000536 RID: 1334
		Number,
		/// <summary>A <see cref="T:System.String" /> value.</summary>
		// Token: 0x04000537 RID: 1335
		String,
		/// <summary>A <see cref="T:System.Boolean" />true or false value.</summary>
		// Token: 0x04000538 RID: 1336
		Boolean,
		/// <summary>A node collection.</summary>
		// Token: 0x04000539 RID: 1337
		NodeSet,
		/// <summary>A tree fragment.</summary>
		// Token: 0x0400053A RID: 1338
		Navigator = 1,
		/// <summary>Any of the XPath node types.</summary>
		// Token: 0x0400053B RID: 1339
		Any = 5,
		/// <summary>The expression does not evaluate to the correct XPath type.</summary>
		// Token: 0x0400053C RID: 1340
		Error
	}
}
