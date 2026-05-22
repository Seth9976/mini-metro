using System;

namespace System.Net.Sockets
{
	/// <summary>The type of asynchronous socket operation most recently performed with this context object.</summary>
	// Token: 0x020005CF RID: 1487
	public enum SocketAsyncOperation
	{
		/// <summary>None of the socket operations.</summary>
		// Token: 0x040019D7 RID: 6615
		None,
		/// <summary>A socket Accept operation. </summary>
		// Token: 0x040019D8 RID: 6616
		Accept,
		/// <summary>A socket Connect operation.</summary>
		// Token: 0x040019D9 RID: 6617
		Connect,
		/// <summary>A socket Disconnect operation.</summary>
		// Token: 0x040019DA RID: 6618
		Disconnect,
		/// <summary>A socket Receive operation.</summary>
		// Token: 0x040019DB RID: 6619
		Receive,
		/// <summary>A socket ReceiveFrom operation.</summary>
		// Token: 0x040019DC RID: 6620
		ReceiveFrom,
		/// <summary>A socket ReceiveMessageFrom operation.</summary>
		// Token: 0x040019DD RID: 6621
		ReceiveMessageFrom,
		/// <summary>A socket Send operation.</summary>
		// Token: 0x040019DE RID: 6622
		Send,
		/// <summary>A socket SendPackets operation.</summary>
		// Token: 0x040019DF RID: 6623
		SendPackets,
		/// <summary>A socket SendTo operation.</summary>
		// Token: 0x040019E0 RID: 6624
		SendTo
	}
}
