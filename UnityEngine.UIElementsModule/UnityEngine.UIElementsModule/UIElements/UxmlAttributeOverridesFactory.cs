using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000330 RID: 816
	public class UxmlAttributeOverridesFactory : UxmlFactory<VisualElement, UxmlAttributeOverridesTraits>
	{
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001726 RID: 5926 RVA: 0x00062A95 File Offset: 0x00060C95
		public override string uxmlName
		{
			get
			{
				return "AttributeOverrides";
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x00062A9C File Offset: 0x00060C9C
		public override string uxmlQualifiedName
		{
			get
			{
				return this.uxmlNamespace + "." + this.uxmlName;
			}
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x00062AB4 File Offset: 0x00060CB4
		public override VisualElement Create(IUxmlAttributes bag, CreationContext cc)
		{
			return null;
		}
	}
}
