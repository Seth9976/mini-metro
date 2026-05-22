using System;
using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000119 RID: 281
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public abstract class TextValueField<TValueType> : TextInputBaseField<TValueType>, IValueField<TValueType>
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0002500B File Offset: 0x0002320B
		private TextValueField<TValueType>.TextValueInput textValueInput
		{
			get
			{
				return (TextValueField<TValueType>.TextValueInput)base.textInputBase;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00025018 File Offset: 0x00023218
		public string formatString
		{
			get
			{
				return this.textValueInput.formatString;
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00025025 File Offset: 0x00023225
		protected TextValueField(string label, int maxLength, TextValueField<TValueType>.TextValueInput textValueInput)
			: base(label, maxLength, '\0', textValueInput)
		{
			base.textEdition.UpdateText(this.ValueToString(base.rawValue));
			base.onIsReadOnlyChanged += this.OnIsReadOnlyChanged;
		}

		// Token: 0x060007E8 RID: 2024
		public abstract void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue);

		// Token: 0x060007E9 RID: 2025 RVA: 0x00025060 File Offset: 0x00023260
		public void StartDragging()
		{
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				this.value = default(TValueType);
			}
			this.textValueInput.StartDragging();
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00025096 File Offset: 0x00023296
		public void StopDragging()
		{
			this.textValueInput.StopDragging();
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x000250A5 File Offset: 0x000232A5
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x000250AD File Offset: 0x000232AD
		public override TValueType value
		{
			get
			{
				return base.value;
			}
			set
			{
				base.value = value;
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000250B8 File Offset: 0x000232B8
		internal override void UpdateValueFromText()
		{
			this.m_UpdateTextFromValue = false;
			try
			{
				this.value = this.StringToValue(base.text);
			}
			finally
			{
				this.m_UpdateTextFromValue = true;
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00025100 File Offset: 0x00023300
		internal override void UpdateTextFromValue()
		{
			bool updateTextFromValue = this.m_UpdateTextFromValue;
			if (updateTextFromValue)
			{
				base.text = this.ValueToString(base.rawValue);
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0002512D File Offset: 0x0002332D
		private void OnIsReadOnlyChanged(bool newValue)
		{
			this.EnableLabelDragger(!newValue);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x000080AE File Offset: 0x000062AE
		internal virtual bool CanTryParse(string textString)
		{
			return false;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0002513B File Offset: 0x0002333B
		protected void AddLabelDragger<TDraggerType>()
		{
			this.m_Dragger = new FieldMouseDragger<TDraggerType>((IValueField<TDraggerType>)this);
			this.EnableLabelDragger(!base.isReadOnly);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00025160 File Offset: 0x00023360
		private void EnableLabelDragger(bool enable)
		{
			bool flag = this.m_Dragger != null;
			if (flag)
			{
				this.m_Dragger.SetDragZone(enable ? base.labelElement : null);
				base.labelElement.EnableInClassList(BaseField<TValueType>.labelDraggerVariantUssClassName, enable);
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x000251A8 File Offset: 0x000233A8
		public override void SetValueWithoutNotify(TValueType newValue)
		{
			bool flag = this.m_ForceUpdateDisplay || (this.m_UpdateTextFromValue && !EqualityComparer<TValueType>.Default.Equals(base.rawValue, newValue));
			base.SetValueWithoutNotify(newValue);
			bool flag2 = flag;
			if (flag2)
			{
				base.textEdition.UpdateText(this.ValueToString(base.rawValue));
			}
			this.m_ForceUpdateDisplay = false;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00025210 File Offset: 0x00023410
		[EventInterest(new Type[]
		{
			typeof(BlurEvent),
			typeof(FocusEvent)
		})]
		protected override void ExecuteDefaultAction(EventBase evt)
		{
			base.ExecuteDefaultAction(evt);
			bool flag = evt == null;
			if (!flag)
			{
				bool flag2 = evt.eventTypeId == EventBase<BlurEvent>.TypeId();
				if (flag2)
				{
					bool showMixedValue = base.showMixedValue;
					if (showMixedValue)
					{
						this.UpdateMixedValueContent();
					}
					else
					{
						bool flag3 = string.IsNullOrEmpty(base.text);
						if (flag3)
						{
							base.textInputBase.UpdateTextFromValue();
						}
						else
						{
							base.textInputBase.UpdateValueFromText();
							base.textInputBase.UpdateTextFromValue();
						}
					}
				}
				else
				{
					bool flag4 = evt.eventTypeId == EventBase<FocusEvent>.TypeId();
					if (flag4)
					{
						bool flag5 = base.showMixedValue && base.textInputBase.textElement.hasFocus;
						if (flag5)
						{
							base.textInputBase.text = "";
						}
					}
				}
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x000252E0 File Offset: 0x000234E0
		internal override void OnViewDataReady()
		{
			this.m_ForceUpdateDisplay = true;
			base.OnViewDataReady();
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x000252F1 File Offset: 0x000234F1
		internal override void RegisterEditingCallbacks()
		{
			base.RegisterEditingCallbacks();
			base.labelElement.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(base.StartEditing), TrickleDown.TrickleDown);
			base.labelElement.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(base.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002532D File Offset: 0x0002352D
		internal override void UnregisterEditingCallbacks()
		{
			base.UnregisterEditingCallbacks();
			base.labelElement.UnregisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(base.StartEditing), TrickleDown.TrickleDown);
			base.labelElement.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(base.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x04000486 RID: 1158
		private BaseFieldMouseDragger m_Dragger;

		// Token: 0x04000487 RID: 1159
		private bool m_ForceUpdateDisplay;

		// Token: 0x0200011A RID: 282
		protected abstract class TextValueInput : TextInputBaseField<TValueType>.TextInputBase
		{
			// Token: 0x17000184 RID: 388
			// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00025369 File Offset: 0x00023569
			private TextValueField<TValueType> textValueFieldParent
			{
				get
				{
					return (TextValueField<TValueType>)base.parent;
				}
			}

			// Token: 0x060007F9 RID: 2041 RVA: 0x00025376 File Offset: 0x00023576
			protected TextValueInput()
			{
				base.textEdition.AcceptCharacter = new Func<char, bool>(this.AcceptCharacter);
			}

			// Token: 0x060007FA RID: 2042 RVA: 0x0002539C File Offset: 0x0002359C
			internal override bool AcceptCharacter(char c)
			{
				return base.AcceptCharacter(c) && c != '\0' && this.allowedCharacters.IndexOf(c) != -1;
			}

			// Token: 0x17000185 RID: 389
			// (get) Token: 0x060007FB RID: 2043
			protected abstract string allowedCharacters { get; }

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x060007FC RID: 2044 RVA: 0x000253CF File Offset: 0x000235CF
			// (set) Token: 0x060007FD RID: 2045 RVA: 0x000253D7 File Offset: 0x000235D7
			public string formatString { get; set; }

			// Token: 0x060007FE RID: 2046
			public abstract void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue);

			// Token: 0x060007FF RID: 2047 RVA: 0x000253E0 File Offset: 0x000235E0
			public void StartDragging()
			{
				base.isDragging = true;
				base.SelectNone();
				base.MarkDirtyRepaint();
			}

			// Token: 0x06000800 RID: 2048 RVA: 0x000253FC File Offset: 0x000235FC
			public void StopDragging()
			{
				bool isDelayed = this.textValueFieldParent.isDelayed;
				if (isDelayed)
				{
					base.UpdateValueFromText();
				}
				base.isDragging = false;
				base.SelectAll();
				base.MarkDirtyRepaint();
			}

			// Token: 0x06000801 RID: 2049
			protected abstract string ValueToString(TValueType value);

			// Token: 0x06000802 RID: 2050 RVA: 0x00025438 File Offset: 0x00023638
			protected override TValueType StringToValue(string str)
			{
				return base.StringToValue(str);
			}
		}
	}
}
