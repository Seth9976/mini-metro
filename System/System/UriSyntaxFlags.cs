using System;

namespace System
{
	// Token: 0x02000113 RID: 275
	[Flags]
	internal enum UriSyntaxFlags
	{
		// Token: 0x040004E5 RID: 1253
		None = 0,
		// Token: 0x040004E6 RID: 1254
		MustHaveAuthority = 1,
		// Token: 0x040004E7 RID: 1255
		OptionalAuthority = 2,
		// Token: 0x040004E8 RID: 1256
		MayHaveUserInfo = 4,
		// Token: 0x040004E9 RID: 1257
		MayHavePort = 8,
		// Token: 0x040004EA RID: 1258
		MayHavePath = 16,
		// Token: 0x040004EB RID: 1259
		MayHaveQuery = 32,
		// Token: 0x040004EC RID: 1260
		MayHaveFragment = 64,
		// Token: 0x040004ED RID: 1261
		AllowEmptyHost = 128,
		// Token: 0x040004EE RID: 1262
		AllowUncHost = 256,
		// Token: 0x040004EF RID: 1263
		AllowDnsHost = 512,
		// Token: 0x040004F0 RID: 1264
		AllowIPv4Host = 1024,
		// Token: 0x040004F1 RID: 1265
		AllowIPv6Host = 2048,
		// Token: 0x040004F2 RID: 1266
		AllowAnInternetHost = 3584,
		// Token: 0x040004F3 RID: 1267
		AllowAnyOtherHost = 4096,
		// Token: 0x040004F4 RID: 1268
		FileLikeUri = 8192,
		// Token: 0x040004F5 RID: 1269
		MailToLikeUri = 16384,
		// Token: 0x040004F6 RID: 1270
		V1_UnknownUri = 65536,
		// Token: 0x040004F7 RID: 1271
		SimpleUserSyntax = 131072,
		// Token: 0x040004F8 RID: 1272
		BuiltInSyntax = 262144,
		// Token: 0x040004F9 RID: 1273
		ParserSchemeOnly = 524288,
		// Token: 0x040004FA RID: 1274
		AllowDOSPath = 1048576,
		// Token: 0x040004FB RID: 1275
		PathIsRooted = 2097152,
		// Token: 0x040004FC RID: 1276
		ConvertPathSlashes = 4194304,
		// Token: 0x040004FD RID: 1277
		CompressPath = 8388608,
		// Token: 0x040004FE RID: 1278
		CanonicalizeAsFilePath = 16777216,
		// Token: 0x040004FF RID: 1279
		UnEscapeDotsAndSlashes = 33554432,
		// Token: 0x04000500 RID: 1280
		AllowIdn = 67108864,
		// Token: 0x04000501 RID: 1281
		AllowIriParsing = 268435456
	}
}
