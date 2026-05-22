using System;

namespace System.Threading.Tasks.Sources
{
	// Token: 0x020002C7 RID: 711
	public interface IValueTaskSource<out TResult>
	{
		// Token: 0x060018EE RID: 6382
		ValueTaskSourceStatus GetStatus(short token);

		// Token: 0x060018EF RID: 6383
		void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags);

		// Token: 0x060018F0 RID: 6384
		TResult GetResult(short token);
	}
}
