using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020001FF RID: 511
	[EventCategory(EventCategory.Tooltip)]
	public class TooltipEvent : EventBase<TooltipEvent>
	{
		// Token: 0x06000CBC RID: 3260 RVA: 0x00034621 File Offset: 0x00032821
		static TooltipEvent()
		{
			EventBase<TooltipEvent>.SetCreateFunction(() => new TooltipEvent());
		}

		// Token: 0x17000294 RID: 660
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0003463A File Offset: 0x0003283A
		public string tooltip
		{
			[CompilerGenerated]
			set
			{
				this.<tooltip>k__BackingField = value;
			}
		}

		// Token: 0x17000295 RID: 661
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x00034643 File Offset: 0x00032843
		public Rect rect
		{
			[CompilerGenerated]
			set
			{
				this.<rect>k__BackingField = value;
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0003464C File Offset: 0x0003284C
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00034660 File Offset: 0x00032860
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
			this.rect = default(Rect);
			this.tooltip = string.Empty;
			base.ignoreCompositeRoots = true;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0003469A File Offset: 0x0003289A
		public TooltipEvent()
		{
			this.LocalInit();
		}
	}
}
