using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000352 RID: 850
	public interface IUxmlFactory : IBaseUxmlFactory
	{
		// Token: 0x06001790 RID: 6032
		VisualElement Create(IUxmlAttributes bag, CreationContext cc);
	}
}
