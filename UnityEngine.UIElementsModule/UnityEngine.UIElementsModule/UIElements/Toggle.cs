using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200011C RID: 284
	public class Toggle : BaseBoolField
	{
		// Token: 0x06000805 RID: 2053 RVA: 0x000254DC File Offset: 0x000236DC
		public Toggle()
			: this(null)
		{
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000254E8 File Offset: 0x000236E8
		public Toggle(string label)
			: base(label)
		{
			base.AddToClassList(Toggle.ussClassName);
			base.visualInput.AddToClassList(Toggle.inputUssClassName);
			base.labelElement.AddToClassList(Toggle.labelUssClassName);
			this.m_CheckMark.AddToClassList(Toggle.checkmarkUssClassName);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0002553D File Offset: 0x0002373D
		protected override void InitLabel()
		{
			base.InitLabel();
			this.m_Label.AddToClassList(Toggle.textUssClassName);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00025558 File Offset: 0x00023758
		protected override void UpdateMixedValueContent()
		{
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				base.visualInput.pseudoStates &= ~PseudoStates.Checked;
				base.pseudoStates &= ~PseudoStates.Checked;
				this.m_CheckMark.AddToClassList(Toggle.mixedValuesUssClassName);
			}
			else
			{
				this.m_CheckMark.RemoveFromClassList(Toggle.mixedValuesUssClassName);
				bool value = this.value;
				if (value)
				{
					base.visualInput.pseudoStates |= PseudoStates.Checked;
					base.pseudoStates |= PseudoStates.Checked;
				}
				else
				{
					base.visualInput.pseudoStates &= ~PseudoStates.Checked;
					base.pseudoStates &= ~PseudoStates.Checked;
				}
			}
		}

		// Token: 0x0400048B RID: 1163
		public new static readonly string ussClassName = "unity-toggle";

		// Token: 0x0400048C RID: 1164
		public new static readonly string labelUssClassName = Toggle.ussClassName + "__label";

		// Token: 0x0400048D RID: 1165
		public new static readonly string inputUssClassName = Toggle.ussClassName + "__input";

		// Token: 0x0400048E RID: 1166
		[Obsolete]
		public static readonly string noTextVariantUssClassName = Toggle.ussClassName + "--no-text";

		// Token: 0x0400048F RID: 1167
		public static readonly string checkmarkUssClassName = Toggle.ussClassName + "__checkmark";

		// Token: 0x04000490 RID: 1168
		public static readonly string textUssClassName = Toggle.ussClassName + "__text";

		// Token: 0x04000491 RID: 1169
		public static readonly string mixedValuesUssClassName = Toggle.ussClassName + "__mixed-values";

		// Token: 0x0200011D RID: 285
		public new class UxmlFactory : UxmlFactory<Toggle, Toggle.UxmlTraits>
		{
		}

		// Token: 0x0200011E RID: 286
		public new class UxmlTraits : BaseFieldTraits<bool, UxmlBoolAttributeDescription>
		{
			// Token: 0x0600080B RID: 2059 RVA: 0x000256B0 File Offset: 0x000238B0
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				((Toggle)ve).text = this.m_Text.GetValueFromBag(bag, cc);
			}

			// Token: 0x04000492 RID: 1170
			private UxmlStringAttributeDescription m_Text = new UxmlStringAttributeDescription
			{
				name = "text"
			};
		}
	}
}
