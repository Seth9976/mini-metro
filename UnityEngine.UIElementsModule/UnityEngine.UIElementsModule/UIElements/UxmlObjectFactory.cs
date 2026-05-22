using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000357 RID: 855
	internal class UxmlObjectFactory<TCreatedType, TTraits> : BaseUxmlFactory<TCreatedType, TTraits>, IUxmlObjectFactory<TCreatedType>, IBaseUxmlObjectFactory, IBaseUxmlFactory where TCreatedType : new() where TTraits : UxmlObjectTraits<TCreatedType>, new()
	{
		// Token: 0x0600179A RID: 6042 RVA: 0x00063AF4 File Offset: 0x00061CF4
		public virtual TCreatedType CreateObject(IUxmlAttributes bag, CreationContext cc)
		{
			TCreatedType tcreatedType = new TCreatedType();
			this.m_Traits.Init(ref tcreatedType, bag, cc);
			return tcreatedType;
		}
	}
}
