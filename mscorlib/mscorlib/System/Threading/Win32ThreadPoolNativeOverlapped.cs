using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x02000230 RID: 560
	internal struct Win32ThreadPoolNativeOverlapped
	{
		// Token: 0x0600145A RID: 5210 RVA: 0x000110EC File Offset: 0x0000F2EC
		static Win32ThreadPoolNativeOverlapped()
		{
			if (!Environment.IsRunningOnWindows)
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x00052214 File Offset: 0x00050414
		internal Win32ThreadPoolNativeOverlapped.OverlappedData Data
		{
			get
			{
				return Win32ThreadPoolNativeOverlapped.s_dataArray[this._dataIndex];
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00052224 File Offset: 0x00050424
		internal unsafe static Win32ThreadPoolNativeOverlapped* Allocate(IOCompletionCallback callback, object state, object pinData, PreAllocatedOverlapped preAllocated)
		{
			Win32ThreadPoolNativeOverlapped* ptr = Win32ThreadPoolNativeOverlapped.AllocateNew();
			try
			{
				ptr->SetData(callback, state, pinData, preAllocated);
			}
			catch
			{
				Win32ThreadPoolNativeOverlapped.Free(ptr);
				throw;
			}
			return ptr;
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00052260 File Offset: 0x00050460
		private unsafe static Win32ThreadPoolNativeOverlapped* AllocateNew()
		{
			IntPtr intPtr;
			Win32ThreadPoolNativeOverlapped* ptr;
			while ((intPtr = Volatile.Read(ref Win32ThreadPoolNativeOverlapped.s_freeList)) != IntPtr.Zero)
			{
				ptr = (Win32ThreadPoolNativeOverlapped*)(void*)intPtr;
				if (!(Interlocked.CompareExchange(ref Win32ThreadPoolNativeOverlapped.s_freeList, ptr->_nextFree, intPtr) != intPtr))
				{
					ptr->_nextFree = IntPtr.Zero;
					return ptr;
				}
			}
			ptr = (Win32ThreadPoolNativeOverlapped*)(void*)Interop.MemAlloc((UIntPtr)((ulong)((long)sizeof(Win32ThreadPoolNativeOverlapped))));
			*ptr = default(Win32ThreadPoolNativeOverlapped);
			Win32ThreadPoolNativeOverlapped.OverlappedData overlappedData = new Win32ThreadPoolNativeOverlapped.OverlappedData();
			int num = Interlocked.Increment(ref Win32ThreadPoolNativeOverlapped.s_dataCount) - 1;
			if (num < 0)
			{
				Environment.FailFast("Too many outstanding Win32ThreadPoolNativeOverlapped instances");
			}
			for (;;)
			{
				Win32ThreadPoolNativeOverlapped.OverlappedData[] array = Volatile.Read<Win32ThreadPoolNativeOverlapped.OverlappedData[]>(ref Win32ThreadPoolNativeOverlapped.s_dataArray);
				int num2 = ((array == null) ? 0 : array.Length);
				if (num2 <= num)
				{
					int i = num2;
					if (i == 0)
					{
						i = 128;
					}
					while (i <= num)
					{
						i = i * 3 / 2;
					}
					Win32ThreadPoolNativeOverlapped.OverlappedData[] array2 = array;
					Array.Resize<Win32ThreadPoolNativeOverlapped.OverlappedData>(ref array2, i);
					if (Interlocked.CompareExchange<Win32ThreadPoolNativeOverlapped.OverlappedData[]>(ref Win32ThreadPoolNativeOverlapped.s_dataArray, array2, array) != array)
					{
						continue;
					}
					array = array2;
				}
				if (Win32ThreadPoolNativeOverlapped.s_dataArray[num] != null)
				{
					break;
				}
				Interlocked.Exchange<Win32ThreadPoolNativeOverlapped.OverlappedData>(ref array[num], overlappedData);
			}
			ptr->_dataIndex = num;
			return ptr;
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00052374 File Offset: 0x00050574
		private void SetData(IOCompletionCallback callback, object state, object pinData, PreAllocatedOverlapped preAllocated)
		{
			Win32ThreadPoolNativeOverlapped.OverlappedData data = this.Data;
			data._callback = callback;
			data._state = state;
			data._executionContext = ExecutionContext.Capture();
			data._preAllocated = preAllocated;
			if (pinData != null)
			{
				object[] array = pinData as object[];
				if (array != null && array.GetType() == typeof(object[]))
				{
					if (data._pinnedData == null || data._pinnedData.Length < array.Length)
					{
						Array.Resize<GCHandle>(ref data._pinnedData, array.Length);
					}
					for (int i = 0; i < array.Length; i++)
					{
						if (!data._pinnedData[i].IsAllocated)
						{
							data._pinnedData[i] = GCHandle.Alloc(array[i], GCHandleType.Pinned);
						}
						else
						{
							data._pinnedData[i].Target = array[i];
						}
					}
					return;
				}
				if (data._pinnedData == null)
				{
					data._pinnedData = new GCHandle[1];
				}
				if (!data._pinnedData[0].IsAllocated)
				{
					data._pinnedData[0] = GCHandle.Alloc(pinData, GCHandleType.Pinned);
					return;
				}
				data._pinnedData[0].Target = pinData;
			}
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x00052490 File Offset: 0x00050690
		internal unsafe static void Free(Win32ThreadPoolNativeOverlapped* overlapped)
		{
			overlapped->Data.Reset();
			overlapped->_overlapped = default(NativeOverlapped);
			IntPtr intPtr;
			do
			{
				intPtr = Volatile.Read(ref Win32ThreadPoolNativeOverlapped.s_freeList);
				overlapped->_nextFree = intPtr;
			}
			while (!(Interlocked.CompareExchange(ref Win32ThreadPoolNativeOverlapped.s_freeList, (IntPtr)((void*)overlapped), intPtr) == intPtr));
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x000025B1 File Offset: 0x000007B1
		internal unsafe static NativeOverlapped* ToNativeOverlapped(Win32ThreadPoolNativeOverlapped* overlapped)
		{
			return (NativeOverlapped*)overlapped;
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x000025B1 File Offset: 0x000007B1
		internal unsafe static Win32ThreadPoolNativeOverlapped* FromNativeOverlapped(NativeOverlapped* overlapped)
		{
			return (Win32ThreadPoolNativeOverlapped*)overlapped;
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000524E0 File Offset: 0x000506E0
		internal unsafe static void CompleteWithCallback(uint errorCode, uint bytesWritten, Win32ThreadPoolNativeOverlapped* overlapped)
		{
			Win32ThreadPoolNativeOverlapped.OverlappedData data = overlapped->Data;
			data._completed = true;
			if (data._executionContext == null)
			{
				data._callback(errorCode, bytesWritten, Win32ThreadPoolNativeOverlapped.ToNativeOverlapped(overlapped));
				return;
			}
			ContextCallback contextCallback = Win32ThreadPoolNativeOverlapped.s_executionContextCallback;
			if (contextCallback == null)
			{
				contextCallback = (Win32ThreadPoolNativeOverlapped.s_executionContextCallback = new ContextCallback(Win32ThreadPoolNativeOverlapped.OnExecutionContextCallback));
			}
			Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs executionContextCallbackArgs = Win32ThreadPoolNativeOverlapped.t_executionContextCallbackArgs;
			if (executionContextCallbackArgs == null)
			{
				executionContextCallbackArgs = new Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs();
			}
			Win32ThreadPoolNativeOverlapped.t_executionContextCallbackArgs = null;
			executionContextCallbackArgs._errorCode = errorCode;
			executionContextCallbackArgs._bytesWritten = bytesWritten;
			executionContextCallbackArgs._overlapped = overlapped;
			executionContextCallbackArgs._data = data;
			ExecutionContext.Run(data._executionContext, contextCallback, executionContextCallbackArgs);
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x00052574 File Offset: 0x00050774
		private unsafe static void OnExecutionContextCallback(object state)
		{
			Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs executionContextCallbackArgs = (Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs)state;
			uint errorCode = executionContextCallbackArgs._errorCode;
			uint bytesWritten = executionContextCallbackArgs._bytesWritten;
			Win32ThreadPoolNativeOverlapped* overlapped = executionContextCallbackArgs._overlapped;
			Win32ThreadPoolNativeOverlapped.OverlappedData data = executionContextCallbackArgs._data;
			executionContextCallbackArgs._data = null;
			Win32ThreadPoolNativeOverlapped.t_executionContextCallbackArgs = executionContextCallbackArgs;
			data._callback(errorCode, bytesWritten, Win32ThreadPoolNativeOverlapped.ToNativeOverlapped(overlapped));
		}

		// Token: 0x04000A7A RID: 2682
		[ThreadStatic]
		private static Win32ThreadPoolNativeOverlapped.ExecutionContextCallbackArgs t_executionContextCallbackArgs;

		// Token: 0x04000A7B RID: 2683
		private static ContextCallback s_executionContextCallback;

		// Token: 0x04000A7C RID: 2684
		private static Win32ThreadPoolNativeOverlapped.OverlappedData[] s_dataArray;

		// Token: 0x04000A7D RID: 2685
		private static int s_dataCount;

		// Token: 0x04000A7E RID: 2686
		private static IntPtr s_freeList;

		// Token: 0x04000A7F RID: 2687
		private NativeOverlapped _overlapped;

		// Token: 0x04000A80 RID: 2688
		private IntPtr _nextFree;

		// Token: 0x04000A81 RID: 2689
		private int _dataIndex;

		// Token: 0x02000231 RID: 561
		private class ExecutionContextCallbackArgs
		{
			// Token: 0x04000A82 RID: 2690
			internal uint _errorCode;

			// Token: 0x04000A83 RID: 2691
			internal uint _bytesWritten;

			// Token: 0x04000A84 RID: 2692
			internal unsafe Win32ThreadPoolNativeOverlapped* _overlapped;

			// Token: 0x04000A85 RID: 2693
			internal Win32ThreadPoolNativeOverlapped.OverlappedData _data;
		}

		// Token: 0x02000232 RID: 562
		internal class OverlappedData
		{
			// Token: 0x06001465 RID: 5221 RVA: 0x000525C4 File Offset: 0x000507C4
			internal void Reset()
			{
				if (this._pinnedData != null)
				{
					for (int i = 0; i < this._pinnedData.Length; i++)
					{
						if (this._pinnedData[i].IsAllocated && this._pinnedData[i].Target != null)
						{
							this._pinnedData[i].Target = null;
						}
					}
				}
				this._callback = null;
				this._state = null;
				this._executionContext = null;
				this._completed = false;
				this._preAllocated = null;
			}

			// Token: 0x04000A86 RID: 2694
			internal GCHandle[] _pinnedData;

			// Token: 0x04000A87 RID: 2695
			internal IOCompletionCallback _callback;

			// Token: 0x04000A88 RID: 2696
			internal object _state;

			// Token: 0x04000A89 RID: 2697
			internal ExecutionContext _executionContext;

			// Token: 0x04000A8A RID: 2698
			internal ThreadPoolBoundHandle _boundHandle;

			// Token: 0x04000A8B RID: 2699
			internal PreAllocatedOverlapped _preAllocated;

			// Token: 0x04000A8C RID: 2700
			internal bool _completed;
		}
	}
}
