using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020005A4 RID: 1444
	internal static class AsyncTaskCache
	{
		// Token: 0x06002BBC RID: 11196 RVA: 0x000AB120 File Offset: 0x000A9320
		private static Task<int>[] CreateInt32Tasks()
		{
			Task<int>[] array = new Task<int>[10];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = AsyncTaskCache.CreateCacheableTask<int>(i + -1);
			}
			return array;
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x000AB150 File Offset: 0x000A9350
		internal static Task<TResult> CreateCacheableTask<TResult>(TResult result)
		{
			return new Task<TResult>(false, result, (TaskCreationOptions)16384, default(CancellationToken));
		}

		// Token: 0x040016C4 RID: 5828
		internal static readonly Task<bool> TrueTask = AsyncTaskCache.CreateCacheableTask<bool>(true);

		// Token: 0x040016C5 RID: 5829
		internal static readonly Task<bool> FalseTask = AsyncTaskCache.CreateCacheableTask<bool>(false);

		// Token: 0x040016C6 RID: 5830
		internal static readonly Task<int>[] Int32Tasks = AsyncTaskCache.CreateInt32Tasks();
	}
}
