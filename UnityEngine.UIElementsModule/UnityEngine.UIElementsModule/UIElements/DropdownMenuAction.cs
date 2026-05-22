using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x0200015D RID: 349
	public class DropdownMenuAction : DropdownMenuItem
	{
		// Token: 0x170001E6 RID: 486
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x0002C654 File Offset: 0x0002A854
		private DropdownMenuAction.Status status
		{
			[CompilerGenerated]
			set
			{
				this.<status>k__BackingField = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x0002C65D File Offset: 0x0002A85D
		private DropdownMenuEventInfo eventInfo
		{
			[CompilerGenerated]
			set
			{
				this.<eventInfo>k__BackingField = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x0002C666 File Offset: 0x0002A866
		private object userData
		{
			[CompilerGenerated]
			set
			{
				this.<userData>k__BackingField = value;
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0002C670 File Offset: 0x0002A870
		public static DropdownMenuAction.Status AlwaysEnabled(DropdownMenuAction a)
		{
			return DropdownMenuAction.Status.Normal;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0002C684 File Offset: 0x0002A884
		public static DropdownMenuAction.Status AlwaysDisabled(DropdownMenuAction a)
		{
			return DropdownMenuAction.Status.Disabled;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0002C697 File Offset: 0x0002A897
		public DropdownMenuAction(string actionName, Action<DropdownMenuAction> actionCallback, Func<DropdownMenuAction, DropdownMenuAction.Status> actionStatusCallback, object userData = null)
		{
			this.<name>k__BackingField = actionName;
			this.actionCallback = actionCallback;
			this.actionStatusCallback = actionStatusCallback;
			this.userData = userData;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0002C6BF File Offset: 0x0002A8BF
		public void UpdateActionStatus(DropdownMenuEventInfo eventInfo)
		{
			this.eventInfo = eventInfo;
			Func<DropdownMenuAction, DropdownMenuAction.Status> func = this.actionStatusCallback;
			this.status = ((func != null) ? func(this) : DropdownMenuAction.Status.Hidden);
		}

		// Token: 0x04000552 RID: 1362
		private readonly Action<DropdownMenuAction> actionCallback;

		// Token: 0x04000553 RID: 1363
		private readonly Func<DropdownMenuAction, DropdownMenuAction.Status> actionStatusCallback;

		// Token: 0x0200015E RID: 350
		[Flags]
		public enum Status
		{
			// Token: 0x04000555 RID: 1365
			None = 0,
			// Token: 0x04000556 RID: 1366
			Normal = 1,
			// Token: 0x04000557 RID: 1367
			Disabled = 2,
			// Token: 0x04000558 RID: 1368
			Checked = 4,
			// Token: 0x04000559 RID: 1369
			Hidden = 8
		}
	}
}
