using System;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x020000E2 RID: 226
	internal struct TypeDispatchData : IDisposable
	{
		// Token: 0x06000541 RID: 1345 RVA: 0x0000D911 File Offset: 0x0000BB11
		public void Dispose()
		{
			this.changed = null;
			this.changedID.Dispose();
			this.destroyedID.Dispose();
		}

		// Token: 0x04000477 RID: 1143
		public Object[] changed;

		// Token: 0x04000478 RID: 1144
		public NativeArray<int> changedID;

		// Token: 0x04000479 RID: 1145
		public NativeArray<int> destroyedID;
	}
}
