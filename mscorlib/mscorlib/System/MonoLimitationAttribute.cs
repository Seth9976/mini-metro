using System;

namespace System
{
	// Token: 0x02000178 RID: 376
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal class MonoLimitationAttribute : MonoTODOAttribute
	{
		// Token: 0x06000DDC RID: 3548 RVA: 0x0003AB64 File Offset: 0x00038D64
		public MonoLimitationAttribute(string comment)
			: base(comment)
		{
		}
	}
}
