using System;

namespace System.Xml.Serialization
{
	/// <summary>Establishes a <see cref="P:System.Xml.Serialization.IXmlTextParser.Normalized" /> property for use by the .NET Framework infrastructure.</summary>
	// Token: 0x02000101 RID: 257
	public interface IXmlTextParser
	{
		/// <summary>Gets or sets whether white space and attribute values are normalized.</summary>
		/// <returns>true if white space attributes values are normalized; otherwise, false.</returns>
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000D85 RID: 3461
		// (set) Token: 0x06000D86 RID: 3462
		bool Normalized { get; set; }

		/// <summary>Gets or sets how white space is handled when parsing XML.</summary>
		/// <returns>A member of the <see cref="T:System.Xml.WhitespaceHandling" /> enumeration that describes how whites pace is handled when parsing XML.</returns>
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000D87 RID: 3463
		// (set) Token: 0x06000D88 RID: 3464
		WhitespaceHandling WhitespaceHandling { get; set; }
	}
}
