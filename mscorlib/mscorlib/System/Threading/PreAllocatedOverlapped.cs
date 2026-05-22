using System;

namespace System.Threading
{
	// Token: 0x02000233 RID: 563
	public sealed class PreAllocatedOverlapped : IDisposable, IDeferredDisposable
	{
		// Token: 0x06001467 RID: 5223 RVA: 0x000110EC File Offset: 0x0000F2EC
		static PreAllocatedOverlapped()
		{
			if (!Environment.IsRunningOnWindows)
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00052647 File Offset: 0x00050847
		[CLSCompliant(false)]
		public PreAllocatedOverlapped(IOCompletionCallback callback, object state, object pinData)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this._overlapped = Win32ThreadPoolNativeOverlapped.Allocate(callback, state, pinData, this);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0005266C File Offset: 0x0005086C
		internal bool AddRef()
		{
			return this._lifetime.AddRef(this);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0005267A File Offset: 0x0005087A
		internal void Release()
		{
			this._lifetime.Release(this);
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x00052688 File Offset: 0x00050888
		public void Dispose()
		{
			this._lifetime.Dispose(this);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0005269C File Offset: 0x0005089C
		~PreAllocatedOverlapped()
		{
			if (!Environment.HasShutdownStarted)
			{
				this.Dispose();
			}
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000526D0 File Offset: 0x000508D0
		unsafe void IDeferredDisposable.OnFinalRelease(bool disposed)
		{
			if (this._overlapped != null)
			{
				if (disposed)
				{
					Win32ThreadPoolNativeOverlapped.Free(this._overlapped);
					return;
				}
				*Win32ThreadPoolNativeOverlapped.ToNativeOverlapped(this._overlapped) = default(NativeOverlapped);
			}
		}

		// Token: 0x04000A8D RID: 2701
		internal unsafe readonly Win32ThreadPoolNativeOverlapped* _overlapped;

		// Token: 0x04000A8E RID: 2702
		private DeferredDisposableLifetime<PreAllocatedOverlapped> _lifetime;
	}
}
