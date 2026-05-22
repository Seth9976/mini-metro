using System;

namespace System
{
	/// <summary>Specifies whether applicable <see cref="Overload:System.String.Split" /> method overloads include or omit empty substrings from the return value.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200013D RID: 317
	[Flags]
	public enum StringSplitOptions
	{
		/// <summary>The return value includes array elements that contain an empty string</summary>
		// Token: 0x04000496 RID: 1174
		None = 0,
		/// <summary>The return value does not include array elements that contain an empty string</summary>
		// Token: 0x04000497 RID: 1175
		RemoveEmptyEntries = 1
	}
}
