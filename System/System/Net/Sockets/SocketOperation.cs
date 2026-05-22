using System;

namespace System.Net.Sockets
{
	// Token: 0x020005DD RID: 1501
	internal enum SocketOperation
	{
		// Token: 0x04001AA0 RID: 6816
		Accept,
		// Token: 0x04001AA1 RID: 6817
		Connect,
		// Token: 0x04001AA2 RID: 6818
		Receive,
		// Token: 0x04001AA3 RID: 6819
		ReceiveFrom,
		// Token: 0x04001AA4 RID: 6820
		Send,
		// Token: 0x04001AA5 RID: 6821
		SendTo,
		// Token: 0x04001AA6 RID: 6822
		RecvJustCallback,
		// Token: 0x04001AA7 RID: 6823
		SendJustCallback,
		// Token: 0x04001AA8 RID: 6824
		Disconnect,
		// Token: 0x04001AA9 RID: 6825
		AcceptReceive,
		// Token: 0x04001AAA RID: 6826
		ReceiveGeneric,
		// Token: 0x04001AAB RID: 6827
		SendGeneric
	}
}
