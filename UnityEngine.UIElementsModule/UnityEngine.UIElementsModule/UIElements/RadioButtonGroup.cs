using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000FF RID: 255
	public class RadioButtonGroup : BaseField<int>, IGroupBox
	{
		// Token: 0x1700015C RID: 348
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00020D24 File Offset: 0x0001EF24
		public IEnumerable<string> choices
		{
			set
			{
				bool flag = !value.HasValues();
				if (flag)
				{
					this.m_RadioButtonContainer.Clear();
					bool flag2 = base.panel != null;
					if (!flag2)
					{
						foreach (RadioButton radioButton in this.m_RadioButtons)
						{
							radioButton.UnregisterValueChangedCallback(this.m_RadioButtonValueChangedCallback);
						}
						this.m_RadioButtons.Clear();
					}
				}
				else
				{
					int num = 0;
					foreach (string text in value)
					{
						bool flag3 = num < this.m_RadioButtons.Count;
						if (flag3)
						{
							this.m_RadioButtons[num].text = text;
							this.m_RadioButtonContainer.Insert(num, this.m_RadioButtons[num]);
						}
						else
						{
							RadioButton radioButton2 = new RadioButton
							{
								text = text
							};
							radioButton2.RegisterValueChangedCallback(this.m_RadioButtonValueChangedCallback);
							this.m_RadioButtons.Add(radioButton2);
							this.m_RadioButtonContainer.Add(radioButton2);
						}
						num++;
					}
					int num2 = this.m_RadioButtons.Count - 1;
					for (int i = num2; i >= num; i--)
					{
						this.m_RadioButtons[i].RemoveFromHierarchy();
					}
					this.UpdateRadioButtons();
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00020ED0 File Offset: 0x0001F0D0
		public override VisualElement contentContainer
		{
			get
			{
				return this.m_RadioButtonContainer ?? this;
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00020EDD File Offset: 0x0001F0DD
		public RadioButtonGroup()
			: this(null, null)
		{
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00020EEC File Offset: 0x0001F0EC
		public RadioButtonGroup(string label, List<string> radioButtonChoices = null)
			: base(label, null)
		{
			base.AddToClassList(RadioButtonGroup.ussClassName);
			VisualElement visualInput = base.visualInput;
			VisualElement visualElement = new VisualElement();
			visualElement.name = RadioButtonGroup.containerUssClassName;
			VisualElement visualElement2 = visualElement;
			this.m_RadioButtonContainer = visualElement;
			visualInput.Add(visualElement2);
			this.m_RadioButtonContainer.AddToClassList(RadioButtonGroup.containerUssClassName);
			this.m_RadioButtonValueChangedCallback = new EventCallback<ChangeEvent<bool>>(this.RadioButtonValueChangedCallback);
			this.choices = radioButtonChoices;
			this.value = -1;
			base.visualInput.focusable = false;
			base.delegatesFocus = true;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00020F88 File Offset: 0x0001F188
		private void RadioButtonValueChangedCallback(ChangeEvent<bool> evt)
		{
			bool newValue = evt.newValue;
			if (newValue)
			{
				this.value = this.m_RadioButtons.IndexOf(evt.target as RadioButton);
				evt.StopPropagation();
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00020FC6 File Offset: 0x0001F1C6
		public override void SetValueWithoutNotify(int newValue)
		{
			base.SetValueWithoutNotify(newValue);
			this.UpdateRadioButtons();
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00020FD8 File Offset: 0x0001F1D8
		private void UpdateRadioButtons()
		{
			bool flag = this.value >= 0 && this.value < this.m_RadioButtons.Count;
			if (flag)
			{
				this.m_RadioButtons[this.value].value = true;
			}
			else
			{
				foreach (RadioButton radioButton in this.m_RadioButtons)
				{
					radioButton.value = false;
				}
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00021074 File Offset: 0x0001F274
		void IGroupBox.OnOptionAdded(IGroupBoxOption option)
		{
			RadioButton radioButton = option as RadioButton;
			bool flag = radioButton == null;
			if (flag)
			{
				throw new ArgumentException("[UI Toolkit] Internal group box error. Expected a radio button element. Please report this using Help -> Report a bug...");
			}
			bool flag2 = this.m_RadioButtons.Contains(radioButton);
			if (!flag2)
			{
				radioButton.RegisterValueChangedCallback(this.m_RadioButtonValueChangedCallback);
				int num = this.m_RadioButtonContainer.IndexOf(radioButton);
				bool flag3 = num < 0 || num > this.m_RadioButtons.Count;
				if (flag3)
				{
					this.m_RadioButtons.Add(radioButton);
					this.m_RadioButtonContainer.Add(radioButton);
				}
				else
				{
					this.m_RadioButtons.Insert(num, radioButton);
				}
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00021114 File Offset: 0x0001F314
		void IGroupBox.OnOptionRemoved(IGroupBoxOption option)
		{
			RadioButton radioButton = option as RadioButton;
			bool flag = radioButton == null;
			if (flag)
			{
				throw new ArgumentException("[UI Toolkit] Internal group box error. Expected a radio button element. Please report this using Help -> Report a bug...");
			}
			int num = this.m_RadioButtons.IndexOf(radioButton);
			radioButton.UnregisterValueChangedCallback(this.m_RadioButtonValueChangedCallback);
			this.m_RadioButtons.Remove(radioButton);
			bool flag2 = this.value == num;
			if (flag2)
			{
				this.value = -1;
			}
		}

		// Token: 0x040003FA RID: 1018
		public new static readonly string ussClassName = "unity-radio-button-group";

		// Token: 0x040003FB RID: 1019
		public static readonly string containerUssClassName = RadioButtonGroup.ussClassName + "__container";

		// Token: 0x040003FC RID: 1020
		private List<RadioButton> m_RadioButtons = new List<RadioButton>();

		// Token: 0x040003FD RID: 1021
		private EventCallback<ChangeEvent<bool>> m_RadioButtonValueChangedCallback;

		// Token: 0x040003FE RID: 1022
		private VisualElement m_RadioButtonContainer;

		// Token: 0x02000100 RID: 256
		public new class UxmlFactory : UxmlFactory<RadioButtonGroup, RadioButtonGroup.UxmlTraits>
		{
		}

		// Token: 0x02000101 RID: 257
		public new class UxmlTraits : BaseFieldTraits<int, UxmlIntAttributeDescription>
		{
			// Token: 0x0600074D RID: 1869 RVA: 0x000211A4 File Offset: 0x0001F3A4
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				RadioButtonGroup radioButtonGroup = (RadioButtonGroup)ve;
				radioButtonGroup.choices = BaseField<int>.UxmlTraits.ParseChoiceList(this.m_Choices.GetValueFromBag(bag, cc));
			}

			// Token: 0x040003FF RID: 1023
			private UxmlStringAttributeDescription m_Choices = new UxmlStringAttributeDescription
			{
				name = "choices"
			};
		}
	}
}
