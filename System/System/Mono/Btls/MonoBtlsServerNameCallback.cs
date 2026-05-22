using System;
using System.Runtime.InteropServices;

namespace Mono.Btls
{
	// Token: 0x020000BD RID: 189
	// (Invoke) Token: 0x0600031F RID: 799
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate int MonoBtlsServerNameCallback();
}
