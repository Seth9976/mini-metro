using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000096 RID: 150
	internal enum DnsRCode : ushort
	{
		// Token: 0x04000251 RID: 593
		NoError,
		// Token: 0x04000252 RID: 594
		FormErr,
		// Token: 0x04000253 RID: 595
		ServFail,
		// Token: 0x04000254 RID: 596
		NXDomain,
		// Token: 0x04000255 RID: 597
		NotImp,
		// Token: 0x04000256 RID: 598
		Refused,
		// Token: 0x04000257 RID: 599
		YXDomain,
		// Token: 0x04000258 RID: 600
		YXRRSet,
		// Token: 0x04000259 RID: 601
		NXRRSet,
		// Token: 0x0400025A RID: 602
		NotAuth,
		// Token: 0x0400025B RID: 603
		NotZone,
		// Token: 0x0400025C RID: 604
		BadVers = 16,
		// Token: 0x0400025D RID: 605
		BadSig = 16,
		// Token: 0x0400025E RID: 606
		BadKey,
		// Token: 0x0400025F RID: 607
		BadTime,
		// Token: 0x04000260 RID: 608
		BadMode,
		// Token: 0x04000261 RID: 609
		BadName,
		// Token: 0x04000262 RID: 610
		BadAlg,
		// Token: 0x04000263 RID: 611
		BadTrunc
	}
}
