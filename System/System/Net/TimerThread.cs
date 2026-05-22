using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net
{
	// Token: 0x020004C0 RID: 1216
	internal static class TimerThread
	{
		// Token: 0x06001F53 RID: 8019 RVA: 0x0007CCF4 File Offset: 0x0007AEF4
		static TimerThread()
		{
			AppDomain.CurrentDomain.DomainUnload += TimerThread.OnDomainUnload;
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x0007CD6C File Offset: 0x0007AF6C
		internal static TimerThread.Queue CreateQueue(int durationMilliseconds)
		{
			if (durationMilliseconds == -1)
			{
				return new TimerThread.InfiniteTimerQueue();
			}
			if (durationMilliseconds < 0)
			{
				throw new ArgumentOutOfRangeException("durationMilliseconds");
			}
			LinkedList<WeakReference> linkedList = TimerThread.s_NewQueues;
			TimerThread.TimerQueue timerQueue;
			lock (linkedList)
			{
				timerQueue = new TimerThread.TimerQueue(durationMilliseconds);
				WeakReference weakReference = new WeakReference(timerQueue);
				TimerThread.s_NewQueues.AddLast(weakReference);
			}
			return timerQueue;
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x0007CDDC File Offset: 0x0007AFDC
		internal static TimerThread.Queue GetOrCreateQueue(int durationMilliseconds)
		{
			if (durationMilliseconds == -1)
			{
				return new TimerThread.InfiniteTimerQueue();
			}
			if (durationMilliseconds < 0)
			{
				throw new ArgumentOutOfRangeException("durationMilliseconds");
			}
			WeakReference weakReference = (WeakReference)TimerThread.s_QueuesCache[durationMilliseconds];
			TimerThread.TimerQueue timerQueue;
			if (weakReference == null || (timerQueue = (TimerThread.TimerQueue)weakReference.Target) == null)
			{
				LinkedList<WeakReference> linkedList = TimerThread.s_NewQueues;
				lock (linkedList)
				{
					weakReference = (WeakReference)TimerThread.s_QueuesCache[durationMilliseconds];
					if (weakReference == null || (timerQueue = (TimerThread.TimerQueue)weakReference.Target) == null)
					{
						timerQueue = new TimerThread.TimerQueue(durationMilliseconds);
						weakReference = new WeakReference(timerQueue);
						TimerThread.s_NewQueues.AddLast(weakReference);
						TimerThread.s_QueuesCache[durationMilliseconds] = weakReference;
						if (++TimerThread.s_CacheScanIteration % 32 == 0)
						{
							List<int> list = new List<int>();
							foreach (object obj in TimerThread.s_QueuesCache)
							{
								DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
								if (((WeakReference)dictionaryEntry.Value).Target == null)
								{
									list.Add((int)dictionaryEntry.Key);
								}
							}
							for (int i = 0; i < list.Count; i++)
							{
								TimerThread.s_QueuesCache.Remove(list[i]);
							}
						}
					}
				}
			}
			return timerQueue;
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x0007CF80 File Offset: 0x0007B180
		private static void Prod()
		{
			TimerThread.s_ThreadReadyEvent.Set();
			if (Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 1, 0) == 0)
			{
				new Thread(new ThreadStart(TimerThread.ThreadProc)).Start();
			}
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x0007CFB4 File Offset: 0x0007B1B4
		private static void ThreadProc()
		{
			Thread.CurrentThread.IsBackground = true;
			LinkedList<WeakReference> linkedList = TimerThread.s_Queues;
			lock (linkedList)
			{
				if (Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 1, 1) == 1)
				{
					bool flag2 = true;
					while (flag2)
					{
						try
						{
							TimerThread.s_ThreadReadyEvent.Reset();
							for (;;)
							{
								if (TimerThread.s_NewQueues.Count > 0)
								{
									LinkedList<WeakReference> linkedList2 = TimerThread.s_NewQueues;
									lock (linkedList2)
									{
										for (LinkedListNode<WeakReference> linkedListNode = TimerThread.s_NewQueues.First; linkedListNode != null; linkedListNode = TimerThread.s_NewQueues.First)
										{
											TimerThread.s_NewQueues.Remove(linkedListNode);
											TimerThread.s_Queues.AddLast(linkedListNode);
										}
									}
								}
								int tickCount = Environment.TickCount;
								int num = 0;
								bool flag4 = false;
								LinkedListNode<WeakReference> linkedListNode2 = TimerThread.s_Queues.First;
								while (linkedListNode2 != null)
								{
									TimerThread.TimerQueue timerQueue = (TimerThread.TimerQueue)linkedListNode2.Value.Target;
									if (timerQueue == null)
									{
										LinkedListNode<WeakReference> next = linkedListNode2.Next;
										TimerThread.s_Queues.Remove(linkedListNode2);
										linkedListNode2 = next;
									}
									else
									{
										int num2;
										if (timerQueue.Fire(out num2) && (!flag4 || TimerThread.IsTickBetween(tickCount, num, num2)))
										{
											num = num2;
											flag4 = true;
										}
										linkedListNode2 = linkedListNode2.Next;
									}
								}
								int tickCount2 = Environment.TickCount;
								int num3 = (int)(flag4 ? (TimerThread.IsTickBetween(tickCount, num, tickCount2) ? (Math.Min((uint)(num - tickCount2), 2147483632U) + 15U) : 0U) : 30000U);
								int num4 = WaitHandle.WaitAny(TimerThread.s_ThreadEvents, num3, false);
								if (num4 == 0)
								{
									break;
								}
								if (num4 == 258 && !flag4)
								{
									Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 0, 1);
									if (!TimerThread.s_ThreadReadyEvent.WaitOne(0, false) || Interlocked.CompareExchange(ref TimerThread.s_ThreadState, 1, 0) != 0)
									{
										goto IL_01A8;
									}
								}
							}
							flag2 = false;
							continue;
							IL_01A8:
							flag2 = false;
						}
						catch (Exception ex)
						{
							if (NclUtilities.IsFatal(ex))
							{
								throw;
							}
							bool on = Logging.On;
							Thread.Sleep(1000);
						}
					}
				}
			}
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x0007D1E8 File Offset: 0x0007B3E8
		private static void StopTimerThread()
		{
			Interlocked.Exchange(ref TimerThread.s_ThreadState, 2);
			TimerThread.s_ThreadShutdownEvent.Set();
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x0007D201 File Offset: 0x0007B401
		private static bool IsTickBetween(int start, int end, int comparand)
		{
			return start <= comparand == end <= comparand != start <= end;
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x0007D220 File Offset: 0x0007B420
		private static void OnDomainUnload(object sender, EventArgs e)
		{
			try
			{
				TimerThread.StopTimerThread();
			}
			catch
			{
			}
		}

		// Token: 0x040013FC RID: 5116
		private const int c_ThreadIdleTimeoutMilliseconds = 30000;

		// Token: 0x040013FD RID: 5117
		private const int c_CacheScanPerIterations = 32;

		// Token: 0x040013FE RID: 5118
		private const int c_TickCountResolution = 15;

		// Token: 0x040013FF RID: 5119
		private static LinkedList<WeakReference> s_Queues = new LinkedList<WeakReference>();

		// Token: 0x04001400 RID: 5120
		private static LinkedList<WeakReference> s_NewQueues = new LinkedList<WeakReference>();

		// Token: 0x04001401 RID: 5121
		private static int s_ThreadState = 0;

		// Token: 0x04001402 RID: 5122
		private static AutoResetEvent s_ThreadReadyEvent = new AutoResetEvent(false);

		// Token: 0x04001403 RID: 5123
		private static ManualResetEvent s_ThreadShutdownEvent = new ManualResetEvent(false);

		// Token: 0x04001404 RID: 5124
		private static WaitHandle[] s_ThreadEvents = new WaitHandle[]
		{
			TimerThread.s_ThreadShutdownEvent,
			TimerThread.s_ThreadReadyEvent
		};

		// Token: 0x04001405 RID: 5125
		private static int s_CacheScanIteration;

		// Token: 0x04001406 RID: 5126
		private static Hashtable s_QueuesCache = new Hashtable();

		// Token: 0x020004C1 RID: 1217
		internal abstract class Queue
		{
			// Token: 0x06001F5B RID: 8027 RVA: 0x0007D248 File Offset: 0x0007B448
			internal Queue(int durationMilliseconds)
			{
				this.m_DurationMilliseconds = durationMilliseconds;
			}

			// Token: 0x17000677 RID: 1655
			// (get) Token: 0x06001F5C RID: 8028 RVA: 0x0007D257 File Offset: 0x0007B457
			internal int Duration
			{
				get
				{
					return this.m_DurationMilliseconds;
				}
			}

			// Token: 0x06001F5D RID: 8029 RVA: 0x0007D25F File Offset: 0x0007B45F
			internal TimerThread.Timer CreateTimer()
			{
				return this.CreateTimer(null, null);
			}

			// Token: 0x06001F5E RID: 8030
			internal abstract TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context);

			// Token: 0x04001407 RID: 5127
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x020004C2 RID: 1218
		internal abstract class Timer : IDisposable
		{
			// Token: 0x06001F5F RID: 8031 RVA: 0x0007D269 File Offset: 0x0007B469
			internal Timer(int durationMilliseconds)
			{
				this.m_DurationMilliseconds = durationMilliseconds;
				this.m_StartTimeMilliseconds = Environment.TickCount;
			}

			// Token: 0x17000678 RID: 1656
			// (get) Token: 0x06001F60 RID: 8032 RVA: 0x0007D283 File Offset: 0x0007B483
			internal int Duration
			{
				get
				{
					return this.m_DurationMilliseconds;
				}
			}

			// Token: 0x17000679 RID: 1657
			// (get) Token: 0x06001F61 RID: 8033 RVA: 0x0007D28B File Offset: 0x0007B48B
			internal int StartTime
			{
				get
				{
					return this.m_StartTimeMilliseconds;
				}
			}

			// Token: 0x1700067A RID: 1658
			// (get) Token: 0x06001F62 RID: 8034 RVA: 0x0007D293 File Offset: 0x0007B493
			internal int Expiration
			{
				get
				{
					return this.m_StartTimeMilliseconds + this.m_DurationMilliseconds;
				}
			}

			// Token: 0x1700067B RID: 1659
			// (get) Token: 0x06001F63 RID: 8035 RVA: 0x0007D2A4 File Offset: 0x0007B4A4
			internal int TimeRemaining
			{
				get
				{
					if (this.HasExpired)
					{
						return 0;
					}
					if (this.Duration == -1)
					{
						return -1;
					}
					int tickCount = Environment.TickCount;
					int num = (int)(TimerThread.IsTickBetween(this.StartTime, this.Expiration, tickCount) ? Math.Min((uint)(this.Expiration - tickCount), 2147483647U) : 0U);
					if (num >= 2)
					{
						return num;
					}
					return num + 1;
				}
			}

			// Token: 0x06001F64 RID: 8036
			internal abstract bool Cancel();

			// Token: 0x1700067C RID: 1660
			// (get) Token: 0x06001F65 RID: 8037
			internal abstract bool HasExpired { get; }

			// Token: 0x06001F66 RID: 8038 RVA: 0x0007D2FF File Offset: 0x0007B4FF
			public void Dispose()
			{
				this.Cancel();
			}

			// Token: 0x04001408 RID: 5128
			private readonly int m_StartTimeMilliseconds;

			// Token: 0x04001409 RID: 5129
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x020004C3 RID: 1219
		// (Invoke) Token: 0x06001F68 RID: 8040
		internal delegate void Callback(TimerThread.Timer timer, int timeNoticed, object context);

		// Token: 0x020004C4 RID: 1220
		private enum TimerThreadState
		{
			// Token: 0x0400140B RID: 5131
			Idle,
			// Token: 0x0400140C RID: 5132
			Running,
			// Token: 0x0400140D RID: 5133
			Stopped
		}

		// Token: 0x020004C5 RID: 1221
		private class TimerQueue : TimerThread.Queue
		{
			// Token: 0x06001F6B RID: 8043 RVA: 0x0007D308 File Offset: 0x0007B508
			internal TimerQueue(int durationMilliseconds)
				: base(durationMilliseconds)
			{
				this.m_Timers = new TimerThread.TimerNode();
				this.m_Timers.Next = this.m_Timers;
				this.m_Timers.Prev = this.m_Timers;
			}

			// Token: 0x06001F6C RID: 8044 RVA: 0x0007D340 File Offset: 0x0007B540
			internal override TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context)
			{
				TimerThread.TimerNode timerNode = new TimerThread.TimerNode(callback, context, base.Duration, this.m_Timers);
				bool flag = false;
				TimerThread.TimerNode timers = this.m_Timers;
				lock (timers)
				{
					if (this.m_Timers.Next == this.m_Timers)
					{
						if (this.m_ThisHandle == IntPtr.Zero)
						{
							this.m_ThisHandle = (IntPtr)GCHandle.Alloc(this);
						}
						flag = true;
					}
					timerNode.Next = this.m_Timers;
					timerNode.Prev = this.m_Timers.Prev;
					this.m_Timers.Prev.Next = timerNode;
					this.m_Timers.Prev = timerNode;
				}
				if (flag)
				{
					TimerThread.Prod();
				}
				return timerNode;
			}

			// Token: 0x06001F6D RID: 8045 RVA: 0x0007D40C File Offset: 0x0007B60C
			internal bool Fire(out int nextExpiration)
			{
				TimerThread.TimerNode timerNode;
				do
				{
					timerNode = this.m_Timers.Next;
					if (timerNode == this.m_Timers)
					{
						TimerThread.TimerNode timers = this.m_Timers;
						lock (timers)
						{
							timerNode = this.m_Timers.Next;
							if (timerNode == this.m_Timers)
							{
								if (this.m_ThisHandle != IntPtr.Zero)
								{
									((GCHandle)this.m_ThisHandle).Free();
									this.m_ThisHandle = IntPtr.Zero;
								}
								nextExpiration = 0;
								return false;
							}
						}
					}
				}
				while (timerNode.Fire());
				nextExpiration = timerNode.Expiration;
				return true;
			}

			// Token: 0x0400140E RID: 5134
			private IntPtr m_ThisHandle;

			// Token: 0x0400140F RID: 5135
			private readonly TimerThread.TimerNode m_Timers;
		}

		// Token: 0x020004C6 RID: 1222
		private class InfiniteTimerQueue : TimerThread.Queue
		{
			// Token: 0x06001F6E RID: 8046 RVA: 0x0007D4C0 File Offset: 0x0007B6C0
			internal InfiniteTimerQueue()
				: base(-1)
			{
			}

			// Token: 0x06001F6F RID: 8047 RVA: 0x0007D4C9 File Offset: 0x0007B6C9
			internal override TimerThread.Timer CreateTimer(TimerThread.Callback callback, object context)
			{
				return new TimerThread.InfiniteTimer();
			}
		}

		// Token: 0x020004C7 RID: 1223
		private class TimerNode : TimerThread.Timer
		{
			// Token: 0x06001F70 RID: 8048 RVA: 0x0007D4D0 File Offset: 0x0007B6D0
			internal TimerNode(TimerThread.Callback callback, object context, int durationMilliseconds, object queueLock)
				: base(durationMilliseconds)
			{
				if (callback != null)
				{
					this.m_Callback = callback;
					this.m_Context = context;
				}
				this.m_TimerState = TimerThread.TimerNode.TimerState.Ready;
				this.m_QueueLock = queueLock;
			}

			// Token: 0x06001F71 RID: 8049 RVA: 0x0007D4F9 File Offset: 0x0007B6F9
			internal TimerNode()
				: base(0)
			{
				this.m_TimerState = TimerThread.TimerNode.TimerState.Sentinel;
			}

			// Token: 0x1700067D RID: 1661
			// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0007D509 File Offset: 0x0007B709
			internal override bool HasExpired
			{
				get
				{
					return this.m_TimerState == TimerThread.TimerNode.TimerState.Fired;
				}
			}

			// Token: 0x1700067E RID: 1662
			// (get) Token: 0x06001F73 RID: 8051 RVA: 0x0007D514 File Offset: 0x0007B714
			// (set) Token: 0x06001F74 RID: 8052 RVA: 0x0007D51C File Offset: 0x0007B71C
			internal TimerThread.TimerNode Next
			{
				get
				{
					return this.next;
				}
				set
				{
					this.next = value;
				}
			}

			// Token: 0x1700067F RID: 1663
			// (get) Token: 0x06001F75 RID: 8053 RVA: 0x0007D525 File Offset: 0x0007B725
			// (set) Token: 0x06001F76 RID: 8054 RVA: 0x0007D52D File Offset: 0x0007B72D
			internal TimerThread.TimerNode Prev
			{
				get
				{
					return this.prev;
				}
				set
				{
					this.prev = value;
				}
			}

			// Token: 0x06001F77 RID: 8055 RVA: 0x0007D538 File Offset: 0x0007B738
			internal override bool Cancel()
			{
				if (this.m_TimerState == TimerThread.TimerNode.TimerState.Ready)
				{
					object queueLock = this.m_QueueLock;
					lock (queueLock)
					{
						if (this.m_TimerState == TimerThread.TimerNode.TimerState.Ready)
						{
							this.Next.Prev = this.Prev;
							this.Prev.Next = this.Next;
							this.Next = null;
							this.Prev = null;
							this.m_Callback = null;
							this.m_Context = null;
							this.m_TimerState = TimerThread.TimerNode.TimerState.Cancelled;
							return true;
						}
					}
					return false;
				}
				return false;
			}

			// Token: 0x06001F78 RID: 8056 RVA: 0x0007D5D0 File Offset: 0x0007B7D0
			internal bool Fire()
			{
				if (this.m_TimerState != TimerThread.TimerNode.TimerState.Ready)
				{
					return true;
				}
				int tickCount = Environment.TickCount;
				if (TimerThread.IsTickBetween(base.StartTime, base.Expiration, tickCount))
				{
					return false;
				}
				bool flag = false;
				object queueLock = this.m_QueueLock;
				lock (queueLock)
				{
					if (this.m_TimerState == TimerThread.TimerNode.TimerState.Ready)
					{
						this.m_TimerState = TimerThread.TimerNode.TimerState.Fired;
						this.Next.Prev = this.Prev;
						this.Prev.Next = this.Next;
						this.Next = null;
						this.Prev = null;
						flag = this.m_Callback != null;
					}
				}
				if (flag)
				{
					try
					{
						TimerThread.Callback callback = this.m_Callback;
						object context = this.m_Context;
						this.m_Callback = null;
						this.m_Context = null;
						callback(this, tickCount, context);
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						bool on = Logging.On;
					}
				}
				return true;
			}

			// Token: 0x04001410 RID: 5136
			private TimerThread.TimerNode.TimerState m_TimerState;

			// Token: 0x04001411 RID: 5137
			private TimerThread.Callback m_Callback;

			// Token: 0x04001412 RID: 5138
			private object m_Context;

			// Token: 0x04001413 RID: 5139
			private object m_QueueLock;

			// Token: 0x04001414 RID: 5140
			private TimerThread.TimerNode next;

			// Token: 0x04001415 RID: 5141
			private TimerThread.TimerNode prev;

			// Token: 0x020004C8 RID: 1224
			private enum TimerState
			{
				// Token: 0x04001417 RID: 5143
				Ready,
				// Token: 0x04001418 RID: 5144
				Fired,
				// Token: 0x04001419 RID: 5145
				Cancelled,
				// Token: 0x0400141A RID: 5146
				Sentinel
			}
		}

		// Token: 0x020004C9 RID: 1225
		private class InfiniteTimer : TimerThread.Timer
		{
			// Token: 0x06001F79 RID: 8057 RVA: 0x0007D6C4 File Offset: 0x0007B8C4
			internal InfiniteTimer()
				: base(-1)
			{
			}

			// Token: 0x17000680 RID: 1664
			// (get) Token: 0x06001F7A RID: 8058 RVA: 0x0000297A File Offset: 0x00000B7A
			internal override bool HasExpired
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001F7B RID: 8059 RVA: 0x0007D6CD File Offset: 0x0007B8CD
			internal override bool Cancel()
			{
				return Interlocked.Exchange(ref this.cancelled, 1) == 0;
			}

			// Token: 0x0400141B RID: 5147
			private int cancelled;
		}
	}
}
