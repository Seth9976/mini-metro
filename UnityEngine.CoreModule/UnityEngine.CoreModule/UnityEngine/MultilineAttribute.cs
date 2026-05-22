using System;

namespace UnityEngine
{
	// Token: 0x020000F1 RID: 241
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class MultilineAttribute : PropertyAttribute
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x0000DF55 File Offset: 0x0000C155
		public MultilineAttribute()
		{
			this.lines = 3;
		}

		// Token: 0x0400048B RID: 1163
		public readonly int lines;
	}
}
