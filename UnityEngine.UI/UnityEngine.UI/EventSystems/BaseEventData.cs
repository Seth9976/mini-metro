using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000089 RID: 137
	public class BaseEventData : AbstractEventData
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x0001746D File Offset: 0x0001566D
		public BaseEventData(EventSystem eventSystem)
		{
			this.m_EventSystem = eventSystem;
		}

		// Token: 0x1700018B RID: 395
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x0001747C File Offset: 0x0001567C
		public GameObject selectedObject
		{
			set
			{
				this.m_EventSystem.SetSelectedGameObject(value, this);
			}
		}

		// Token: 0x04000280 RID: 640
		private readonly EventSystem m_EventSystem;
	}
}
