using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000286 RID: 646
	internal static class TaskToApm
	{
		// Token: 0x0600176E RID: 5998 RVA: 0x00059F5C File Offset: 0x0005815C
		public static IAsyncResult Begin(Task task, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult;
			if (task.IsCompleted)
			{
				asyncResult = new TaskToApm.TaskWrapperAsyncResult(task, state, true);
				if (callback != null)
				{
					callback(asyncResult);
				}
			}
			else
			{
				IAsyncResult asyncResult3;
				if (task.AsyncState != state)
				{
					IAsyncResult asyncResult2 = new TaskToApm.TaskWrapperAsyncResult(task, state, false);
					asyncResult3 = asyncResult2;
				}
				else
				{
					asyncResult3 = task;
				}
				asyncResult = asyncResult3;
				if (callback != null)
				{
					TaskToApm.InvokeCallbackWhenTaskCompletes(task, callback, asyncResult);
				}
			}
			return asyncResult;
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00059FAC File Offset: 0x000581AC
		public static void End(IAsyncResult asyncResult)
		{
			TaskToApm.TaskWrapperAsyncResult taskWrapperAsyncResult = asyncResult as TaskToApm.TaskWrapperAsyncResult;
			Task task;
			if (taskWrapperAsyncResult != null)
			{
				task = taskWrapperAsyncResult.Task;
			}
			else
			{
				task = asyncResult as Task;
			}
			if (task == null)
			{
				throw new ArgumentNullException();
			}
			task.GetAwaiter().GetResult();
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00059FEC File Offset: 0x000581EC
		public static TResult End<TResult>(IAsyncResult asyncResult)
		{
			TaskToApm.TaskWrapperAsyncResult taskWrapperAsyncResult = asyncResult as TaskToApm.TaskWrapperAsyncResult;
			Task<TResult> task;
			if (taskWrapperAsyncResult != null)
			{
				task = taskWrapperAsyncResult.Task as Task<TResult>;
			}
			else
			{
				task = asyncResult as Task<TResult>;
			}
			if (task == null)
			{
				throw new ArgumentNullException();
			}
			return task.GetAwaiter().GetResult();
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0005A030 File Offset: 0x00058230
		private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult)
		{
			antecedent.ConfigureAwait(false).GetAwaiter().OnCompleted(delegate
			{
				callback(asyncResult);
			});
		}

		// Token: 0x02000287 RID: 647
		private sealed class TaskWrapperAsyncResult : IAsyncResult
		{
			// Token: 0x06001772 RID: 6002 RVA: 0x0005A074 File Offset: 0x00058274
			internal TaskWrapperAsyncResult(Task task, object state, bool completedSynchronously)
			{
				this.Task = task;
				this._state = state;
				this._completedSynchronously = completedSynchronously;
			}

			// Token: 0x1700026F RID: 623
			// (get) Token: 0x06001773 RID: 6003 RVA: 0x0005A091 File Offset: 0x00058291
			object IAsyncResult.AsyncState
			{
				get
				{
					return this._state;
				}
			}

			// Token: 0x17000270 RID: 624
			// (get) Token: 0x06001774 RID: 6004 RVA: 0x0005A099 File Offset: 0x00058299
			bool IAsyncResult.CompletedSynchronously
			{
				get
				{
					return this._completedSynchronously;
				}
			}

			// Token: 0x17000271 RID: 625
			// (get) Token: 0x06001775 RID: 6005 RVA: 0x0005A0A1 File Offset: 0x000582A1
			bool IAsyncResult.IsCompleted
			{
				get
				{
					return this.Task.IsCompleted;
				}
			}

			// Token: 0x17000272 RID: 626
			// (get) Token: 0x06001776 RID: 6006 RVA: 0x0005A0AE File Offset: 0x000582AE
			WaitHandle IAsyncResult.AsyncWaitHandle
			{
				get
				{
					return ((IAsyncResult)this.Task).AsyncWaitHandle;
				}
			}

			// Token: 0x04000BA0 RID: 2976
			internal readonly Task Task;

			// Token: 0x04000BA1 RID: 2977
			private readonly object _state;

			// Token: 0x04000BA2 RID: 2978
			private readonly bool _completedSynchronously;
		}
	}
}
