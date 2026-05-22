using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000463 RID: 1123
	internal struct InterlockedGate
	{
		// Token: 0x06001D4E RID: 7502 RVA: 0x000753D4 File Offset: 0x000735D4
		internal void Reset()
		{
			this.m_State = 0;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x000753E0 File Offset: 0x000735E0
		internal bool Trigger(bool exclusive)
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 2, 0);
			if (exclusive && (num == 1 || num == 2))
			{
				throw new InternalException();
			}
			return num == 0;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x00075410 File Offset: 0x00073610
		internal bool StartTriggering(bool exclusive)
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 1, 0);
			if (exclusive && (num == 1 || num == 2))
			{
				throw new InternalException();
			}
			return num == 0;
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x00075440 File Offset: 0x00073640
		internal void FinishTriggering()
		{
			if (Interlocked.CompareExchange(ref this.m_State, 2, 1) != 1)
			{
				throw new InternalException();
			}
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x00075458 File Offset: 0x00073658
		internal bool StartSignaling(bool exclusive)
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 3, 2);
			if (exclusive && (num == 3 || num == 4))
			{
				throw new InternalException();
			}
			return num == 2;
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x00075488 File Offset: 0x00073688
		internal void FinishSignaling()
		{
			if (Interlocked.CompareExchange(ref this.m_State, 4, 3) != 3)
			{
				throw new InternalException();
			}
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x000754A0 File Offset: 0x000736A0
		internal bool Complete()
		{
			return Interlocked.CompareExchange(ref this.m_State, 5, 4) == 4;
		}

		// Token: 0x0400119E RID: 4510
		private int m_State;

		// Token: 0x0400119F RID: 4511
		internal const int Open = 0;

		// Token: 0x040011A0 RID: 4512
		internal const int Triggering = 1;

		// Token: 0x040011A1 RID: 4513
		internal const int Triggered = 2;

		// Token: 0x040011A2 RID: 4514
		internal const int Signaling = 3;

		// Token: 0x040011A3 RID: 4515
		internal const int Signaled = 4;

		// Token: 0x040011A4 RID: 4516
		internal const int Completed = 5;
	}
}
