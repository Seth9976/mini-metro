using System;

namespace UnityEngine
{
	// Token: 0x020000ED RID: 237
	[AttributeUsage(AttributeTargets.All, Inherited = true, AllowMultiple = false)]
	public class TooltipAttribute : PropertyAttribute
	{
		// Token: 0x06000575 RID: 1397 RVA: 0x0000DEF5 File Offset: 0x0000C0F5
		public TooltipAttribute(string tooltip)
		{
			this.tooltip = tooltip;
		}

		// Token: 0x04000486 RID: 1158
		public readonly string tooltip;
	}
}
