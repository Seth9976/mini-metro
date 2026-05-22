using System;

namespace System.Threading
{
	// Token: 0x02000227 RID: 551
	internal struct CancellationCallbackCoreWorkArguments
	{
		// Token: 0x06001435 RID: 5173 RVA: 0x00051B2C File Offset: 0x0004FD2C
		public CancellationCallbackCoreWorkArguments(SparselyPopulatedArrayFragment<CancellationCallbackInfo> currArrayFragment, int currArrayIndex)
		{
			this._currArrayFragment = currArrayFragment;
			this._currArrayIndex = currArrayIndex;
		}

		// Token: 0x04000A65 RID: 2661
		internal SparselyPopulatedArrayFragment<CancellationCallbackInfo> _currArrayFragment;

		// Token: 0x04000A66 RID: 2662
		internal int _currArrayIndex;
	}
}
