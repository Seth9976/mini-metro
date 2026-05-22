using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x02000022 RID: 34
	public class BindableElement : VisualElement, IBindable
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003E7D File Offset: 0x0000207D
		public IBinding binding { get; }

		// Token: 0x1700004C RID: 76
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00003E85 File Offset: 0x00002085
		public string bindingPath
		{
			[CompilerGenerated]
			set
			{
				this.<bindingPath>k__BackingField = value;
			}
		}

		// Token: 0x02000023 RID: 35
		public new class UxmlFactory : UxmlFactory<BindableElement, BindableElement.UxmlTraits>
		{
		}

		// Token: 0x02000024 RID: 36
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x060000FD RID: 253 RVA: 0x00003EA0 File Offset: 0x000020A0
			public UxmlTraits()
			{
				this.m_PropertyPath = new UxmlStringAttributeDescription
				{
					name = "binding-path"
				};
			}

			// Token: 0x060000FE RID: 254 RVA: 0x00003EC4 File Offset: 0x000020C4
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				string valueFromBag = this.m_PropertyPath.GetValueFromBag(bag, cc);
				IBindable bindable = ve as IBindable;
				bool flag = bindable != null;
				if (flag)
				{
					bindable.bindingPath = (string.IsNullOrEmpty(valueFromBag) ? string.Empty : valueFromBag);
				}
			}

			// Token: 0x0400006F RID: 111
			private UxmlStringAttributeDescription m_PropertyPath;
		}
	}
}
