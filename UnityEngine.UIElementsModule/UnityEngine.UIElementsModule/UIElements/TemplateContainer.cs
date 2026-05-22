using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000303 RID: 771
	public class TemplateContainer : BindableElement
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600158B RID: 5515 RVA: 0x0005C9FA File Offset: 0x0005ABFA
		// (set) Token: 0x0600158C RID: 5516 RVA: 0x0005CA02 File Offset: 0x0005AC02
		public string templateId { get; private set; }

		// Token: 0x1700051F RID: 1311
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x0005CA0B File Offset: 0x0005AC0B
		internal VisualTreeAsset templateSource
		{
			set
			{
				this.m_TemplateSource = value;
			}
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0005CA14 File Offset: 0x0005AC14
		public TemplateContainer()
			: this(null)
		{
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0005CA1F File Offset: 0x0005AC1F
		public TemplateContainer(string templateId)
		{
			this.templateId = templateId;
			this.m_ContentContainer = this;
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x0005CA38 File Offset: 0x0005AC38
		public override VisualElement contentContainer
		{
			get
			{
				return this.m_ContentContainer;
			}
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x0005CA50 File Offset: 0x0005AC50
		internal void SetContentContainer(VisualElement content)
		{
			this.m_ContentContainer = content;
		}

		// Token: 0x04000AD1 RID: 2769
		private VisualElement m_ContentContainer;

		// Token: 0x04000AD2 RID: 2770
		private VisualTreeAsset m_TemplateSource;

		// Token: 0x02000304 RID: 772
		public new class UxmlFactory : UxmlFactory<TemplateContainer, TemplateContainer.UxmlTraits>
		{
			// Token: 0x17000521 RID: 1313
			// (get) Token: 0x06001592 RID: 5522 RVA: 0x0005CA5A File Offset: 0x0005AC5A
			public override string uxmlName
			{
				get
				{
					return "Instance";
				}
			}

			// Token: 0x17000522 RID: 1314
			// (get) Token: 0x06001593 RID: 5523 RVA: 0x0005CA61 File Offset: 0x0005AC61
			public override string uxmlQualifiedName
			{
				get
				{
					return this.uxmlNamespace + "." + this.uxmlName;
				}
			}
		}

		// Token: 0x02000305 RID: 773
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x06001595 RID: 5525 RVA: 0x0005CA84 File Offset: 0x0005AC84
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				TemplateContainer templateContainer = (TemplateContainer)ve;
				templateContainer.templateId = this.m_Template.GetValueFromBag(bag, cc);
				VisualTreeAsset visualTreeAsset = cc.visualTreeAsset;
				VisualTreeAsset visualTreeAsset2 = ((visualTreeAsset != null) ? visualTreeAsset.ResolveTemplate(templateContainer.templateId) : null);
				bool flag = visualTreeAsset2 == null;
				if (flag)
				{
					templateContainer.Add(new Label(string.Format("Unknown Template: '{0}'", templateContainer.templateId)));
				}
				else
				{
					TemplateAsset templateAsset = bag as TemplateAsset;
					List<TemplateAsset.AttributeOverride> list = ((templateAsset != null) ? templateAsset.attributeOverrides : null);
					List<TemplateAsset.AttributeOverride> attributeOverrides = cc.attributeOverrides;
					List<TemplateAsset.AttributeOverride> list2 = null;
					bool flag2 = list != null || attributeOverrides != null;
					if (flag2)
					{
						list2 = new List<TemplateAsset.AttributeOverride>();
						bool flag3 = attributeOverrides != null;
						if (flag3)
						{
							list2.AddRange(attributeOverrides);
						}
						bool flag4 = list != null;
						if (flag4)
						{
							list2.AddRange(list);
						}
					}
					visualTreeAsset2.CloneTree(ve, cc.slotInsertionPoints, list2);
				}
				bool flag5 = visualTreeAsset2 == null;
				if (flag5)
				{
					Debug.LogErrorFormat("Could not resolve template with name '{0}'", new object[] { templateContainer.templateId });
				}
			}

			// Token: 0x04000AD3 RID: 2771
			private UxmlStringAttributeDescription m_Template = new UxmlStringAttributeDescription
			{
				name = "template",
				use = UxmlAttributeDescription.Use.Required
			};
		}
	}
}
