using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Tracing
{
	/// <summary>Allows the event tracing for Windows (ETW) name to be defined independently of the name of the event source class.   </summary>
	// Token: 0x020006ED RID: 1773
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class EventSourceAttribute : Attribute
	{
		/// <summary>Gets or sets the event source identifier.</summary>
		/// <returns>The event source identifier.</returns>
		// Token: 0x17000916 RID: 2326
		// (set) Token: 0x06003905 RID: 14597 RVA: 0x000DD16A File Offset: 0x000DB36A
		public string Guid
		{
			[CompilerGenerated]
			set
			{
				this.<Guid>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the name of the event source.</summary>
		/// <returns>The name of the event source.</returns>
		// Token: 0x17000917 RID: 2327
		// (set) Token: 0x06003906 RID: 14598 RVA: 0x000DD173 File Offset: 0x000DB373
		public string Name
		{
			[CompilerGenerated]
			set
			{
				this.<Name>k__BackingField = value;
			}
		}
	}
}
