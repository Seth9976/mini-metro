using System;

namespace UnityEngine
{
	// Token: 0x020000F0 RID: 240
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class MinAttribute : PropertyAttribute
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x0000DF44 File Offset: 0x0000C144
		public MinAttribute(float min)
		{
			this.min = min;
		}

		// Token: 0x0400048A RID: 1162
		public readonly float min;
	}
}
