using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies additional event schema information for an event.</summary>
	// Token: 0x020006EA RID: 1770
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class EventAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventAttribute" /> class with the specified event identifier.</summary>
		/// <param name="eventId">The event identifier for the event.</param>
		// Token: 0x060038ED RID: 14573 RVA: 0x000DD00D File Offset: 0x000DB20D
		public EventAttribute(int eventId)
		{
			this.EventId = eventId;
		}

		/// <summary>Gets or sets the identifier for the event.</summary>
		/// <returns>The event identifier.</returns>
		// Token: 0x1700090E RID: 2318
		// (set) Token: 0x060038EE RID: 14574 RVA: 0x000DD01C File Offset: 0x000DB21C
		private int EventId
		{
			[CompilerGenerated]
			set
			{
				this.<EventId>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the level for the event.</summary>
		/// <returns>One of the enumeration values that specifies the level for the event.</returns>
		// Token: 0x1700090F RID: 2319
		// (set) Token: 0x060038EF RID: 14575 RVA: 0x000DD025 File Offset: 0x000DB225
		public EventLevel Level
		{
			[CompilerGenerated]
			set
			{
				this.<Level>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the keywords for the event.</summary>
		/// <returns>A bitwise combination of the enumeration values.</returns>
		// Token: 0x17000910 RID: 2320
		// (set) Token: 0x060038F0 RID: 14576 RVA: 0x000DD02E File Offset: 0x000DB22E
		public EventKeywords Keywords
		{
			[CompilerGenerated]
			set
			{
				this.<Keywords>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the message for the event.</summary>
		/// <returns>The message for the event.</returns>
		// Token: 0x17000911 RID: 2321
		// (set) Token: 0x060038F1 RID: 14577 RVA: 0x000DD037 File Offset: 0x000DB237
		public string Message
		{
			[CompilerGenerated]
			set
			{
				this.<Message>k__BackingField = value;
			}
		}
	}
}
