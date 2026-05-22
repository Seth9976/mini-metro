using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000BC RID: 188
	public class TextField : TextInputBaseField<string>
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x000186BB File Offset: 0x000168BB
		private TextField.TextInput textInput
		{
			get
			{
				return (TextField.TextInput)base.textInputBase;
			}
		}

		// Token: 0x170000EE RID: 238
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x000186C8 File Offset: 0x000168C8
		public bool multiline
		{
			set
			{
				this.textInput.multiline = value;
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000186D8 File Offset: 0x000168D8
		public TextField()
			: this(null)
		{
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000186E3 File Offset: 0x000168E3
		public TextField(string label)
			: this(label, -1, false, false, '*')
		{
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000186F4 File Offset: 0x000168F4
		public TextField(string label, int maxLength, bool multiline, bool isPasswordField, char maskChar)
			: base(label, maxLength, maskChar, new TextField.TextInput())
		{
			base.AddToClassList(TextField.ussClassName);
			base.labelElement.AddToClassList(TextField.labelUssClassName);
			base.visualInput.AddToClassList(TextField.inputUssClassName);
			base.pickingMode = PickingMode.Ignore;
			this.SetValueWithoutNotify("");
			this.multiline = multiline;
			base.isPasswordField = isPasswordField;
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00018768 File Offset: 0x00016968
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00018780 File Offset: 0x00016980
		public override string value
		{
			get
			{
				return base.value;
			}
			set
			{
				base.value = value;
				base.textEdition.UpdateText(base.rawValue);
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001879D File Offset: 0x0001699D
		public override void SetValueWithoutNotify(string newValue)
		{
			base.SetValueWithoutNotify(newValue);
			((INotifyValueChanged<string>)this.textInput.textElement).SetValueWithoutNotify(base.rawValue);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x000187BF File Offset: 0x000169BF
		internal override void UpdateTextFromValue()
		{
			this.SetValueWithoutNotify(base.rawValue);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000187D0 File Offset: 0x000169D0
		[EventInterest(new Type[] { typeof(BlurEvent) })]
		protected override void ExecuteDefaultAction(EventBase evt)
		{
			base.ExecuteDefaultAction(evt);
			bool flag;
			if (base.isDelayed)
			{
				long? num = ((evt != null) ? new long?(evt.eventTypeId) : null);
				long num2 = EventBase<BlurEvent>.TypeId();
				flag = (num.GetValueOrDefault() == num2) & (num != null);
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				this.value = base.text;
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00018838 File Offset: 0x00016A38
		internal override void OnViewDataReady()
		{
			base.OnViewDataReady();
			string fullHierarchicalViewDataKey = base.GetFullHierarchicalViewDataKey();
			base.OverwriteFromViewData(this, fullHierarchicalViewDataKey);
			base.text = base.rawValue;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001886A File Offset: 0x00016A6A
		protected override string ValueToString(string value)
		{
			return value;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001886A File Offset: 0x00016A6A
		protected override string StringToValue(string str)
		{
			return str;
		}

		// Token: 0x040002E8 RID: 744
		public new static readonly string ussClassName = "unity-text-field";

		// Token: 0x040002E9 RID: 745
		public new static readonly string labelUssClassName = TextField.ussClassName + "__label";

		// Token: 0x040002EA RID: 746
		public new static readonly string inputUssClassName = TextField.ussClassName + "__input";

		// Token: 0x020000BD RID: 189
		public new class UxmlFactory : UxmlFactory<TextField, TextField.UxmlTraits>
		{
		}

		// Token: 0x020000BE RID: 190
		public new class UxmlTraits : TextInputBaseField<string>.UxmlTraits
		{
			// Token: 0x0600056F RID: 1391 RVA: 0x000188AC File Offset: 0x00016AAC
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				TextField textField = (TextField)ve;
				textField.multiline = this.m_Multiline.GetValueFromBag(bag, cc);
				base.Init(ve, bag, cc);
				string empty = string.Empty;
				bool flag = TextField.UxmlTraits.k_Value.TryGetValueFromBag(bag, cc, ref empty);
				if (flag)
				{
					textField.SetValueWithoutNotify(empty);
				}
			}

			// Token: 0x040002EB RID: 747
			private static readonly UxmlStringAttributeDescription k_Value = new UxmlStringAttributeDescription
			{
				name = "value",
				obsoleteNames = new string[] { "text" }
			};

			// Token: 0x040002EC RID: 748
			private UxmlBoolAttributeDescription m_Multiline = new UxmlBoolAttributeDescription
			{
				name = "multiline"
			};
		}

		// Token: 0x020000BF RID: 191
		private class TextInput : TextInputBaseField<string>.TextInputBase
		{
			// Token: 0x170000F0 RID: 240
			// (set) Token: 0x06000572 RID: 1394 RVA: 0x00018960 File Offset: 0x00016B60
			public bool multiline
			{
				set
				{
					bool flag = base.textEdition.multiline == value;
					if (!flag)
					{
						base.textEdition.multiline = value;
						if (value)
						{
							base.SetMultiline();
						}
						else
						{
							base.text = base.text.Replace("\n", "");
							base.SetSingleLine();
						}
					}
				}
			}

			// Token: 0x170000F1 RID: 241
			// (set) Token: 0x06000573 RID: 1395 RVA: 0x000189C4 File Offset: 0x00016BC4
			public override bool isPasswordField
			{
				set
				{
					base.isPasswordField = value;
					if (value)
					{
						this.multiline = false;
					}
				}
			}

			// Token: 0x06000574 RID: 1396 RVA: 0x0001886A File Offset: 0x00016A6A
			protected override string StringToValue(string str)
			{
				return str;
			}
		}
	}
}
