using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000162 RID: 354
	public struct EventDispatcherGate : IDisposable, IEquatable<EventDispatcherGate>
	{
		// Token: 0x06000992 RID: 2450 RVA: 0x0002C968 File Offset: 0x0002AB68
		public EventDispatcherGate(EventDispatcher d)
		{
			bool flag = d == null;
			if (flag)
			{
				throw new ArgumentNullException("d");
			}
			this.m_Dispatcher = d;
			this.m_Dispatcher.CloseGate();
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0002C99D File Offset: 0x0002AB9D
		public void Dispose()
		{
			this.m_Dispatcher.OpenGate();
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0002C9AC File Offset: 0x0002ABAC
		public bool Equals(EventDispatcherGate other)
		{
			return object.Equals(this.m_Dispatcher, other.m_Dispatcher);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0002C9D0 File Offset: 0x0002ABD0
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is EventDispatcherGate && this.Equals((EventDispatcherGate)obj);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0002CA08 File Offset: 0x0002AC08
		public override int GetHashCode()
		{
			return (this.m_Dispatcher != null) ? this.m_Dispatcher.GetHashCode() : 0;
		}

		// Token: 0x04000561 RID: 1377
		private readonly EventDispatcher m_Dispatcher;
	}
}
