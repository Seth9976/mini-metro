using System;

namespace Unity.Properties
{
	// Token: 0x02000029 RID: 41
	internal interface IConstructorWithCount<out T> : IConstructor
	{
		// Token: 0x06000068 RID: 104
		T InstantiateWithCount(int count);
	}
}
