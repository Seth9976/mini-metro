using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000AE RID: 174
	public class HelpBox : VisualElement
	{
		// Token: 0x170000D7 RID: 215
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00016787 File Offset: 0x00014987
		public string text
		{
			set
			{
				this.m_Label.text = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00016798 File Offset: 0x00014998
		public HelpBoxMessageType messageType
		{
			set
			{
				bool flag = value != this.m_HelpBoxMessageType;
				if (flag)
				{
					this.m_HelpBoxMessageType = value;
					this.UpdateIcon(value);
				}
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000167C7 File Offset: 0x000149C7
		public HelpBox()
			: this(string.Empty, HelpBoxMessageType.None)
		{
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000167D8 File Offset: 0x000149D8
		public HelpBox(string text, HelpBoxMessageType messageType)
		{
			base.AddToClassList(HelpBox.ussClassName);
			this.m_HelpBoxMessageType = messageType;
			this.m_Label = new Label(text);
			this.m_Label.AddToClassList(HelpBox.labelUssClassName);
			base.Add(this.m_Label);
			this.m_Icon = new VisualElement();
			this.m_Icon.AddToClassList(HelpBox.iconUssClassName);
			this.UpdateIcon(messageType);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00016850 File Offset: 0x00014A50
		private string GetIconClass(HelpBoxMessageType messageType)
		{
			string text;
			switch (messageType)
			{
			case HelpBoxMessageType.Info:
				text = HelpBox.iconInfoUssClassName;
				break;
			case HelpBoxMessageType.Warning:
				text = HelpBox.iconwarningUssClassName;
				break;
			case HelpBoxMessageType.Error:
				text = HelpBox.iconErrorUssClassName;
				break;
			default:
				text = null;
				break;
			}
			return text;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00016898 File Offset: 0x00014A98
		private void UpdateIcon(HelpBoxMessageType messageType)
		{
			bool flag = !string.IsNullOrEmpty(this.m_IconClass);
			if (flag)
			{
				this.m_Icon.RemoveFromClassList(this.m_IconClass);
			}
			this.m_IconClass = this.GetIconClass(messageType);
			bool flag2 = this.m_IconClass == null;
			if (flag2)
			{
				this.m_Icon.RemoveFromHierarchy();
			}
			else
			{
				this.m_Icon.AddToClassList(this.m_IconClass);
				bool flag3 = this.m_Icon.parent == null;
				if (flag3)
				{
					base.Insert(0, this.m_Icon);
				}
			}
		}

		// Token: 0x040002A9 RID: 681
		public static readonly string ussClassName = "unity-help-box";

		// Token: 0x040002AA RID: 682
		public static readonly string labelUssClassName = HelpBox.ussClassName + "__label";

		// Token: 0x040002AB RID: 683
		public static readonly string iconUssClassName = HelpBox.ussClassName + "__icon";

		// Token: 0x040002AC RID: 684
		public static readonly string iconInfoUssClassName = HelpBox.iconUssClassName + "--info";

		// Token: 0x040002AD RID: 685
		public static readonly string iconwarningUssClassName = HelpBox.iconUssClassName + "--warning";

		// Token: 0x040002AE RID: 686
		public static readonly string iconErrorUssClassName = HelpBox.iconUssClassName + "--error";

		// Token: 0x040002AF RID: 687
		private HelpBoxMessageType m_HelpBoxMessageType;

		// Token: 0x040002B0 RID: 688
		private VisualElement m_Icon;

		// Token: 0x040002B1 RID: 689
		private string m_IconClass;

		// Token: 0x040002B2 RID: 690
		private Label m_Label;

		// Token: 0x020000AF RID: 175
		public new class UxmlFactory : UxmlFactory<HelpBox, HelpBox.UxmlTraits>
		{
		}

		// Token: 0x020000B0 RID: 176
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x06000509 RID: 1289 RVA: 0x000169B0 File Offset: 0x00014BB0
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				HelpBox helpBox = ve as HelpBox;
				helpBox.text = this.m_Text.GetValueFromBag(bag, cc);
				helpBox.messageType = this.m_MessageType.GetValueFromBag(bag, cc);
			}

			// Token: 0x040002B3 RID: 691
			private UxmlStringAttributeDescription m_Text = new UxmlStringAttributeDescription
			{
				name = "text"
			};

			// Token: 0x040002B4 RID: 692
			private UxmlEnumAttributeDescription<HelpBoxMessageType> m_MessageType = new UxmlEnumAttributeDescription<HelpBoxMessageType>
			{
				name = "message-type",
				defaultValue = HelpBoxMessageType.None
			};
		}
	}
}
