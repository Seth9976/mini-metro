using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides information about network interfaces that support Internet Protocol version 4 (IPv4) or Internet Protocol version 6 (IPv6).</summary>
	// Token: 0x02000562 RID: 1378
	public abstract class IPInterfaceProperties
	{
		/// <summary>Gets the addresses of Domain Name System (DNS) servers for this interface.</summary>
		/// <returns>A <see cref="T:System.Net.NetworkInformation.IPAddressCollection" /> that contains the DNS server addresses.</returns>
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002573 RID: 9587
		public abstract IPAddressCollection DnsAddresses { get; }
	}
}
