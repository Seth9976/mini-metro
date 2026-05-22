using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200018B RID: 395
	internal class EventCallbackList
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x0002EB1B File Offset: 0x0002CD1B
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x0002EB23 File Offset: 0x0002CD23
		public int trickleDownCallbackCount { get; private set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x0002EB2C File Offset: 0x0002CD2C
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x0002EB34 File Offset: 0x0002CD34
		public int bubbleUpCallbackCount { get; private set; }

		// Token: 0x06000A61 RID: 2657 RVA: 0x0002EB3D File Offset: 0x0002CD3D
		public EventCallbackList()
		{
			this.m_List = new List<EventCallbackFunctorBase>();
			this.trickleDownCallbackCount = 0;
			this.bubbleUpCallbackCount = 0;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0002EB62 File Offset: 0x0002CD62
		public EventCallbackList(EventCallbackList source)
		{
			this.m_List = new List<EventCallbackFunctorBase>(source.m_List);
			this.trickleDownCallbackCount = 0;
			this.bubbleUpCallbackCount = 0;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0002EB90 File Offset: 0x0002CD90
		public bool Contains(long eventTypeId, Delegate callback, CallbackPhase phase)
		{
			return this.Find(eventTypeId, callback, phase) != null;
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0002EBB0 File Offset: 0x0002CDB0
		public EventCallbackFunctorBase Find(long eventTypeId, Delegate callback, CallbackPhase phase)
		{
			for (int i = 0; i < this.m_List.Count; i++)
			{
				bool flag = this.m_List[i].IsEquivalentTo(eventTypeId, callback, phase);
				if (flag)
				{
					return this.m_List[i];
				}
			}
			return null;
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0002EC08 File Offset: 0x0002CE08
		public bool Remove(long eventTypeId, Delegate callback, CallbackPhase phase)
		{
			for (int i = 0; i < this.m_List.Count; i++)
			{
				bool flag = this.m_List[i].IsEquivalentTo(eventTypeId, callback, phase);
				if (flag)
				{
					this.m_List.RemoveAt(i);
					bool flag2 = phase == CallbackPhase.TrickleDownAndTarget;
					if (flag2)
					{
						int num = this.trickleDownCallbackCount;
						this.trickleDownCallbackCount = num - 1;
					}
					else
					{
						bool flag3 = phase == CallbackPhase.TargetAndBubbleUp;
						if (flag3)
						{
							int num = this.bubbleUpCallbackCount;
							this.bubbleUpCallbackCount = num - 1;
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0002ECA0 File Offset: 0x0002CEA0
		public void Add(EventCallbackFunctorBase item)
		{
			this.m_List.Add(item);
			bool flag = item.phase == CallbackPhase.TrickleDownAndTarget;
			if (flag)
			{
				int num = this.trickleDownCallbackCount;
				this.trickleDownCallbackCount = num + 1;
			}
			else
			{
				bool flag2 = item.phase == CallbackPhase.TargetAndBubbleUp;
				if (flag2)
				{
					int num = this.bubbleUpCallbackCount;
					this.bubbleUpCallbackCount = num + 1;
				}
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0002ED00 File Offset: 0x0002CF00
		public void AddRange(EventCallbackList list)
		{
			this.m_List.AddRange(list.m_List);
			foreach (EventCallbackFunctorBase eventCallbackFunctorBase in list.m_List)
			{
				bool flag = eventCallbackFunctorBase.phase == CallbackPhase.TrickleDownAndTarget;
				if (flag)
				{
					int num = this.trickleDownCallbackCount;
					this.trickleDownCallbackCount = num + 1;
				}
				else
				{
					bool flag2 = eventCallbackFunctorBase.phase == CallbackPhase.TargetAndBubbleUp;
					if (flag2)
					{
						int num = this.bubbleUpCallbackCount;
						this.bubbleUpCallbackCount = num + 1;
					}
				}
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0002EDA8 File Offset: 0x0002CFA8
		public int Count
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x17000218 RID: 536
		public EventCallbackFunctorBase this[int i]
		{
			get
			{
				return this.m_List[i];
			}
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0002EDE6 File Offset: 0x0002CFE6
		public void Clear()
		{
			this.m_List.Clear();
			this.trickleDownCallbackCount = 0;
			this.bubbleUpCallbackCount = 0;
		}

		// Token: 0x040005C3 RID: 1475
		private List<EventCallbackFunctorBase> m_List;
	}
}
