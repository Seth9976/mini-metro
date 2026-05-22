using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000354 RID: 852
	internal interface IUxmlObjectFactory<out T> : IBaseUxmlObjectFactory, IBaseUxmlFactory where T : new()
	{
		// Token: 0x06001791 RID: 6033
		T CreateObject(IUxmlAttributes bag, CreationContext cc);
	}
}
