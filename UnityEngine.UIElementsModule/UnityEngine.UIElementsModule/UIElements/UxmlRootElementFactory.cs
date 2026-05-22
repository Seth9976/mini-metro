using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200032A RID: 810
	public class UxmlRootElementFactory : UxmlFactory<VisualElement, UxmlRootElementTraits>
	{
		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x000628F1 File Offset: 0x00060AF1
		public override string uxmlName
		{
			get
			{
				return "UXML";
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x000628F8 File Offset: 0x00060AF8
		public override string uxmlQualifiedName
		{
			get
			{
				return this.uxmlNamespace + "." + this.uxmlName;
			}
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x00062910 File Offset: 0x00060B10
		public override VisualElement Create(IUxmlAttributes bag, CreationContext cc)
		{
			return null;
		}
	}
}
