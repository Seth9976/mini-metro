using System;

namespace System.Net.Sockets
{
	/// <summary>Specifies the protocols that the <see cref="T:System.Net.Sockets.Socket" /> class supports.</summary>
	// Token: 0x020005CD RID: 1485
	public enum ProtocolType
	{
		/// <summary>Internet Protocol.</summary>
		// Token: 0x040019B9 RID: 6585
		IP,
		/// <summary>IPv6 Hop by Hop Options header.</summary>
		// Token: 0x040019BA RID: 6586
		IPv6HopByHopOptions = 0,
		/// <summary>Internet Control Message Protocol.</summary>
		// Token: 0x040019BB RID: 6587
		Icmp,
		/// <summary>Internet Group Management Protocol.</summary>
		// Token: 0x040019BC RID: 6588
		Igmp,
		/// <summary>Gateway To Gateway Protocol.</summary>
		// Token: 0x040019BD RID: 6589
		Ggp,
		/// <summary>Internet Protocol version 4.</summary>
		// Token: 0x040019BE RID: 6590
		IPv4,
		/// <summary>Transmission Control Protocol.</summary>
		// Token: 0x040019BF RID: 6591
		Tcp = 6,
		/// <summary>PARC Universal Packet Protocol.</summary>
		// Token: 0x040019C0 RID: 6592
		Pup = 12,
		/// <summary>User Datagram Protocol.</summary>
		// Token: 0x040019C1 RID: 6593
		Udp = 17,
		/// <summary>Internet Datagram Protocol.</summary>
		// Token: 0x040019C2 RID: 6594
		Idp = 22,
		/// <summary>Internet Protocol version 6 (IPv6). </summary>
		// Token: 0x040019C3 RID: 6595
		IPv6 = 41,
		/// <summary>IPv6 Routing header.</summary>
		// Token: 0x040019C4 RID: 6596
		IPv6RoutingHeader = 43,
		/// <summary>IPv6 Fragment header.</summary>
		// Token: 0x040019C5 RID: 6597
		IPv6FragmentHeader,
		/// <summary>IPv6 Encapsulating Security Payload header.</summary>
		// Token: 0x040019C6 RID: 6598
		IPSecEncapsulatingSecurityPayload = 50,
		/// <summary>IPv6 Authentication header. For details, see RFC 2292 section 2.2.1, available at http://www.ietf.org.</summary>
		// Token: 0x040019C7 RID: 6599
		IPSecAuthenticationHeader,
		/// <summary>Internet Control Message Protocol for IPv6.</summary>
		// Token: 0x040019C8 RID: 6600
		IcmpV6 = 58,
		/// <summary>IPv6 No next header.</summary>
		// Token: 0x040019C9 RID: 6601
		IPv6NoNextHeader,
		/// <summary>IPv6 Destination Options header.</summary>
		// Token: 0x040019CA RID: 6602
		IPv6DestinationOptions,
		/// <summary>Net Disk Protocol (unofficial).</summary>
		// Token: 0x040019CB RID: 6603
		ND = 77,
		/// <summary>Raw IP packet protocol.</summary>
		// Token: 0x040019CC RID: 6604
		Raw = 255,
		/// <summary>Unspecified protocol.</summary>
		// Token: 0x040019CD RID: 6605
		Unspecified = 0,
		/// <summary>Internet Packet Exchange Protocol.</summary>
		// Token: 0x040019CE RID: 6606
		Ipx = 1000,
		/// <summary>Sequenced Packet Exchange protocol.</summary>
		// Token: 0x040019CF RID: 6607
		Spx = 1256,
		/// <summary>Sequenced Packet Exchange version 2 protocol.</summary>
		// Token: 0x040019D0 RID: 6608
		SpxII,
		/// <summary>Unknown protocol.</summary>
		// Token: 0x040019D1 RID: 6609
		Unknown = -1
	}
}
