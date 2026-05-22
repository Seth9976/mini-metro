using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200032C RID: 812
	public class UxmlStyleFactory : UxmlFactory<VisualElement, UxmlStyleTraits>
	{
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600171C RID: 5916 RVA: 0x00062963 File Offset: 0x00060B63
		public override string uxmlName
		{
			get
			{
				return "Style";
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x0006296A File Offset: 0x00060B6A
		public override string uxmlQualifiedName
		{
			get
			{
				return this.uxmlNamespace + "." + this.uxmlName;
			}
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x00062984 File Offset: 0x00060B84
		public override VisualElement Create(IUxmlAttributes bag, CreationContext cc)
		{
			return null;
		}
	}
}
