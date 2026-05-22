using System;

namespace System.Net
{
	/// <summary>Provides a container class for Internet host address information.</summary>
	// Token: 0x0200045C RID: 1116
	public class IPHostEntry
	{
		/// <summary>Gets or sets the DNS name of the host.</summary>
		/// <returns>A string that contains the primary host name for the server.</returns>
		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001D31 RID: 7473 RVA: 0x00074FF6 File Offset: 0x000731F6
		// (set) Token: 0x06001D32 RID: 7474 RVA: 0x00074FFE File Offset: 0x000731FE
		public string HostName
		{
			get
			{
				return this.hostName;
			}
			set
			{
				this.hostName = value;
			}
		}

		/// <summary>Gets or sets a list of aliases that are associated with a host.</summary>
		/// <returns>An array of strings that contain DNS names that resolve to the IP addresses in the <see cref="P:System.Net.IPHostEntry.AddressList" /> property.</returns>
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x00075007 File Offset: 0x00073207
		// (set) Token: 0x06001D34 RID: 7476 RVA: 0x0007500F File Offset: 0x0007320F
		public string[] Aliases
		{
			get
			{
				return this.aliases;
			}
			set
			{
				this.aliases = value;
			}
		}

		/// <summary>Gets or sets a list of IP addresses that are associated with a host.</summary>
		/// <returns>An array of type <see cref="T:System.Net.IPAddress" /> that contains IP addresses that resolve to the host names that are contained in the <see cref="P:System.Net.IPHostEntry.Aliases" /> property.</returns>
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x00075018 File Offset: 0x00073218
		// (set) Token: 0x06001D36 RID: 7478 RVA: 0x00075020 File Offset: 0x00073220
		public IPAddress[] AddressList
		{
			get
			{
				return this.addressList;
			}
			set
			{
				this.addressList = value;
			}
		}

		// Token: 0x04001190 RID: 4496
		private string hostName;

		// Token: 0x04001191 RID: 4497
		private string[] aliases;

		// Token: 0x04001192 RID: 4498
		private IPAddress[] addressList;

		// Token: 0x04001193 RID: 4499
		internal bool isTrustedHost = true;
	}
}
