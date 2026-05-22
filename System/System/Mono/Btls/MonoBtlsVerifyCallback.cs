using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000BB RID: 187
	// (Invoke) Token: 0x0600031B RID: 795
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate int MonoBtlsVerifyCallback(MonoBtlsX509StoreCtx ctx);
}
