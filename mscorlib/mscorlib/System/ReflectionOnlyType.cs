using System;

namespace System
{
	// Token: 0x0200019C RID: 412
	[Serializable]
	internal class ReflectionOnlyType : RuntimeType
	{
		// Token: 0x06000F87 RID: 3975 RVA: 0x00042536 File Offset: 0x00040736
		private ReflectionOnlyType()
		{
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x0004253E File Offset: 0x0004073E
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new InvalidOperationException(Environment.GetResourceString("The requested operation is invalid in the ReflectionOnly context."));
			}
		}
	}
}
