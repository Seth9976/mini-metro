using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000FC RID: 252
	public class RadioButton : BaseBoolField, IGroupBoxOption
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x00020A3E File Offset: 0x0001EC3E
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x00020A48 File Offset: 0x0001EC48
		public override bool value
		{
			get
			{
				return base.value;
			}
			set
			{
				bool flag = base.value != value;
				if (flag)
				{
					base.value = value;
					this.UpdateCheckmark();
					if (value)
					{
						this.OnOptionSelected<RadioButton>();
					}
				}
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00020A85 File Offset: 0x0001EC85
		public RadioButton()
			: this(null)
		{
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00020A90 File Offset: 0x0001EC90
		public RadioButton(string label)
			: base(label)
		{
			base.AddToClassList(RadioButton.ussClassName);
			base.visualInput.AddToClassList(RadioButton.inputUssClassName);
			base.labelElement.AddToClassList(RadioButton.labelUssClassName);
			this.m_CheckMark.RemoveFromHierarchy();
			this.m_CheckmarkBackground = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			this.m_CheckmarkBackground.Add(this.m_CheckMark);
			this.m_CheckmarkBackground.AddToClassList(RadioButton.checkmarkBackgroundUssClassName);
			this.m_CheckMark.AddToClassList(RadioButton.checkmarkUssClassName);
			base.visualInput.Add(this.m_CheckmarkBackground);
			this.UpdateCheckmark();
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnOptionAttachToPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnOptionDetachFromPanel), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00020B68 File Offset: 0x0001ED68
		private void OnOptionAttachToPanel(AttachToPanelEvent evt)
		{
			this.RegisterGroupBoxOption<RadioButton>();
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00020B72 File Offset: 0x0001ED72
		private void OnOptionDetachFromPanel(DetachFromPanelEvent evt)
		{
			this.UnregisterGroupBoxOption<RadioButton>();
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00020B7C File Offset: 0x0001ED7C
		protected override void InitLabel()
		{
			base.InitLabel();
			this.m_Label.AddToClassList(RadioButton.textUssClassName);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00020B98 File Offset: 0x0001ED98
		protected override void ToggleValue()
		{
			bool flag = !this.value;
			if (flag)
			{
				this.value = true;
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00020BBD File Offset: 0x0001EDBD
		void IGroupBoxOption.SetSelected(bool selected)
		{
			this.value = selected;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00020BC8 File Offset: 0x0001EDC8
		public override void SetValueWithoutNotify(bool newValue)
		{
			base.SetValueWithoutNotify(newValue);
			this.UpdateCheckmark();
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00020BDA File Offset: 0x0001EDDA
		private void UpdateCheckmark()
		{
			this.m_CheckMark.style.display = (this.value ? DisplayStyle.Flex : DisplayStyle.None);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00020C00 File Offset: 0x0001EE00
		protected override void UpdateMixedValueContent()
		{
			base.UpdateMixedValueContent();
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				this.m_CheckmarkBackground.RemoveFromHierarchy();
			}
			else
			{
				this.m_CheckmarkBackground.Add(this.m_CheckMark);
				base.visualInput.Add(this.m_CheckmarkBackground);
			}
		}

		// Token: 0x040003F2 RID: 1010
		public new static readonly string ussClassName = "unity-radio-button";

		// Token: 0x040003F3 RID: 1011
		public new static readonly string labelUssClassName = RadioButton.ussClassName + "__label";

		// Token: 0x040003F4 RID: 1012
		public new static readonly string inputUssClassName = RadioButton.ussClassName + "__input";

		// Token: 0x040003F5 RID: 1013
		public static readonly string checkmarkBackgroundUssClassName = RadioButton.ussClassName + "__checkmark-background";

		// Token: 0x040003F6 RID: 1014
		public static readonly string checkmarkUssClassName = RadioButton.ussClassName + "__checkmark";

		// Token: 0x040003F7 RID: 1015
		public static readonly string textUssClassName = RadioButton.ussClassName + "__text";

		// Token: 0x040003F8 RID: 1016
		private VisualElement m_CheckmarkBackground;

		// Token: 0x020000FD RID: 253
		public new class UxmlFactory : UxmlFactory<RadioButton, RadioButton.UxmlTraits>
		{
		}

		// Token: 0x020000FE RID: 254
		public new class UxmlTraits : BaseFieldTraits<bool, UxmlBoolAttributeDescription>
		{
			// Token: 0x06000740 RID: 1856 RVA: 0x00020CDC File Offset: 0x0001EEDC
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				((RadioButton)ve).text = this.m_Text.GetValueFromBag(bag, cc);
			}

			// Token: 0x040003F9 RID: 1017
			private UxmlStringAttributeDescription m_Text = new UxmlStringAttributeDescription
			{
				name = "text"
			};
		}
	}
}
