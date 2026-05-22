using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C0 RID: 192
	public abstract class TextInputBaseField<TValueType> : BaseField<TValueType>
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x000189F0 File Offset: 0x00016BF0
		protected internal TextInputBaseField<TValueType>.TextInputBase textInputBase
		{
			get
			{
				return this.m_TextInputBase;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x000189F8 File Offset: 0x00016BF8
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00018A05 File Offset: 0x00016C05
		public string text
		{
			get
			{
				return this.m_TextInputBase.text;
			}
			protected internal set
			{
				this.m_TextInputBase.text = value;
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000579 RID: 1401 RVA: 0x00018A14 File Offset: 0x00016C14
		// (remove) Token: 0x0600057A RID: 1402 RVA: 0x00018A4C File Offset: 0x00016C4C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		protected event Action<bool> onIsReadOnlyChanged;

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00018A81 File Offset: 0x00016C81
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00018A8E File Offset: 0x00016C8E
		public bool isReadOnly
		{
			get
			{
				return this.textEdition.isReadOnly;
			}
			set
			{
				this.textEdition.isReadOnly = value;
				Action<bool> action = this.onIsReadOnlyChanged;
				if (action != null)
				{
					action(value);
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00018AB4 File Offset: 0x00016CB4
		public bool isPasswordField
		{
			set
			{
				bool flag = this.m_TextInputBase.isPasswordField == value;
				if (!flag)
				{
					this.m_TextInputBase.isPasswordField = value;
					this.m_TextInputBase.IncrementVersion(VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00018AF4 File Offset: 0x00016CF4
		public bool autoCorrection
		{
			set
			{
				this.textEdition.autoCorrection = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00018B03 File Offset: 0x00016D03
		public bool hideMobileInput
		{
			set
			{
				this.textEdition.hideMobileInput = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00018B12 File Offset: 0x00016D12
		public TouchScreenKeyboardType keyboardType
		{
			set
			{
				this.textEdition.keyboardType = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00018B21 File Offset: 0x00016D21
		public ITextEdition textEdition
		{
			get
			{
				return this.m_TextInputBase.textElement.edition;
			}
		}

		// Token: 0x170000FA RID: 250
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00018B33 File Offset: 0x00016D33
		public int maxLength
		{
			set
			{
				this.textEdition.maxLength = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00018B42 File Offset: 0x00016D42
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00018B4F File Offset: 0x00016D4F
		public bool isDelayed
		{
			get
			{
				return this.textEdition.isDelayed;
			}
			set
			{
				this.textEdition.isDelayed = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x00018B5E File Offset: 0x00016D5E
		public char maskChar
		{
			set
			{
				this.textEdition.maskChar = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00018B6D File Offset: 0x00016D6D
		private protected override bool canSwitchToMixedValue
		{
			get
			{
				return !this.textInputBase.textElement.hasFocus || (this.textInputBase.textElement.hasFocus && this.focusController != null && this.focusController.IsPendingFocus(this));
			}
		}

		// Token: 0x06000587 RID: 1415
		protected abstract string ValueToString(TValueType value);

		// Token: 0x06000588 RID: 1416
		protected abstract TValueType StringToValue(string str);

		// Token: 0x06000589 RID: 1417 RVA: 0x00018BB0 File Offset: 0x00016DB0
		protected TextInputBaseField(string label, int maxLength, char maskChar, TextInputBaseField<TValueType>.TextInputBase textInputBase)
			: base(label, textInputBase)
		{
			base.tabIndex = 0;
			base.delegatesFocus = true;
			base.labelElement.tabIndex = -1;
			base.AddToClassList(TextInputBaseField<TValueType>.ussClassName);
			base.labelElement.AddToClassList(TextInputBaseField<TValueType>.labelUssClassName);
			base.visualInput.AddToClassList(TextInputBaseField<TValueType>.inputUssClassName);
			base.visualInput.AddToClassList(TextInputBaseField<TValueType>.singleLineInputUssClassName);
			this.m_TextInputBase = textInputBase;
			this.m_TextInputBase.maxLength = maxLength;
			this.m_TextInputBase.maskChar = maskChar;
			base.RegisterCallback<CustomStyleResolvedEvent>(new EventCallback<CustomStyleResolvedEvent>(this.OnFieldCustomStyleResolved), TrickleDown.NoTrickleDown);
			this.m_UpdateTextFromValue = true;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00018C61 File Offset: 0x00016E61
		private void OnFieldCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			this.m_TextInputBase.OnInputCustomStyleResolved(e);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00018C74 File Offset: 0x00016E74
		[EventInterest(new Type[]
		{
			typeof(NavigationSubmitEvent),
			typeof(FocusInEvent),
			typeof(FocusEvent),
			typeof(BlurEvent)
		})]
		protected override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			base.ExecuteDefaultActionAtTarget(evt);
			bool isReadOnly = this.textEdition.isReadOnly;
			if (!isReadOnly)
			{
				bool flag = evt.eventTypeId == EventBase<NavigationSubmitEvent>.TypeId() && evt.leafTarget != this.textInputBase.textElement;
				if (flag)
				{
					this.textInputBase.textElement.Focus();
				}
				else
				{
					bool flag2 = evt.eventTypeId == EventBase<FocusInEvent>.TypeId();
					if (flag2)
					{
						bool showMixedValue = base.showMixedValue;
						if (showMixedValue)
						{
							((INotifyValueChanged<string>)this.textInputBase.textElement).SetValueWithoutNotify(null);
						}
						bool flag3 = evt.leafTarget == this || evt.leafTarget == base.labelElement;
						if (flag3)
						{
							this.m_VisualInputTabIndex = this.textInputBase.textElement.tabIndex;
							this.textInputBase.textElement.tabIndex = -1;
						}
					}
					else
					{
						bool flag4 = evt.eventTypeId == EventBase<FocusEvent>.TypeId();
						if (flag4)
						{
							base.delegatesFocus = false;
						}
						else
						{
							bool flag5 = evt.eventTypeId == EventBase<BlurEvent>.TypeId();
							if (flag5)
							{
								bool showMixedValue2 = base.showMixedValue;
								if (showMixedValue2)
								{
									this.UpdateMixedValueContent();
								}
								base.delegatesFocus = true;
								bool flag6 = evt.leafTarget == this || evt.leafTarget == base.labelElement;
								if (flag6)
								{
									this.textInputBase.textElement.tabIndex = this.m_VisualInputTabIndex;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00018DE8 File Offset: 0x00016FE8
		protected override void UpdateMixedValueContent()
		{
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				bool updateTextFromValue = this.m_UpdateTextFromValue;
				if (updateTextFromValue)
				{
					((INotifyValueChanged<string>)this.textInputBase.textElement).SetValueWithoutNotify(BaseField<TValueType>.mixedValueString);
				}
				base.AddToClassList(BaseField<TValueType>.mixedValueLabelUssClassName);
				VisualElement visualInput = base.visualInput;
				if (visualInput != null)
				{
					visualInput.AddToClassList(BaseField<TValueType>.mixedValueLabelUssClassName);
				}
			}
			else
			{
				this.UpdateTextFromValue();
				VisualElement visualInput2 = base.visualInput;
				if (visualInput2 != null)
				{
					visualInput2.RemoveFromClassList(BaseField<TValueType>.mixedValueLabelUssClassName);
				}
				base.RemoveFromClassList(BaseField<TValueType>.mixedValueLabelUssClassName);
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00018E75 File Offset: 0x00017075
		internal virtual void UpdateValueFromText()
		{
			this.value = this.StringToValue(this.text);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00002F4A File Offset: 0x0000114A
		internal virtual void UpdateTextFromValue()
		{
		}

		// Token: 0x040002ED RID: 749
		private static CustomStyleProperty<Color> s_SelectionColorProperty = new CustomStyleProperty<Color>("--unity-selection-color");

		// Token: 0x040002EE RID: 750
		private static CustomStyleProperty<Color> s_CursorColorProperty = new CustomStyleProperty<Color>("--unity-cursor-color");

		// Token: 0x040002EF RID: 751
		private int m_VisualInputTabIndex;

		// Token: 0x040002F0 RID: 752
		private TextInputBaseField<TValueType>.TextInputBase m_TextInputBase;

		// Token: 0x040002F1 RID: 753
		internal bool m_UpdateTextFromValue;

		// Token: 0x040002F2 RID: 754
		public new static readonly string ussClassName = "unity-base-text-field";

		// Token: 0x040002F3 RID: 755
		public new static readonly string labelUssClassName = TextInputBaseField<TValueType>.ussClassName + "__label";

		// Token: 0x040002F4 RID: 756
		public new static readonly string inputUssClassName = TextInputBaseField<TValueType>.ussClassName + "__input";

		// Token: 0x040002F5 RID: 757
		internal static readonly string multilineContainerClassName = TextInputBaseField<TValueType>.ussClassName + "__multiline-container";

		// Token: 0x040002F6 RID: 758
		public static readonly string singleLineInputUssClassName = TextInputBaseField<TValueType>.inputUssClassName + "--single-line";

		// Token: 0x040002F7 RID: 759
		public static readonly string multilineInputUssClassName = TextInputBaseField<TValueType>.inputUssClassName + "--multiline";

		// Token: 0x040002F8 RID: 760
		internal static readonly string multilineInputWithScrollViewUssClassName = TextInputBaseField<TValueType>.multilineInputUssClassName + "--scroll-view";

		// Token: 0x040002F9 RID: 761
		public static readonly string textInputUssName = "unity-text-input";

		// Token: 0x020000C1 RID: 193
		public new class UxmlTraits : BaseFieldTraits<string, UxmlStringAttributeDescription>
		{
			// Token: 0x06000590 RID: 1424 RVA: 0x00018F44 File Offset: 0x00017144
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				TextInputBaseField<TValueType> textInputBaseField = (TextInputBaseField<TValueType>)ve;
				textInputBaseField.maxLength = this.m_MaxLength.GetValueFromBag(bag, cc);
				textInputBaseField.isPasswordField = this.m_Password.GetValueFromBag(bag, cc);
				textInputBaseField.isReadOnly = this.m_IsReadOnly.GetValueFromBag(bag, cc);
				textInputBaseField.isDelayed = this.m_IsDelayed.GetValueFromBag(bag, cc);
				textInputBaseField.hideMobileInput = this.m_HideMobileInput.GetValueFromBag(bag, cc);
				textInputBaseField.keyboardType = this.m_KeyboardType.GetValueFromBag(bag, cc);
				textInputBaseField.autoCorrection = this.m_AutoCorrection.GetValueFromBag(bag, cc);
				string valueFromBag = this.m_MaskCharacter.GetValueFromBag(bag, cc);
				textInputBaseField.maskChar = (string.IsNullOrEmpty(valueFromBag) ? '*' : valueFromBag[0]);
			}

			// Token: 0x040002FB RID: 763
			private UxmlIntAttributeDescription m_MaxLength = new UxmlIntAttributeDescription
			{
				name = "max-length",
				obsoleteNames = new string[] { "maxLength" },
				defaultValue = -1
			};

			// Token: 0x040002FC RID: 764
			private UxmlBoolAttributeDescription m_Password = new UxmlBoolAttributeDescription
			{
				name = "password"
			};

			// Token: 0x040002FD RID: 765
			private UxmlStringAttributeDescription m_MaskCharacter = new UxmlStringAttributeDescription
			{
				name = "mask-character",
				obsoleteNames = new string[] { "maskCharacter" },
				defaultValue = '*'.ToString()
			};

			// Token: 0x040002FE RID: 766
			private UxmlBoolAttributeDescription m_IsReadOnly = new UxmlBoolAttributeDescription
			{
				name = "readonly"
			};

			// Token: 0x040002FF RID: 767
			private UxmlBoolAttributeDescription m_IsDelayed = new UxmlBoolAttributeDescription
			{
				name = "is-delayed"
			};

			// Token: 0x04000300 RID: 768
			private UxmlBoolAttributeDescription m_HideMobileInput = new UxmlBoolAttributeDescription
			{
				name = "hide-mobile-input"
			};

			// Token: 0x04000301 RID: 769
			private UxmlEnumAttributeDescription<TouchScreenKeyboardType> m_KeyboardType = new UxmlEnumAttributeDescription<TouchScreenKeyboardType>
			{
				name = "keyboard-type"
			};

			// Token: 0x04000302 RID: 770
			private UxmlBoolAttributeDescription m_AutoCorrection = new UxmlBoolAttributeDescription
			{
				name = "auto-correction"
			};
		}

		// Token: 0x020000C2 RID: 194
		protected internal abstract class TextInputBase : VisualElement
		{
			// Token: 0x170000FE RID: 254
			// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001912B File Offset: 0x0001732B
			// (set) Token: 0x06000593 RID: 1427 RVA: 0x00019133 File Offset: 0x00017333
			internal TextElement textElement { get; private set; }

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001913C File Offset: 0x0001733C
			public ITextSelection textSelection
			{
				get
				{
					return this.textElement.selection;
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000595 RID: 1429 RVA: 0x00019149 File Offset: 0x00017349
			public ITextEdition textEdition
			{
				get
				{
					return this.textElement.edition;
				}
			}

			// Token: 0x06000596 RID: 1430 RVA: 0x00019156 File Offset: 0x00017356
			public void SelectAll()
			{
				this.textSelection.SelectAll();
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x00019165 File Offset: 0x00017365
			internal void SelectNone()
			{
				this.textSelection.SelectNone();
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000598 RID: 1432 RVA: 0x00019174 File Offset: 0x00017374
			internal string originalText
			{
				get
				{
					return this.textElement.originalText;
				}
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x00019181 File Offset: 0x00017381
			protected virtual TValueType StringToValue(string str)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600059A RID: 1434 RVA: 0x0001918C File Offset: 0x0001738C
			internal void UpdateValueFromText()
			{
				TextInputBaseField<TValueType> textInputBaseField = (TextInputBaseField<TValueType>)base.parent;
				textInputBaseField.UpdateValueFromText();
			}

			// Token: 0x0600059B RID: 1435 RVA: 0x000191B0 File Offset: 0x000173B0
			internal void UpdateTextFromValue()
			{
				TextInputBaseField<TValueType> textInputBaseField = (TextInputBaseField<TValueType>)base.parent;
				textInputBaseField.UpdateTextFromValue();
			}

			// Token: 0x0600059C RID: 1436 RVA: 0x000191D4 File Offset: 0x000173D4
			internal void MoveFocusToCompositeRoot()
			{
				TextInputBaseField<TValueType> textInputBaseField = (TextInputBaseField<TValueType>)base.parent;
				textInputBaseField.Focus();
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x0600059D RID: 1437 RVA: 0x000191F5 File Offset: 0x000173F5
			public bool isReadOnly
			{
				get
				{
					return this.textEdition.isReadOnly;
				}
			}

			// Token: 0x17000103 RID: 259
			// (set) Token: 0x0600059E RID: 1438 RVA: 0x00019202 File Offset: 0x00017402
			public int maxLength
			{
				set
				{
					this.textEdition.maxLength = value;
				}
			}

			// Token: 0x17000104 RID: 260
			// (set) Token: 0x0600059F RID: 1439 RVA: 0x00019211 File Offset: 0x00017411
			public char maskChar
			{
				set
				{
					this.textEdition.maskChar = value;
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00019220 File Offset: 0x00017420
			// (set) Token: 0x060005A1 RID: 1441 RVA: 0x0001922D File Offset: 0x0001742D
			public virtual bool isPasswordField
			{
				get
				{
					return this.textEdition.isPassword;
				}
				set
				{
					this.textEdition.isPassword = value;
				}
			}

			// Token: 0x17000106 RID: 262
			// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0001923C File Offset: 0x0001743C
			internal bool isDragging
			{
				[CompilerGenerated]
				set
				{
					this.<isDragging>k__BackingField = value;
				}
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00019245 File Offset: 0x00017445
			// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00019254 File Offset: 0x00017454
			public string text
			{
				get
				{
					return this.textElement.text;
				}
				set
				{
					bool flag = this.textElement.text == value;
					if (!flag)
					{
						this.textElement.text = value;
					}
				}
			}

			// Token: 0x060005A5 RID: 1445 RVA: 0x00019288 File Offset: 0x00017488
			internal TextInputBase()
			{
				base.delegatesFocus = true;
				this.textElement = new TextElement();
				this.textElement.parseEscapeSequences = false;
				this.textElement.selection.isSelectable = true;
				this.textEdition.isReadOnly = false;
				this.textEdition.keyboardType = TouchScreenKeyboardType.Default;
				this.textEdition.autoCorrection = false;
				this.textSelection.isSelectable = true;
				this.textElement.enableRichText = false;
				this.textSelection.selectAllOnFocus = true;
				this.textSelection.selectAllOnMouseUp = true;
				this.textElement.tabIndex = 0;
				ITextEdition textEdition = this.textEdition;
				textEdition.AcceptCharacter = (Func<char, bool>)Delegate.Combine(textEdition.AcceptCharacter, new Func<char, bool>(this.AcceptCharacter));
				ITextEdition textEdition2 = this.textEdition;
				textEdition2.UpdateScrollOffset = (Action<bool>)Delegate.Combine(textEdition2.UpdateScrollOffset, new Action<bool>(this.UpdateScrollOffset));
				ITextEdition textEdition3 = this.textEdition;
				textEdition3.UpdateValueFromText = (Action)Delegate.Combine(textEdition3.UpdateValueFromText, new Action(this.UpdateValueFromText));
				ITextEdition textEdition4 = this.textEdition;
				textEdition4.UpdateTextFromValue = (Action)Delegate.Combine(textEdition4.UpdateTextFromValue, new Action(this.UpdateTextFromValue));
				ITextEdition textEdition5 = this.textEdition;
				textEdition5.MoveFocusToCompositeRoot = (Action)Delegate.Combine(textEdition5.MoveFocusToCompositeRoot, new Action(this.MoveFocusToCompositeRoot));
				base.AddToClassList(TextInputBaseField<TValueType>.inputUssClassName);
				base.name = TextInputBaseField<string>.textInputUssName;
				this.SetSingleLine();
				base.RegisterCallback<CustomStyleResolvedEvent>(new EventCallback<CustomStyleResolvedEvent>(this.OnInputCustomStyleResolved), TrickleDown.NoTrickleDown);
				base.tabIndex = -1;
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x0000F536 File Offset: 0x0000D736
			private void MakeSureScrollViewDoesNotLeakEvents(ChangeEvent<float> evt)
			{
				evt.StopPropagation();
			}

			// Token: 0x060005A7 RID: 1447 RVA: 0x0001945C File Offset: 0x0001765C
			internal void SetSingleLine()
			{
				base.hierarchy.Clear();
				this.RemoveMultilineComponents();
				base.Add(this.textElement);
				base.AddToClassList(TextInputBaseField<TValueType>.singleLineInputUssClassName);
				this.textElement.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.innerTextElementUssClassName);
				this.textElement.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.TextElementOnGeometryChangedEvent), TrickleDown.NoTrickleDown);
				bool flag = this.scrollOffset != Vector2.zero;
				if (flag)
				{
					this.scrollOffset.y = 0f;
					this.UpdateScrollOffset(false);
				}
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x000194F4 File Offset: 0x000176F4
			internal void SetMultiline()
			{
				bool flag = !this.textEdition.multiline;
				if (!flag)
				{
					this.RemoveSingleLineComponents();
					this.RemoveMultilineComponents();
					bool flag2 = this.m_VerticalScrollerVisibility != ScrollerVisibility.Hidden && this.scrollView == null;
					if (flag2)
					{
						this.scrollView = new ScrollView();
						this.scrollView.Add(this.textElement);
						base.Add(this.scrollView);
						this.SetScrollViewMode();
						this.scrollView.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
						this.scrollView.verticalScrollerVisibility = this.m_VerticalScrollerVisibility;
						this.scrollView.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.innerScrollviewUssClassName);
						this.scrollView.contentViewport.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.innerViewportUssClassName);
						this.scrollView.contentContainer.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.innerContentContainerUssClassName);
						this.scrollView.contentContainer.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.ScrollViewOnGeometryChangedEvent), TrickleDown.NoTrickleDown);
						this.scrollView.verticalScroller.slider.RegisterValueChangedCallback(new EventCallback<ChangeEvent<float>>(this.MakeSureScrollViewDoesNotLeakEvents));
						this.scrollView.verticalScroller.slider.focusable = false;
						this.scrollView.horizontalScroller.slider.RegisterValueChangedCallback(new EventCallback<ChangeEvent<float>>(this.MakeSureScrollViewDoesNotLeakEvents));
						this.scrollView.horizontalScroller.slider.focusable = false;
						base.AddToClassList(TextInputBaseField<TValueType>.multilineInputWithScrollViewUssClassName);
						this.textElement.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.innerTextElementWithScrollViewUssClassName);
					}
					else
					{
						bool flag3 = this.multilineContainer == null;
						if (flag3)
						{
							this.textElement.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.TextElementOnGeometryChangedEvent), TrickleDown.NoTrickleDown);
							this.multilineContainer = new VisualElement
							{
								classList = { TextInputBaseField<TValueType>.multilineContainerClassName }
							};
							this.multilineContainer.Add(this.textElement);
							base.Add(this.multilineContainer);
							this.SetMultilineContainerStyle();
							base.AddToClassList(TextInputBaseField<TValueType>.multilineInputUssClassName);
							this.textElement.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.innerTextElementUssClassName);
						}
					}
				}
			}

			// Token: 0x060005A9 RID: 1449 RVA: 0x0001970C File Offset: 0x0001790C
			private void ScrollViewOnGeometryChangedEvent(GeometryChangedEvent e)
			{
				bool flag = e.oldRect.size == e.newRect.size;
				if (!flag)
				{
					this.UpdateScrollOffset(false);
				}
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x0001974C File Offset: 0x0001794C
			private void TextElementOnGeometryChangedEvent(GeometryChangedEvent e)
			{
				bool flag = e.oldRect.size == e.newRect.size;
				if (!flag)
				{
					bool flag2 = Math.Abs(e.oldRect.size.x - e.newRect.size.x) > 1E-30f;
					this.UpdateScrollOffset(false, flag2);
				}
			}

			// Token: 0x060005AB RID: 1451 RVA: 0x000197C0 File Offset: 0x000179C0
			internal void OnInputCustomStyleResolved(CustomStyleResolvedEvent e)
			{
				ICustomStyle customStyle = e.customStyle;
				Color color;
				bool flag = customStyle.TryGetValue(TextInputBaseField<TValueType>.s_SelectionColorProperty, out color);
				if (flag)
				{
					this.textSelection.selectionColor = color;
				}
				Color color2;
				bool flag2 = customStyle.TryGetValue(TextInputBaseField<TValueType>.s_CursorColorProperty, out color2);
				if (flag2)
				{
					this.textSelection.cursorColor = color2;
				}
				this.SetScrollViewMode();
				this.SetMultilineContainerStyle();
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x00019824 File Offset: 0x00017A24
			internal virtual bool AcceptCharacter(char c)
			{
				return !this.isReadOnly && base.enabledInHierarchy;
			}

			// Token: 0x060005AD RID: 1453 RVA: 0x00019847 File Offset: 0x00017A47
			internal void UpdateScrollOffset(bool isBackspace = false)
			{
				this.UpdateScrollOffset(isBackspace, false);
			}

			// Token: 0x060005AE RID: 1454 RVA: 0x00019854 File Offset: 0x00017A54
			internal void UpdateScrollOffset(bool isBackspace, bool widthChanged)
			{
				ITextSelection textSelection = this.textSelection;
				bool flag = textSelection.cursorIndex < 0;
				if (!flag)
				{
					bool flag2 = this.scrollView != null;
					if (flag2)
					{
						this.scrollOffset = this.GetScrollOffset(this.scrollView.scrollOffset.x, this.scrollView.scrollOffset.y, this.scrollView.contentViewport.layout.width, isBackspace, widthChanged);
						this.scrollView.scrollOffset = this.scrollOffset;
						this.m_ScrollViewWasClamped = this.scrollOffset.x > this.scrollView.scrollOffset.x || this.scrollOffset.y > this.scrollView.scrollOffset.y;
					}
					else
					{
						Vector3 position = this.textElement.transform.position;
						this.scrollOffset = this.GetScrollOffset(this.scrollOffset.x, this.scrollOffset.y, base.contentRect.width, isBackspace, widthChanged);
						position.y = -Mathf.Min(this.scrollOffset.y, Math.Abs(this.textElement.contentRect.height - base.contentRect.height));
						position.x = -this.scrollOffset.x;
						bool flag3 = !position.Equals(this.textElement.transform.position);
						if (flag3)
						{
							this.textElement.transform.position = position;
						}
					}
				}
			}

			// Token: 0x060005AF RID: 1455 RVA: 0x000199F8 File Offset: 0x00017BF8
			private Vector2 GetScrollOffset(float xOffset, float yOffset, float contentViewportWidth, bool isBackspace, bool widthChanged)
			{
				Vector2 cursorPosition = this.textSelection.cursorPosition;
				float cursorWidth = this.textSelection.cursorWidth;
				float num = xOffset;
				float num2 = yOffset;
				bool flag = Math.Abs(this.lastCursorPos.x - cursorPosition.x) > 0.05f || this.m_ScrollViewWasClamped || widthChanged;
				if (flag)
				{
					bool flag2 = cursorPosition.x > xOffset + contentViewportWidth - cursorWidth || (xOffset > 0f && widthChanged);
					if (flag2)
					{
						float num3 = Mathf.Ceil(cursorPosition.x + cursorWidth - contentViewportWidth);
						num = Mathf.Max(num3, 0f);
					}
					else
					{
						bool flag3 = cursorPosition.x < xOffset + 5f;
						if (flag3)
						{
							num = Mathf.Max(cursorPosition.x - 5f, 0f);
						}
					}
				}
				bool flag4 = this.textEdition.multiline && (Math.Abs(this.lastCursorPos.y - cursorPosition.y) > 0.05f || this.m_ScrollViewWasClamped);
				if (flag4)
				{
					bool flag5 = cursorPosition.y > base.contentRect.height + yOffset;
					if (flag5)
					{
						num2 = cursorPosition.y - base.contentRect.height;
					}
					else
					{
						bool flag6 = cursorPosition.y < this.textSelection.lineHeightAtCursorPosition + yOffset + 0.05f;
						if (flag6)
						{
							num2 = cursorPosition.y - this.textSelection.lineHeightAtCursorPosition;
						}
					}
				}
				this.lastCursorPos = cursorPosition;
				bool flag7 = Math.Abs(xOffset - num) > 0.05f || Math.Abs(yOffset - num2) > 0.05f;
				Vector2 vector;
				if (flag7)
				{
					vector = new Vector2(num, num2);
				}
				else
				{
					vector = ((this.scrollView != null) ? this.scrollView.scrollOffset : this.scrollOffset);
				}
				return vector;
			}

			// Token: 0x060005B0 RID: 1456 RVA: 0x00019BCC File Offset: 0x00017DCC
			internal void SetScrollViewMode()
			{
				bool flag = this.scrollView == null;
				if (!flag)
				{
					this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.verticalVariantInnerTextElementUssClassName);
					this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.verticalHorizontalVariantInnerTextElementUssClassName);
					this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.horizontalVariantInnerTextElementUssClassName);
					bool flag2 = this.textEdition.multiline && base.computedStyle.whiteSpace == WhiteSpace.Normal;
					if (flag2)
					{
						this.textElement.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.verticalVariantInnerTextElementUssClassName);
						this.scrollView.mode = ScrollViewMode.Vertical;
					}
					else
					{
						bool multiline = this.textEdition.multiline;
						if (multiline)
						{
							this.textElement.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.verticalHorizontalVariantInnerTextElementUssClassName);
							this.scrollView.mode = ScrollViewMode.VerticalAndHorizontal;
						}
						else
						{
							this.textElement.AddToClassList(TextInputBaseField<TValueType>.TextInputBase.horizontalVariantInnerTextElementUssClassName);
							this.scrollView.mode = ScrollViewMode.Horizontal;
						}
					}
				}
			}

			// Token: 0x060005B1 RID: 1457 RVA: 0x00019CB4 File Offset: 0x00017EB4
			private void SetMultilineContainerStyle()
			{
				bool flag = this.multilineContainer != null;
				if (flag)
				{
					bool flag2 = base.computedStyle.whiteSpace == WhiteSpace.Normal;
					if (flag2)
					{
						base.style.overflow = Overflow.Hidden;
					}
					else
					{
						base.style.overflow = (Overflow)2;
					}
				}
			}

			// Token: 0x060005B2 RID: 1458 RVA: 0x00019D0C File Offset: 0x00017F0C
			private void RemoveSingleLineComponents()
			{
				base.RemoveFromClassList(TextInputBaseField<TValueType>.singleLineInputUssClassName);
				this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.innerTextElementUssClassName);
				this.textElement.RemoveFromHierarchy();
				this.textElement.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.TextElementOnGeometryChangedEvent), TrickleDown.NoTrickleDown);
			}

			// Token: 0x060005B3 RID: 1459 RVA: 0x00019D5C File Offset: 0x00017F5C
			private void RemoveMultilineComponents()
			{
				bool flag = this.scrollView != null;
				if (flag)
				{
					this.scrollView.RemoveFromHierarchy();
					this.scrollView.contentContainer.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.ScrollViewOnGeometryChangedEvent), TrickleDown.NoTrickleDown);
					this.scrollView.verticalScroller.slider.UnregisterValueChangedCallback(new EventCallback<ChangeEvent<float>>(this.MakeSureScrollViewDoesNotLeakEvents));
					this.scrollView.horizontalScroller.slider.UnregisterValueChangedCallback(new EventCallback<ChangeEvent<float>>(this.MakeSureScrollViewDoesNotLeakEvents));
					this.scrollView = null;
					this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.verticalVariantInnerTextElementUssClassName);
					this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.verticalHorizontalVariantInnerTextElementUssClassName);
					this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.horizontalVariantInnerTextElementUssClassName);
					base.RemoveFromClassList(TextInputBaseField<TValueType>.multilineInputWithScrollViewUssClassName);
					this.textElement.RemoveFromClassList(TextInputBaseField<TValueType>.TextInputBase.innerTextElementWithScrollViewUssClassName);
				}
				bool flag2 = this.multilineContainer != null;
				if (flag2)
				{
					this.textElement.transform.position = Vector3.zero;
					this.multilineContainer.RemoveFromHierarchy();
					this.textElement.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.TextElementOnGeometryChangedEvent), TrickleDown.NoTrickleDown);
					this.multilineContainer = null;
					base.RemoveFromClassList(TextInputBaseField<TValueType>.multilineInputUssClassName);
				}
			}

			// Token: 0x04000304 RID: 772
			internal ScrollView scrollView;

			// Token: 0x04000305 RID: 773
			internal VisualElement multilineContainer;

			// Token: 0x04000306 RID: 774
			public static readonly string innerComponentsModifierName = "--inner-input-field-component";

			// Token: 0x04000307 RID: 775
			public static readonly string innerTextElementUssClassName = TextElement.ussClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName;

			// Token: 0x04000308 RID: 776
			internal static readonly string innerTextElementWithScrollViewUssClassName = TextElement.ussClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName + "--scroll-view";

			// Token: 0x04000309 RID: 777
			public static readonly string horizontalVariantInnerTextElementUssClassName = TextElement.ussClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName + "--horizontal";

			// Token: 0x0400030A RID: 778
			public static readonly string verticalVariantInnerTextElementUssClassName = TextElement.ussClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName + "--vertical";

			// Token: 0x0400030B RID: 779
			public static readonly string verticalHorizontalVariantInnerTextElementUssClassName = TextElement.ussClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName + "--vertical-horizontal";

			// Token: 0x0400030C RID: 780
			public static readonly string innerScrollviewUssClassName = ScrollView.ussClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName;

			// Token: 0x0400030D RID: 781
			public static readonly string innerViewportUssClassName = ScrollView.viewportUssClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName;

			// Token: 0x0400030E RID: 782
			public static readonly string innerContentContainerUssClassName = ScrollView.contentUssClassName + TextInputBaseField<TValueType>.TextInputBase.innerComponentsModifierName;

			// Token: 0x04000310 RID: 784
			internal Vector2 scrollOffset = Vector2.zero;

			// Token: 0x04000311 RID: 785
			private bool m_ScrollViewWasClamped;

			// Token: 0x04000312 RID: 786
			private Vector2 lastCursorPos = Vector2.zero;

			// Token: 0x04000313 RID: 787
			private ScrollerVisibility m_VerticalScrollerVisibility = ScrollerVisibility.Hidden;
		}
	}
}
