using System;

namespace System
{
	/// <summary>Specifies options for a <see cref="T:System.UriParser" />.</summary>
	// Token: 0x020000FD RID: 253
	[Flags]
	public enum GenericUriParserOptions
	{
		/// <summary>The parser:</summary>
		// Token: 0x040003F5 RID: 1013
		Default = 0,
		/// <summary>The parser allows a registry-based authority.</summary>
		// Token: 0x040003F6 RID: 1014
		GenericAuthority = 1,
		/// <summary>The parser allows a URI with no authority.</summary>
		// Token: 0x040003F7 RID: 1015
		AllowEmptyAuthority = 2,
		/// <summary>The scheme does not define a user information part.</summary>
		// Token: 0x040003F8 RID: 1016
		NoUserInfo = 4,
		/// <summary>The scheme does not define a port.</summary>
		// Token: 0x040003F9 RID: 1017
		NoPort = 8,
		/// <summary>The scheme does not define a query part.</summary>
		// Token: 0x040003FA RID: 1018
		NoQuery = 16,
		/// <summary>The scheme does not define a fragment part.</summary>
		// Token: 0x040003FB RID: 1019
		NoFragment = 32,
		/// <summary>The parser does not convert back slashes into forward slashes.</summary>
		// Token: 0x040003FC RID: 1020
		DontConvertPathBackslashes = 64,
		/// <summary>The parser does not canonicalize the URI.</summary>
		// Token: 0x040003FD RID: 1021
		DontCompressPath = 128,
		/// <summary>The parser does not unescape path dots, forward slashes, or back slashes.</summary>
		// Token: 0x040003FE RID: 1022
		DontUnescapePathDotsAndSlashes = 256,
		/// <summary>The parser supports Internationalized Domain Name (IDN) parsing (IDN) of host names. Whether IDN is used is dictated by configuration values. See the Remarks for more information.</summary>
		// Token: 0x040003FF RID: 1023
		Idn = 512,
		/// <summary>The parser supports the parsing rules specified in RFC 3987 for International Resource Identifiers (IRI). Whether IRI is used is dictated by configuration values. See the Remarks for more information.</summary>
		// Token: 0x04000400 RID: 1024
		IriParsing = 1024
	}
}
