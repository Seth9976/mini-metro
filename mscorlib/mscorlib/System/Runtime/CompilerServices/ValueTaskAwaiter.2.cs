using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000598 RID: 1432
	public readonly struct ValueTaskAwaiter<TResult> : ICriticalNotifyCompletion
	{
		// Token: 0x06002B81 RID: 11137 RVA: 0x000AA611 File Offset: 0x000A8811
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ValueTaskAwaiter(ValueTask<TResult> value)
		{
			this._value = value;
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x000AA61A File Offset: 0x000A881A
		public bool IsCompleted
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._value.IsCompleted;
			}
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000AA627 File Offset: 0x000A8827
		[StackTraceHidden]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TResult GetResult()
		{
			return this._value.Result;
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x000AA634 File Offset: 0x000A8834
		public void UnsafeOnCompleted(Action continuation)
		{
			object obj = this._value._obj;
			Task<TResult> task = obj as Task<TResult>;
			if (task != null)
			{
				task.GetAwaiter().UnsafeOnCompleted(continuation);
				return;
			}
			if (obj != null)
			{
				Unsafe.As<IValueTaskSource<TResult>>(obj).OnCompleted(ValueTaskAwaiter.s_invokeActionDelegate, continuation, this._value._token, ValueTaskSourceOnCompletedFlags.UseSchedulingContext);
				return;
			}
			ValueTask.CompletedTask.GetAwaiter().UnsafeOnCompleted(continuation);
		}

		// Token: 0x040016B1 RID: 5809
		private readonly ValueTask<TResult> _value;
	}
}
