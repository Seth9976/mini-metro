using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000BC RID: 188
	// (Invoke) Token: 0x0600031D RID: 797
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate int MonoBtlsSelectCallback(string[] acceptableIssuers);
}
