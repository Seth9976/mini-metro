using System;

namespace System.Net.Sockets
{
	/// <summary>Defines the polling modes for the <see cref="M:System.Net.Sockets.Socket.Poll(System.Int32,System.Net.Sockets.SelectMode)" /> method.</summary>
	// Token: 0x020005CE RID: 1486
	public enum SelectMode
	{
		/// <summary>Read status mode.</summary>
		// Token: 0x040019D3 RID: 6611
		SelectRead,
		/// <summary>Write status mode.</summary>
		// Token: 0x040019D4 RID: 6612
		SelectWrite,
		/// <summary>Error status mode.</summary>
		// Token: 0x040019D5 RID: 6613
		SelectError
	}
}
