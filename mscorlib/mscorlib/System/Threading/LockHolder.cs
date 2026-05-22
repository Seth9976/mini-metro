using System;
using System.Runtime.CompilerServices;

namespace System.Threading
{
	// Token: 0x0200022D RID: 557
	[ReflectionBlocked]
	public struct LockHolder : IDisposable
	{
		// Token: 0x06001446 RID: 5190 RVA: 0x00051E48 File Offset: 0x00050048
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static LockHolder Hold(Lock l)
		{
			l.Acquire();
			LockHolder lockHolder;
			lockHolder._lock = l;
			return lockHolder;
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x00051E64 File Offset: 0x00050064
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
			this._lock.Release();
		}

		// Token: 0x04000A75 RID: 2677
		private Lock _lock;
	}
}
