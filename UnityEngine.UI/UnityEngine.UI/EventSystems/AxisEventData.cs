using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000087 RID: 135
	public class AxisEventData : BaseEventData
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00017416 File Offset: 0x00015616
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0001741E File Offset: 0x0001561E
		public Vector2 moveVector { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00017427 File Offset: 0x00015627
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0001742F File Offset: 0x0001562F
		public MoveDirection moveDir { get; set; }

		// Token: 0x06000599 RID: 1433 RVA: 0x00017438 File Offset: 0x00015638
		public AxisEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
			this.moveVector = Vector2.zero;
			this.moveDir = MoveDirection.None;
		}
	}
}
