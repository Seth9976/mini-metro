using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Bindings
{
	// Token: 0x02000014 RID: 20
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal class NotNullAttribute : Attribute
	{
		// Token: 0x17000011 RID: 17
		// (set) Token: 0x0600002C RID: 44 RVA: 0x0000237E File Offset: 0x0000057E
		public string Exception
		{
			[CompilerGenerated]
			set
			{
				this.<Exception>k__BackingField = value;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002387 File Offset: 0x00000587
		public NotNullAttribute(string exception = "ArgumentNullException")
		{
			this.Exception = exception;
		}
	}
}
