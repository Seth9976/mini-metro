using System;

namespace Mono.Net.Dns
{
	// Token: 0x0200009E RID: 158
	internal enum DnsType : ushort
	{
		// Token: 0x04000275 RID: 629
		A = 1,
		// Token: 0x04000276 RID: 630
		NS,
		// Token: 0x04000277 RID: 631
		[Obsolete]
		MD,
		// Token: 0x04000278 RID: 632
		[Obsolete]
		MF,
		// Token: 0x04000279 RID: 633
		CNAME,
		// Token: 0x0400027A RID: 634
		SOA,
		// Token: 0x0400027B RID: 635
		[Obsolete]
		MB,
		// Token: 0x0400027C RID: 636
		[Obsolete]
		MG,
		// Token: 0x0400027D RID: 637
		[Obsolete]
		MR,
		// Token: 0x0400027E RID: 638
		[Obsolete]
		NULL,
		// Token: 0x0400027F RID: 639
		[Obsolete]
		WKS,
		// Token: 0x04000280 RID: 640
		PTR,
		// Token: 0x04000281 RID: 641
		[Obsolete]
		HINFO,
		// Token: 0x04000282 RID: 642
		[Obsolete]
		MINFO,
		// Token: 0x04000283 RID: 643
		MX,
		// Token: 0x04000284 RID: 644
		TXT,
		// Token: 0x04000285 RID: 645
		[Obsolete]
		RP,
		// Token: 0x04000286 RID: 646
		AFSDB,
		// Token: 0x04000287 RID: 647
		[Obsolete]
		X25,
		// Token: 0x04000288 RID: 648
		[Obsolete]
		ISDN,
		// Token: 0x04000289 RID: 649
		[Obsolete]
		RT,
		// Token: 0x0400028A RID: 650
		[Obsolete]
		NSAP,
		// Token: 0x0400028B RID: 651
		[Obsolete]
		NSAPPTR,
		// Token: 0x0400028C RID: 652
		SIG,
		// Token: 0x0400028D RID: 653
		KEY,
		// Token: 0x0400028E RID: 654
		[Obsolete]
		PX,
		// Token: 0x0400028F RID: 655
		[Obsolete]
		GPOS,
		// Token: 0x04000290 RID: 656
		AAAA,
		// Token: 0x04000291 RID: 657
		LOC,
		// Token: 0x04000292 RID: 658
		[Obsolete]
		NXT,
		// Token: 0x04000293 RID: 659
		[Obsolete]
		EID,
		// Token: 0x04000294 RID: 660
		[Obsolete]
		NIMLOC,
		// Token: 0x04000295 RID: 661
		SRV,
		// Token: 0x04000296 RID: 662
		[Obsolete]
		ATMA,
		// Token: 0x04000297 RID: 663
		NAPTR,
		// Token: 0x04000298 RID: 664
		KX,
		// Token: 0x04000299 RID: 665
		CERT,
		// Token: 0x0400029A RID: 666
		[Obsolete]
		A6,
		// Token: 0x0400029B RID: 667
		DNAME,
		// Token: 0x0400029C RID: 668
		[Obsolete]
		SINK,
		// Token: 0x0400029D RID: 669
		OPT,
		// Token: 0x0400029E RID: 670
		[Obsolete]
		APL,
		// Token: 0x0400029F RID: 671
		DS,
		// Token: 0x040002A0 RID: 672
		SSHFP,
		// Token: 0x040002A1 RID: 673
		IPSECKEY,
		// Token: 0x040002A2 RID: 674
		RRSIG,
		// Token: 0x040002A3 RID: 675
		NSEC,
		// Token: 0x040002A4 RID: 676
		DNSKEY,
		// Token: 0x040002A5 RID: 677
		DHCID,
		// Token: 0x040002A6 RID: 678
		NSEC3,
		// Token: 0x040002A7 RID: 679
		NSEC3PARAM,
		// Token: 0x040002A8 RID: 680
		HIP = 55,
		// Token: 0x040002A9 RID: 681
		NINFO,
		// Token: 0x040002AA RID: 682
		RKEY,
		// Token: 0x040002AB RID: 683
		TALINK,
		// Token: 0x040002AC RID: 684
		SPF = 99,
		// Token: 0x040002AD RID: 685
		[Obsolete]
		UINFO,
		// Token: 0x040002AE RID: 686
		[Obsolete]
		UID,
		// Token: 0x040002AF RID: 687
		[Obsolete]
		GID,
		// Token: 0x040002B0 RID: 688
		[Obsolete]
		UNSPEC,
		// Token: 0x040002B1 RID: 689
		TKEY = 249,
		// Token: 0x040002B2 RID: 690
		TSIG,
		// Token: 0x040002B3 RID: 691
		IXFR,
		// Token: 0x040002B4 RID: 692
		AXFR,
		// Token: 0x040002B5 RID: 693
		[Obsolete]
		MAILB,
		// Token: 0x040002B6 RID: 694
		[Obsolete]
		MAILA,
		// Token: 0x040002B7 RID: 695
		URI = 256,
		// Token: 0x040002B8 RID: 696
		TA = 32768,
		// Token: 0x040002B9 RID: 697
		DLV
	}
}
