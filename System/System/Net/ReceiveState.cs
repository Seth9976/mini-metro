using System;

namespace System.Net
{
	// Token: 0x02000409 RID: 1033
	internal class ReceiveState
	{
		// Token: 0x06001ACB RID: 6859 RVA: 0x0006B980 File Offset: 0x00069B80
		internal ReceiveState(CommandStream connection)
		{
			this.Connection = connection;
			this.Resp = new ResponseDescription();
			this.Buffer = new byte[1024];
			this.ValidThrough = 0;
		}

		// Token: 0x04000FB4 RID: 4020
		private const int bufferSize = 1024;

		// Token: 0x04000FB5 RID: 4021
		internal ResponseDescription Resp;

		// Token: 0x04000FB6 RID: 4022
		internal int ValidThrough;

		// Token: 0x04000FB7 RID: 4023
		internal byte[] Buffer;

		// Token: 0x04000FB8 RID: 4024
		internal CommandStream Connection;
	}
}
