using System;

namespace System.Net
{
	// Token: 0x020003D2 RID: 978
	internal static class GlobalSSPI
	{
		// Token: 0x04000E58 RID: 3672
		internal static readonly SSPIInterface SSPIAuth = new SSPIAuthType();

		// Token: 0x04000E59 RID: 3673
		internal static readonly SSPIInterface SSPISecureChannel = new SSPISecureChannelType();
	}
}
