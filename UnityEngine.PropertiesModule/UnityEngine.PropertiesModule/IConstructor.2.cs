using System;

namespace Unity.Properties
{
	// Token: 0x02000028 RID: 40
	internal interface IConstructor<out T> : IConstructor
	{
		// Token: 0x06000067 RID: 103
		T Instantiate();
	}
}
