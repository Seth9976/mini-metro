using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000577 RID: 1399
	[StructLayout(3)]
	public struct AsyncValueTaskMethodBuilder
	{
		// Token: 0x04001698 RID: 5784
		private AsyncTaskMethodBuilder _methodBuilder;

		// Token: 0x04001699 RID: 5785
		private bool _haveResult;

		// Token: 0x0400169A RID: 5786
		private bool _useBuilder;
	}
}
