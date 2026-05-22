using System;

namespace System
{
	// Token: 0x02000179 RID: 377
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal class MonoNotSupportedAttribute : MonoTODOAttribute
	{
		// Token: 0x06000DDD RID: 3549 RVA: 0x0003AB64 File Offset: 0x00038D64
		public MonoNotSupportedAttribute(string comment)
			: base(comment)
		{
		}
	}
}
