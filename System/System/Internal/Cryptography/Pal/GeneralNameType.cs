using System;

namespace Internal.Cryptography.Pal
{
	// Token: 0x020000E9 RID: 233
	internal enum GeneralNameType
	{
		// Token: 0x040003B6 RID: 950
		OtherName,
		// Token: 0x040003B7 RID: 951
		Rfc822Name,
		// Token: 0x040003B8 RID: 952
		Email = 1,
		// Token: 0x040003B9 RID: 953
		DnsName,
		// Token: 0x040003BA RID: 954
		X400Address,
		// Token: 0x040003BB RID: 955
		DirectoryName,
		// Token: 0x040003BC RID: 956
		EdiPartyName,
		// Token: 0x040003BD RID: 957
		UniformResourceIdentifier,
		// Token: 0x040003BE RID: 958
		IPAddress,
		// Token: 0x040003BF RID: 959
		RegisteredId
	}
}
