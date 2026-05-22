using System;

namespace UnityEngine
{
	// Token: 0x020000EF RID: 239
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class RangeAttribute : PropertyAttribute
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x0000DF2C File Offset: 0x0000C12C
		public RangeAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x04000488 RID: 1160
		public readonly float min;

		// Token: 0x04000489 RID: 1161
		public readonly float max;
	}
}
