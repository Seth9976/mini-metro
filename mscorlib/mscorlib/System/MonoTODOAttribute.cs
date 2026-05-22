using System;

namespace System
{
	// Token: 0x02000177 RID: 375
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal class MonoTODOAttribute : Attribute
	{
		// Token: 0x06000DDA RID: 3546 RVA: 0x00003A21 File Offset: 0x00001C21
		public MonoTODOAttribute()
		{
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0003AB55 File Offset: 0x00038D55
		public MonoTODOAttribute(string comment)
		{
			this.comment = comment;
		}

		// Token: 0x040005CA RID: 1482
		private string comment;
	}
}
