using System;

namespace System.Net.Sockets
{
	/// <summary>Specifies the addressing scheme that an instance of the <see cref="T:System.Net.Sockets.Socket" /> class can use.</summary>
	// Token: 0x020005C7 RID: 1479
	public enum AddressFamily
	{
		/// <summary>Unknown address family.</summary>
		// Token: 0x0400196D RID: 6509
		Unknown = -1,
		/// <summary>Unspecified address family.</summary>
		// Token: 0x0400196E RID: 6510
		Unspecified,
		/// <summary>Unix local to host address.</summary>
		// Token: 0x0400196F RID: 6511
		Unix,
		/// <summary>Address for IP version 4.</summary>
		// Token: 0x04001970 RID: 6512
		InterNetwork,
		/// <summary>ARPANET IMP address.</summary>
		// Token: 0x04001971 RID: 6513
		ImpLink,
		/// <summary>Address for PUP protocols.</summary>
		// Token: 0x04001972 RID: 6514
		Pup,
		/// <summary>Address for MIT CHAOS protocols.</summary>
		// Token: 0x04001973 RID: 6515
		Chaos,
		/// <summary>Address for Xerox NS protocols.</summary>
		// Token: 0x04001974 RID: 6516
		NS,
		/// <summary>IPX or SPX address.</summary>
		// Token: 0x04001975 RID: 6517
		Ipx = 6,
		/// <summary>Address for ISO protocols.</summary>
		// Token: 0x04001976 RID: 6518
		Iso,
		/// <summary>Address for OSI protocols.</summary>
		// Token: 0x04001977 RID: 6519
		Osi = 7,
		/// <summary>European Computer Manufacturers Association (ECMA) address.</summary>
		// Token: 0x04001978 RID: 6520
		Ecma,
		/// <summary>Address for Datakit protocols.</summary>
		// Token: 0x04001979 RID: 6521
		DataKit,
		/// <summary>Addresses for CCITT protocols, such as X.25.</summary>
		// Token: 0x0400197A RID: 6522
		Ccitt,
		/// <summary>IBM SNA address.</summary>
		// Token: 0x0400197B RID: 6523
		Sna,
		/// <summary>DECnet address.</summary>
		// Token: 0x0400197C RID: 6524
		DecNet,
		/// <summary>Direct data-link interface address.</summary>
		// Token: 0x0400197D RID: 6525
		DataLink,
		/// <summary>LAT address.</summary>
		// Token: 0x0400197E RID: 6526
		Lat,
		/// <summary>NSC Hyperchannel address.</summary>
		// Token: 0x0400197F RID: 6527
		HyperChannel,
		/// <summary>AppleTalk address.</summary>
		// Token: 0x04001980 RID: 6528
		AppleTalk,
		/// <summary>NetBios address.</summary>
		// Token: 0x04001981 RID: 6529
		NetBios,
		/// <summary>VoiceView address.</summary>
		// Token: 0x04001982 RID: 6530
		VoiceView,
		/// <summary>FireFox address.</summary>
		// Token: 0x04001983 RID: 6531
		FireFox,
		/// <summary>Banyan address.</summary>
		// Token: 0x04001984 RID: 6532
		Banyan = 21,
		/// <summary>Native ATM services address.</summary>
		// Token: 0x04001985 RID: 6533
		Atm,
		/// <summary>Address for IP version 6.</summary>
		// Token: 0x04001986 RID: 6534
		InterNetworkV6,
		/// <summary>Address for Microsoft cluster products.</summary>
		// Token: 0x04001987 RID: 6535
		Cluster,
		/// <summary>IEEE 1284.4 workgroup address.</summary>
		// Token: 0x04001988 RID: 6536
		Ieee12844,
		/// <summary>IrDA address.</summary>
		// Token: 0x04001989 RID: 6537
		Irda,
		/// <summary>Address for Network Designers OSI gateway-enabled protocols.</summary>
		// Token: 0x0400198A RID: 6538
		NetworkDesigners = 28,
		/// <summary>MAX address.</summary>
		// Token: 0x0400198B RID: 6539
		Max
	}
}
