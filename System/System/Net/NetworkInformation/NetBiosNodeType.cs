using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Specifies the Network Basic Input/Output System (NetBIOS) node type.</summary>
	// Token: 0x02000569 RID: 1385
	public enum NetBiosNodeType
	{
		/// <summary>An unknown node type.</summary>
		// Token: 0x0400180C RID: 6156
		Unknown,
		/// <summary>A broadcast node.</summary>
		// Token: 0x0400180D RID: 6157
		Broadcast,
		/// <summary>A peer-to-peer node.</summary>
		// Token: 0x0400180E RID: 6158
		Peer2Peer,
		/// <summary>A mixed node.</summary>
		// Token: 0x0400180F RID: 6159
		Mixed = 4,
		/// <summary>A hybrid node.</summary>
		// Token: 0x04001810 RID: 6160
		Hybrid = 8
	}
}
