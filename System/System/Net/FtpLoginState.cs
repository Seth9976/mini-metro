using System;

namespace System.Net
{
	// Token: 0x0200040A RID: 1034
	internal enum FtpLoginState : byte
	{
		// Token: 0x04000FBA RID: 4026
		NotLoggedIn,
		// Token: 0x04000FBB RID: 4027
		LoggedIn,
		// Token: 0x04000FBC RID: 4028
		LoggedInButNeedsRelogin,
		// Token: 0x04000FBD RID: 4029
		ReloginFailed
	}
}
