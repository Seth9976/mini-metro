using System;

namespace Steamworks
{
	// Token: 0x02000178 RID: 376
	public abstract class CallResult
	{
		// Token: 0x0600089F RID: 2207
		internal abstract Type GetCallbackType();

		// Token: 0x060008A0 RID: 2208
		internal abstract void OnRunCallResult(IntPtr pvParam, bool bFailed, ulong hSteamAPICall);

		// Token: 0x060008A1 RID: 2209
		internal abstract void SetUnregistered();
	}
}
