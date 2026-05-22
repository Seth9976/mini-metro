using System;

namespace System.Threading.Tasks.Sources
{
	// Token: 0x020002C6 RID: 710
	public interface IValueTaskSource
	{
		// Token: 0x060018EB RID: 6379
		ValueTaskSourceStatus GetStatus(short token);

		// Token: 0x060018EC RID: 6380
		void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags);

		// Token: 0x060018ED RID: 6381
		void GetResult(short token);
	}
}
