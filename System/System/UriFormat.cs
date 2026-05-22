using System;

namespace System
{
	/// <summary>Controls how URI information is escaped.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000108 RID: 264
	public enum UriFormat
	{
		/// <summary>Escaping is performed according to the rules in RFC 2396.</summary>
		// Token: 0x04000492 RID: 1170
		UriEscaped = 1,
		/// <summary>No escaping is performed.</summary>
		// Token: 0x04000493 RID: 1171
		Unescaped,
		/// <summary>Characters that have a reserved meaning in the requested URI components remain escaped. All others are not escaped. See Remarks.</summary>
		// Token: 0x04000494 RID: 1172
		SafeUnescaped
	}
}
