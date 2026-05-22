using System;

namespace UnityEngine
{
	// Token: 0x020000EE RID: 238
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = true)]
	public class SpaceAttribute : PropertyAttribute
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x0000DF06 File Offset: 0x0000C106
		public SpaceAttribute()
		{
			this.height = 8f;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0000DF1B File Offset: 0x0000C11B
		public SpaceAttribute(float height)
		{
			this.height = height;
		}

		// Token: 0x04000487 RID: 1159
		public readonly float height;
	}
}
