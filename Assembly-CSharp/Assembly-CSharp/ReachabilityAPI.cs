using System;
using System.Runtime.InteropServices;

// Token: 0x02000295 RID: 661
public class ReachabilityAPI
{
	// Token: 0x02000296 RID: 662
	// (Invoke) Token: 0x06001CF0 RID: 7408
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void SignalDelegate(bool reachable);

	// Token: 0x02000297 RID: 663
	// (Invoke) Token: 0x06001CF4 RID: 7412
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void LogDelegate();
}
