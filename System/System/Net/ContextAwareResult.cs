using System;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Threading;

namespace System.Net
{
	// Token: 0x020003DF RID: 991
	internal class ContextAwareResult : LazyAsyncResult
	{
		// Token: 0x06001988 RID: 6536 RVA: 0x000666A6 File Offset: 0x000648A6
		private void SafeCaptureIdentity()
		{
			this._windowsIdentity = WindowsIdentity.GetCurrent();
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x000666B4 File Offset: 0x000648B4
		internal WindowsIdentity Identity
		{
			get
			{
				if (base.InternalPeekCompleted)
				{
					if ((this._flags & ContextAwareResult.StateFlags.ThreadSafeContextCopy) == ContextAwareResult.StateFlags.None)
					{
						NetEventSource.Fail(this, "Called on completed result.", "Identity");
					}
					throw new InvalidOperationException("This operation cannot be performed on a completed asynchronous result object.");
				}
				if (this._windowsIdentity != null)
				{
					return this._windowsIdentity;
				}
				if ((this._flags & ContextAwareResult.StateFlags.CaptureIdentity) == ContextAwareResult.StateFlags.None)
				{
					NetEventSource.Fail(this, "No identity captured - specify captureIdentity.", "Identity");
				}
				if ((this._flags & ContextAwareResult.StateFlags.PostBlockFinished) == ContextAwareResult.StateFlags.None)
				{
					if (this._lock == null)
					{
						NetEventSource.Fail(this, "Must lock (StartPostingAsyncOp()) { ... FinishPostingAsyncOp(); } when calling Identity (unless it's only called after FinishPostingAsyncOp).", "Identity");
					}
					object @lock = this._lock;
					lock (@lock)
					{
					}
				}
				if (base.InternalPeekCompleted)
				{
					if ((this._flags & ContextAwareResult.StateFlags.ThreadSafeContextCopy) == ContextAwareResult.StateFlags.None)
					{
						NetEventSource.Fail(this, "Result became completed during call.", "Identity");
					}
					throw new InvalidOperationException("This operation cannot be performed on a completed asynchronous result object.");
				}
				return this._windowsIdentity;
			}
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x0006679C File Offset: 0x0006499C
		private void CleanupInternal()
		{
			if (this._windowsIdentity != null)
			{
				this._windowsIdentity.Dispose();
				this._windowsIdentity = null;
			}
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x000667B8 File Offset: 0x000649B8
		internal ContextAwareResult(object myObject, object myState, AsyncCallback myCallBack)
			: this(false, false, myObject, myState, myCallBack)
		{
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x000667C5 File Offset: 0x000649C5
		internal ContextAwareResult(bool captureIdentity, bool forceCaptureContext, object myObject, object myState, AsyncCallback myCallBack)
			: this(captureIdentity, forceCaptureContext, false, myObject, myState, myCallBack)
		{
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x000667D5 File Offset: 0x000649D5
		internal ContextAwareResult(bool captureIdentity, bool forceCaptureContext, bool threadSafeContextCopy, object myObject, object myState, AsyncCallback myCallBack)
			: base(myObject, myState, myCallBack)
		{
			if (forceCaptureContext)
			{
				this._flags = ContextAwareResult.StateFlags.CaptureContext;
			}
			if (captureIdentity)
			{
				this._flags |= ContextAwareResult.StateFlags.CaptureIdentity;
			}
			if (threadSafeContextCopy)
			{
				this._flags |= ContextAwareResult.StateFlags.ThreadSafeContextCopy;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x00066810 File Offset: 0x00064A10
		internal ExecutionContext ContextCopy
		{
			get
			{
				if (base.InternalPeekCompleted)
				{
					if ((this._flags & ContextAwareResult.StateFlags.ThreadSafeContextCopy) == ContextAwareResult.StateFlags.None)
					{
						NetEventSource.Fail(this, "Called on completed result.", "ContextCopy");
					}
					throw new InvalidOperationException("This operation cannot be performed on a completed asynchronous result object.");
				}
				ExecutionContext context = this._context;
				if (context != null)
				{
					return context;
				}
				if (base.AsyncCallback == null && (this._flags & ContextAwareResult.StateFlags.CaptureContext) == ContextAwareResult.StateFlags.None)
				{
					NetEventSource.Fail(this, "No context captured - specify a callback or forceCaptureContext.", "ContextCopy");
				}
				if ((this._flags & ContextAwareResult.StateFlags.PostBlockFinished) == ContextAwareResult.StateFlags.None)
				{
					if (this._lock == null)
					{
						NetEventSource.Fail(this, "Must lock (StartPostingAsyncOp()) { ... FinishPostingAsyncOp(); } when calling ContextCopy (unless it's only called after FinishPostingAsyncOp).", "ContextCopy");
					}
					object @lock = this._lock;
					lock (@lock)
					{
					}
				}
				if (base.InternalPeekCompleted)
				{
					if ((this._flags & ContextAwareResult.StateFlags.ThreadSafeContextCopy) == ContextAwareResult.StateFlags.None)
					{
						NetEventSource.Fail(this, "Result became completed during call.", "ContextCopy");
					}
					throw new InvalidOperationException("This operation cannot be performed on a completed asynchronous result object.");
				}
				return this._context;
			}
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x00066900 File Offset: 0x00064B00
		internal object StartPostingAsyncOp()
		{
			return this.StartPostingAsyncOp(true);
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00066909 File Offset: 0x00064B09
		internal object StartPostingAsyncOp(bool lockCapture)
		{
			if (base.InternalPeekCompleted)
			{
				NetEventSource.Fail(this, "Called on completed result.", "StartPostingAsyncOp");
			}
			this._lock = (lockCapture ? new object() : null);
			this._flags |= ContextAwareResult.StateFlags.PostBlockStarted;
			return this._lock;
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x00066948 File Offset: 0x00064B48
		internal bool FinishPostingAsyncOp()
		{
			if ((this._flags & (ContextAwareResult.StateFlags.PostBlockStarted | ContextAwareResult.StateFlags.PostBlockFinished)) != ContextAwareResult.StateFlags.PostBlockStarted)
			{
				return false;
			}
			this._flags |= ContextAwareResult.StateFlags.PostBlockFinished;
			ExecutionContext executionContext = null;
			return this.CaptureOrComplete(ref executionContext, false);
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00066980 File Offset: 0x00064B80
		internal bool FinishPostingAsyncOp(ref CallbackClosure closure)
		{
			if ((this._flags & (ContextAwareResult.StateFlags.PostBlockStarted | ContextAwareResult.StateFlags.PostBlockFinished)) != ContextAwareResult.StateFlags.PostBlockStarted)
			{
				return false;
			}
			this._flags |= ContextAwareResult.StateFlags.PostBlockFinished;
			CallbackClosure callbackClosure = closure;
			ExecutionContext executionContext;
			if (callbackClosure == null)
			{
				executionContext = null;
			}
			else if (!callbackClosure.IsCompatible(base.AsyncCallback))
			{
				closure = null;
				executionContext = null;
			}
			else
			{
				base.AsyncCallback = callbackClosure.AsyncCallback;
				executionContext = callbackClosure.Context;
			}
			bool flag = this.CaptureOrComplete(ref executionContext, true);
			if (closure == null && base.AsyncCallback != null && executionContext != null)
			{
				closure = new CallbackClosure(executionContext, base.AsyncCallback);
			}
			return flag;
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x00066A02 File Offset: 0x00064C02
		protected override void Cleanup()
		{
			base.Cleanup();
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, null, "Cleanup");
			}
			this.CleanupInternal();
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x00066A24 File Offset: 0x00064C24
		private bool CaptureOrComplete(ref ExecutionContext cachedContext, bool returnContext)
		{
			if ((this._flags & ContextAwareResult.StateFlags.PostBlockStarted) == ContextAwareResult.StateFlags.None)
			{
				NetEventSource.Fail(this, "Called without calling StartPostingAsyncOp.", "CaptureOrComplete");
			}
			bool flag = base.AsyncCallback != null || (this._flags & ContextAwareResult.StateFlags.CaptureContext) > ContextAwareResult.StateFlags.None;
			if ((this._flags & ContextAwareResult.StateFlags.CaptureIdentity) != ContextAwareResult.StateFlags.None && !base.InternalPeekCompleted && !flag)
			{
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, "starting identity capture", "CaptureOrComplete");
				}
				this.SafeCaptureIdentity();
			}
			if (flag && !base.InternalPeekCompleted)
			{
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, "starting capture", "CaptureOrComplete");
				}
				if (cachedContext == null)
				{
					cachedContext = ExecutionContext.Capture();
				}
				if (cachedContext != null)
				{
					if (!returnContext)
					{
						this._context = cachedContext;
						cachedContext = null;
					}
					else
					{
						this._context = cachedContext;
					}
				}
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, FormattableStringFactory.Create("_context:{0}", new object[] { this._context }), "CaptureOrComplete");
				}
			}
			else
			{
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, "Skipping capture", "CaptureOrComplete");
				}
				cachedContext = null;
				if (base.AsyncCallback != null && !base.CompletedSynchronously)
				{
					NetEventSource.Fail(this, "Didn't capture context, but didn't complete synchronously!", "CaptureOrComplete");
				}
			}
			if (base.CompletedSynchronously)
			{
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, "Completing synchronously", "CaptureOrComplete");
				}
				base.Complete(IntPtr.Zero);
				return true;
			}
			return false;
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00066B78 File Offset: 0x00064D78
		protected override void Complete(IntPtr userToken)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, FormattableStringFactory.Create("_context(set):{0} userToken:{1}", new object[]
				{
					this._context != null,
					userToken
				}), "Complete");
			}
			if ((this._flags & ContextAwareResult.StateFlags.PostBlockStarted) == ContextAwareResult.StateFlags.None)
			{
				base.Complete(userToken);
				return;
			}
			if (base.CompletedSynchronously)
			{
				return;
			}
			ExecutionContext context = this._context;
			if (userToken != IntPtr.Zero || context == null)
			{
				base.Complete(userToken);
				return;
			}
			ExecutionContext.Run(context, delegate(object s)
			{
				((ContextAwareResult)s).CompleteCallback();
			}, this);
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x00066C25 File Offset: 0x00064E25
		private void CompleteCallback()
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, "Context set, calling callback.", "CompleteCallback");
			}
			base.Complete(IntPtr.Zero);
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x00002882 File Offset: 0x00000A82
		internal virtual EndPoint RemoteEndPoint
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04000E81 RID: 3713
		private WindowsIdentity _windowsIdentity;

		// Token: 0x04000E82 RID: 3714
		private volatile ExecutionContext _context;

		// Token: 0x04000E83 RID: 3715
		private object _lock;

		// Token: 0x04000E84 RID: 3716
		private ContextAwareResult.StateFlags _flags;

		// Token: 0x020003E0 RID: 992
		[Flags]
		private enum StateFlags : byte
		{
			// Token: 0x04000E86 RID: 3718
			None = 0,
			// Token: 0x04000E87 RID: 3719
			CaptureIdentity = 1,
			// Token: 0x04000E88 RID: 3720
			CaptureContext = 2,
			// Token: 0x04000E89 RID: 3721
			ThreadSafeContextCopy = 4,
			// Token: 0x04000E8A RID: 3722
			PostBlockStarted = 8,
			// Token: 0x04000E8B RID: 3723
			PostBlockFinished = 16
		}
	}
}
