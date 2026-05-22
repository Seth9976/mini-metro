using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200037F RID: 895
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class EventInterestAttribute : Attribute
	{
		// Token: 0x0600182F RID: 6191 RVA: 0x00066573 File Offset: 0x00064773
		public EventInterestAttribute(params Type[] eventTypes)
		{
			this.eventTypes = eventTypes;
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0006658B File Offset: 0x0006478B
		public EventInterestAttribute(EventInterestOptions interests)
		{
			this.categoryFlags = (EventCategoryFlags)interests;
		}

		// Token: 0x04000C2D RID: 3117
		internal Type[] eventTypes;

		// Token: 0x04000C2E RID: 3118
		internal EventCategoryFlags categoryFlags = EventCategoryFlags.None;
	}
}
