using System;

namespace System.Net
{
	/// <summary>Defines transport types for the <see cref="T:System.Net.SocketPermission" /> and <see cref="T:System.Net.Sockets.Socket" /> classes.</summary>
	// Token: 0x02000488 RID: 1160
	public enum TransportType
	{
		/// <summary>UDP transport.</summary>
		// Token: 0x040012D2 RID: 4818
		Udp = 1,
		/// <summary>The transport type is connectionless, such as UDP. Specifying this value has the same effect as specifying <see cref="F:System.Net.TransportType.Udp" />.</summary>
		// Token: 0x040012D3 RID: 4819
		Connectionless = 1,
		/// <summary>TCP transport.</summary>
		// Token: 0x040012D4 RID: 4820
		Tcp,
		/// <summary>The transport is connection oriented, such as TCP. Specifying this value has the same effect as specifying <see cref="F:System.Net.TransportType.Tcp" />.</summary>
		// Token: 0x040012D5 RID: 4821
		ConnectionOriented = 2,
		/// <summary>All transport types.</summary>
		// Token: 0x040012D6 RID: 4822
		All
	}
}
