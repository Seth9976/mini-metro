using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200022D RID: 557
	internal class ImmediateModeException : Exception
	{
		// Token: 0x06000DFE RID: 3582 RVA: 0x00039126 File Offset: 0x00037326
		public ImmediateModeException(Exception inner)
			: base("", inner)
		{
		}
	}
}
