using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200032E RID: 814
	public class UxmlTemplateFactory : UxmlFactory<VisualElement, UxmlTemplateTraits>
	{
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x000629F9 File Offset: 0x00060BF9
		public override string uxmlName
		{
			get
			{
				return "Template";
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001722 RID: 5922 RVA: 0x00062A00 File Offset: 0x00060C00
		public override string uxmlQualifiedName
		{
			get
			{
				return this.uxmlNamespace + "." + this.uxmlName;
			}
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x00062A18 File Offset: 0x00060C18
		public override VisualElement Create(IUxmlAttributes bag, CreationContext cc)
		{
			return null;
		}
	}
}
