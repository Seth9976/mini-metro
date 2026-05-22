using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A0 RID: 416
	public class InputEvent : EventBase<InputEvent>
	{
		// Token: 0x06000AC3 RID: 2755 RVA: 0x0002FD75 File Offset: 0x0002DF75
		static InputEvent()
		{
			EventBase<InputEvent>.SetCreateFunction(() => new InputEvent());
		}

		// Token: 0x1700021D RID: 541
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x0002FD8E File Offset: 0x0002DF8E
		protected string previousData
		{
			[CompilerGenerated]
			set
			{
				this.<previousData>k__BackingField = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x0002FD97 File Offset: 0x0002DF97
		protected string newData
		{
			[CompilerGenerated]
			set
			{
				this.<newData>k__BackingField = value;
			}
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0002FDA0 File Offset: 0x0002DFA0
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0002FDB1 File Offset: 0x0002DFB1
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
			this.previousData = null;
			this.newData = null;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0002FDCC File Offset: 0x0002DFCC
		public static InputEvent GetPooled(string previousData, string newData)
		{
			InputEvent pooled = EventBase<InputEvent>.GetPooled();
			pooled.previousData = previousData;
			pooled.newData = newData;
			return pooled;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0002FDF5 File Offset: 0x0002DFF5
		public InputEvent()
		{
			this.LocalInit();
		}
	}
}
