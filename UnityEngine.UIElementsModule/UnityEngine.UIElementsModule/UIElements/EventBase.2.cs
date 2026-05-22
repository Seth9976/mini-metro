using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000180 RID: 384
	[EventCategory(EventCategory.Default)]
	public abstract class EventBase<T> : EventBase where T : EventBase<T>, new()
	{
		// Token: 0x06000A3A RID: 2618 RVA: 0x0002E655 File Offset: 0x0002C855
		internal static void SetCreateFunction(Func<T> createMethod)
		{
			EventBase<T>.s_Pool.CreateFunc = createMethod;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0002E663 File Offset: 0x0002C863
		protected EventBase()
			: base(EventBase<T>.EventCategory)
		{
			this.m_RefCount = 0;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0002E67C File Offset: 0x0002C87C
		public static long TypeId()
		{
			return EventBase<T>.s_TypeId;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0002E694 File Offset: 0x0002C894
		protected override void Init()
		{
			base.Init();
			bool flag = this.m_RefCount != 0;
			if (flag)
			{
				Debug.Log("Event improperly released.");
				this.m_RefCount = 0;
			}
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0002E6CC File Offset: 0x0002C8CC
		public static T GetPooled()
		{
			T t = EventBase<T>.s_Pool.Get();
			t.Init();
			t.pooled = true;
			t.Acquire();
			return t;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0002E710 File Offset: 0x0002C910
		internal static T GetPooled(EventBase e)
		{
			T pooled = EventBase<T>.GetPooled();
			bool flag = e != null;
			if (flag)
			{
				pooled.SetTriggerEventId(e.eventId);
			}
			return pooled;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0002E748 File Offset: 0x0002C948
		private static void ReleasePooled(T evt)
		{
			bool pooled = evt.pooled;
			if (pooled)
			{
				evt.Init();
				EventBase<T>.s_Pool.Release(evt);
				evt.pooled = false;
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0002E78C File Offset: 0x0002C98C
		internal override void Acquire()
		{
			this.m_RefCount++;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0002E7A0 File Offset: 0x0002C9A0
		public sealed override void Dispose()
		{
			int num = this.m_RefCount - 1;
			this.m_RefCount = num;
			bool flag = num == 0;
			if (flag)
			{
				EventBase<T>.ReleasePooled((T)((object)this));
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x0002E7D4 File Offset: 0x0002C9D4
		public override long eventTypeId
		{
			get
			{
				return EventBase<T>.s_TypeId;
			}
		}

		// Token: 0x040005AD RID: 1453
		private static readonly long s_TypeId = EventBase.RegisterEventType();

		// Token: 0x040005AE RID: 1454
		private static readonly ObjectPool<T> s_Pool = new ObjectPool<T>(() => new T(), 100);

		// Token: 0x040005AF RID: 1455
		private int m_RefCount;

		// Token: 0x040005B0 RID: 1456
		internal static readonly EventCategory EventCategory = EventInterestReflectionUtils.GetEventCategory(typeof(T));
	}
}
