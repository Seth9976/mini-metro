using System;

namespace System
{
	// Token: 0x02000005 RID: 5
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal class MonoLimitationAttribute : MonoTODOAttribute
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000020AB File Offset: 0x000002AB
		public MonoLimitationAttribute(string comment)
			: base(comment)
		{
		}
	}
}
