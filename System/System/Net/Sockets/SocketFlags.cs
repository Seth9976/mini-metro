using System;

namespace System.Net.Sockets
{
	/// <summary>Specifies socket send and receive behaviors.</summary>
	// Token: 0x020005D2 RID: 1490
	[Flags]
	public enum SocketFlags
	{
		/// <summary>Use no flags for this call.</summary>
		// Token: 0x04001A17 RID: 6679
		None = 0,
		/// <summary>Process out-of-band data.</summary>
		// Token: 0x04001A18 RID: 6680
		OutOfBand = 1,
		/// <summary>Peek at the incoming message.</summary>
		// Token: 0x04001A19 RID: 6681
		Peek = 2,
		/// <summary>Send without using routing tables.</summary>
		// Token: 0x04001A1A RID: 6682
		DontRoute = 4,
		/// <summary>Provides a standard value for the number of WSABUF structures that are used to send and receive data. This value is not used or supported on .NET Framework 4.5.</summary>
		// Token: 0x04001A1B RID: 6683
		MaxIOVectorLength = 16,
		/// <summary>The message was too large to fit into the specified buffer and was truncated.</summary>
		// Token: 0x04001A1C RID: 6684
		Truncated = 256,
		/// <summary>Indicates that the control data did not fit into an internal 64-KB buffer and was truncated.</summary>
		// Token: 0x04001A1D RID: 6685
		ControlDataTruncated = 512,
		/// <summary>Indicates a broadcast packet.</summary>
		// Token: 0x04001A1E RID: 6686
		Broadcast = 1024,
		/// <summary>Indicates a multicast packet.</summary>
		// Token: 0x04001A1F RID: 6687
		Multicast = 2048,
		/// <summary>Partial send or receive for message.</summary>
		// Token: 0x04001A20 RID: 6688
		Partial = 32768
	}
}
