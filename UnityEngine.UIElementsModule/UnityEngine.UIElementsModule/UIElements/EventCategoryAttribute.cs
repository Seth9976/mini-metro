using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000380 RID: 896
	[AttributeUsage(AttributeTargets.Class)]
	internal class EventCategoryAttribute : Attribute
	{
		// Token: 0x06001831 RID: 6193 RVA: 0x000665A3 File Offset: 0x000647A3
		public EventCategoryAttribute(EventCategory category)
		{
			this.category = category;
		}

		// Token: 0x04000C2F RID: 3119
		internal EventCategory category;
	}
}
