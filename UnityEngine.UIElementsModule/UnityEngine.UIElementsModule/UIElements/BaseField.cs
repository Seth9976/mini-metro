using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.UIElements
{
	// Token: 0x020000B7 RID: 183
	public abstract class BaseField<TValueType> : BindableElement, INotifyValueChanged<TValueType>, IEditableElement
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00017344 File Offset: 0x00015544
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x0001735C File Offset: 0x0001555C
		internal VisualElement visualInput
		{
			get
			{
				return this.m_VisualInput;
			}
			set
			{
				bool flag = this.m_VisualInput != null;
				if (flag)
				{
					bool flag2 = this.m_VisualInput.parent == this;
					if (flag2)
					{
						this.m_VisualInput.RemoveFromHierarchy();
					}
					this.m_VisualInput = null;
				}
				bool flag3 = value != null;
				if (flag3)
				{
					this.m_VisualInput = value;
				}
				else
				{
					this.m_VisualInput = new VisualElement
					{
						pickingMode = PickingMode.Ignore
					};
				}
				this.m_VisualInput.focusable = true;
				this.m_VisualInput.AddToClassList(BaseField<TValueType>.inputUssClassName);
				base.Add(this.m_VisualInput);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000173F4 File Offset: 0x000155F4
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0001740C File Offset: 0x0001560C
		protected TValueType rawValue
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000530 RID: 1328 RVA: 0x00017418 File Offset: 0x00015618
		// (remove) Token: 0x06000531 RID: 1329 RVA: 0x00017450 File Offset: 0x00015650
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Func<TValueType, TValueType> onValidateValue;

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00017488 File Offset: 0x00015688
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x000174A0 File Offset: 0x000156A0
		public virtual TValueType value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				bool flag = !this.EqualsCurrentValue(value) || this.showMixedValue;
				if (flag)
				{
					TValueType value2 = this.m_Value;
					this.SetValueWithoutNotify(value);
					this.showMixedValue = false;
					bool flag2 = base.panel != null;
					if (flag2)
					{
						using (ChangeEvent<TValueType> pooled = ChangeEvent<TValueType>.GetPooled(value2, this.m_Value))
						{
							pooled.target = this;
							this.SendEvent(pooled);
						}
					}
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00017528 File Offset: 0x00015728
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00017530 File Offset: 0x00015730
		public Label labelElement { get; private set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001753C File Offset: 0x0001573C
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0001755C File Offset: 0x0001575C
		public string label
		{
			get
			{
				return this.labelElement.text;
			}
			set
			{
				bool flag = this.labelElement.text != value;
				if (flag)
				{
					this.labelElement.text = value;
					bool flag2 = string.IsNullOrEmpty(this.labelElement.text);
					if (flag2)
					{
						base.AddToClassList(BaseField<TValueType>.noLabelVariantUssClassName);
						this.labelElement.RemoveFromHierarchy();
					}
					else
					{
						bool flag3 = !base.Contains(this.labelElement);
						if (flag3)
						{
							base.hierarchy.Insert(0, this.labelElement);
							base.RemoveFromClassList(BaseField<TValueType>.noLabelVariantUssClassName);
						}
					}
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x000175F7 File Offset: 0x000157F7
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00017600 File Offset: 0x00015800
		public bool showMixedValue
		{
			get
			{
				return this.m_ShowMixedValue;
			}
			set
			{
				bool flag = value == this.m_ShowMixedValue;
				if (!flag)
				{
					bool flag2 = value && !this.canSwitchToMixedValue;
					if (!flag2)
					{
						this.m_ShowMixedValue = value;
						this.UpdateMixedValueContent();
					}
				}
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0000B3C3 File Offset: 0x000095C3
		private protected virtual bool canSwitchToMixedValue
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00017644 File Offset: 0x00015844
		protected Label mixedValueLabel
		{
			get
			{
				bool flag = this.m_MixedValueLabel == null;
				if (flag)
				{
					this.m_MixedValueLabel = new Label(BaseField<TValueType>.mixedValueString)
					{
						focusable = true,
						tabIndex = -1
					};
					this.m_MixedValueLabel.AddToClassList(BaseField<TValueType>.labelUssClassName);
					this.m_MixedValueLabel.AddToClassList(BaseField<TValueType>.mixedValueLabelUssClassName);
				}
				return this.m_MixedValueLabel;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000176AD File Offset: 0x000158AD
		Action IEditableElement.editingStarted { get; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x000176B5 File Offset: 0x000158B5
		Action IEditableElement.editingEnded { get; }

		// Token: 0x0600053E RID: 1342 RVA: 0x000176C0 File Offset: 0x000158C0
		internal BaseField(string label)
		{
			base.isCompositeRoot = true;
			base.focusable = true;
			base.tabIndex = 0;
			base.excludeFromFocusRing = true;
			base.delegatesFocus = true;
			base.AddToClassList(BaseField<TValueType>.ussClassName);
			this.labelElement = new Label
			{
				focusable = true,
				tabIndex = -1
			};
			this.labelElement.AddToClassList(BaseField<TValueType>.labelUssClassName);
			bool flag = label != null;
			if (flag)
			{
				this.label = label;
			}
			else
			{
				base.AddToClassList(BaseField<TValueType>.noLabelVariantUssClassName);
			}
			base.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			base.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
			this.m_VisualInput = null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00017787 File Offset: 0x00015987
		protected BaseField(string label, VisualElement visualInput)
			: this(label)
		{
			this.visualInput = visualInput;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001779A File Offset: 0x0001599A
		internal virtual bool EqualsCurrentValue(TValueType value)
		{
			return EqualityComparer<TValueType>.Default.Equals(this.m_Value, value);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000177B0 File Offset: 0x000159B0
		private void OnAttachToPanel(AttachToPanelEvent e)
		{
			this.RegisterEditingCallbacks();
			bool flag = e.destinationPanel == null;
			if (!flag)
			{
				bool flag2 = e.destinationPanel.contextType == ContextType.Player;
				if (!flag2)
				{
					for (VisualElement visualElement = base.parent; visualElement != null; visualElement = visualElement.parent)
					{
						bool flag3 = visualElement.ClassListContains("unity-inspector-element");
						if (flag3)
						{
							this.m_CachedInspectorElement = visualElement;
						}
						bool flag4 = visualElement.ClassListContains("unity-inspector-main-container");
						if (flag4)
						{
							this.m_CachedContextWidthElement = visualElement;
							break;
						}
					}
					bool flag5 = this.m_CachedInspectorElement == null;
					if (!flag5)
					{
						this.m_LabelWidthRatio = 0.45f;
						this.m_LabelExtraPadding = 37f;
						this.m_LabelBaseMinWidth = 123f;
						this.m_LabelExtraContextWidth = 1f;
						base.RegisterCallback<CustomStyleResolvedEvent>(new EventCallback<CustomStyleResolvedEvent>(this.OnCustomStyleResolved), TrickleDown.NoTrickleDown);
						base.AddToClassList(BaseField<TValueType>.inspectorFieldUssClassName);
						base.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnInspectorFieldGeometryChanged), TrickleDown.NoTrickleDown);
					}
				}
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000178B1 File Offset: 0x00015AB1
		private void OnDetachFromPanel(DetachFromPanelEvent e)
		{
			this.UnregisterEditingCallbacks();
			this.onValidateValue = null;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000178C2 File Offset: 0x00015AC2
		internal virtual void RegisterEditingCallbacks()
		{
			base.RegisterCallback<FocusInEvent>(new EventCallback<FocusInEvent>(this.StartEditing), TrickleDown.NoTrickleDown);
			base.RegisterCallback<FocusOutEvent>(new EventCallback<FocusOutEvent>(this.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000178ED File Offset: 0x00015AED
		internal virtual void UnregisterEditingCallbacks()
		{
			base.UnregisterCallback<FocusInEvent>(new EventCallback<FocusInEvent>(this.StartEditing), TrickleDown.NoTrickleDown);
			base.UnregisterCallback<FocusOutEvent>(new EventCallback<FocusOutEvent>(this.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00017918 File Offset: 0x00015B18
		internal void StartEditing(EventBase e)
		{
			Action editingStarted = ((IEditableElement)this).editingStarted;
			if (editingStarted != null)
			{
				editingStarted();
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001792D File Offset: 0x00015B2D
		internal void EndEditing(EventBase e)
		{
			Action editingEnded = ((IEditableElement)this).editingEnded;
			if (editingEnded != null)
			{
				editingEnded();
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00017944 File Offset: 0x00015B44
		private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
		{
			float num;
			bool flag = evt.customStyle.TryGetValue(BaseField<TValueType>.s_LabelWidthRatioProperty, out num);
			if (flag)
			{
				this.m_LabelWidthRatio = num;
			}
			float num2;
			bool flag2 = evt.customStyle.TryGetValue(BaseField<TValueType>.s_LabelExtraPaddingProperty, out num2);
			if (flag2)
			{
				this.m_LabelExtraPadding = num2;
			}
			float num3;
			bool flag3 = evt.customStyle.TryGetValue(BaseField<TValueType>.s_LabelBaseMinWidthProperty, out num3);
			if (flag3)
			{
				this.m_LabelBaseMinWidth = num3;
			}
			float num4;
			bool flag4 = evt.customStyle.TryGetValue(BaseField<TValueType>.s_LabelExtraContextWidthProperty, out num4);
			if (flag4)
			{
				this.m_LabelExtraContextWidth = num4;
			}
			this.AlignLabel();
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000179DD File Offset: 0x00015BDD
		private void OnInspectorFieldGeometryChanged(GeometryChangedEvent e)
		{
			this.AlignLabel();
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000179E8 File Offset: 0x00015BE8
		private void AlignLabel()
		{
			bool flag = !base.ClassListContains(BaseField<TValueType>.alignedFieldUssClassName);
			if (!flag)
			{
				float num = this.m_LabelExtraPadding;
				float num2 = base.worldBound.x - this.m_CachedInspectorElement.worldBound.x - this.m_CachedInspectorElement.resolvedStyle.paddingLeft;
				num += num2;
				num += base.resolvedStyle.paddingLeft;
				float num3 = this.m_LabelBaseMinWidth - num2 - base.resolvedStyle.paddingLeft;
				VisualElement visualElement = this.m_CachedContextWidthElement ?? this.m_CachedInspectorElement;
				this.labelElement.style.minWidth = Mathf.Max(num3, 0f);
				float num4 = (visualElement.resolvedStyle.width + this.m_LabelExtraContextWidth) * this.m_LabelWidthRatio - num;
				bool flag2 = Mathf.Abs(this.labelElement.resolvedStyle.width - num4) > 1E-30f;
				if (flag2)
				{
					this.labelElement.style.width = Mathf.Max(0f, num4);
				}
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00017B0C File Offset: 0x00015D0C
		internal TValueType ValidatedValue(TValueType value)
		{
			bool flag = this.onValidateValue != null;
			TValueType tvalueType;
			if (flag)
			{
				tvalueType = this.onValidateValue(value);
			}
			else
			{
				tvalueType = value;
			}
			return tvalueType;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00017B3C File Offset: 0x00015D3C
		protected virtual void UpdateMixedValueContent()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00017B44 File Offset: 0x00015D44
		public virtual void SetValueWithoutNotify(TValueType newValue)
		{
			bool skipValidation = this.m_SkipValidation;
			if (skipValidation)
			{
				this.m_Value = newValue;
			}
			else
			{
				this.m_Value = this.ValidatedValue(newValue);
			}
			bool flag = !string.IsNullOrEmpty(base.viewDataKey);
			if (flag)
			{
				base.SaveViewData();
			}
			base.MarkDirtyRepaint();
			bool showMixedValue = this.showMixedValue;
			if (showMixedValue)
			{
				this.UpdateMixedValueContent();
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00017BA8 File Offset: 0x00015DA8
		internal override void OnViewDataReady()
		{
			base.OnViewDataReady();
			bool flag = this.m_VisualInput != null;
			if (flag)
			{
				string fullHierarchicalViewDataKey = base.GetFullHierarchicalViewDataKey();
				TValueType value = this.m_Value;
				base.OverwriteFromViewData(this, fullHierarchicalViewDataKey);
				bool flag2 = !EqualityComparer<TValueType>.Default.Equals(value, this.m_Value);
				if (flag2)
				{
					using (ChangeEvent<TValueType> pooled = ChangeEvent<TValueType>.GetPooled(value, this.m_Value))
					{
						pooled.target = this;
						this.SetValueWithoutNotify(this.m_Value);
						this.SendEvent(pooled);
					}
				}
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00017C4C File Offset: 0x00015E4C
		internal override Rect GetTooltipRect()
		{
			return (!string.IsNullOrEmpty(this.label)) ? this.labelElement.worldBound : base.worldBound;
		}

		// Token: 0x040002C4 RID: 708
		public static readonly string ussClassName = "unity-base-field";

		// Token: 0x040002C5 RID: 709
		public static readonly string labelUssClassName = BaseField<TValueType>.ussClassName + "__label";

		// Token: 0x040002C6 RID: 710
		public static readonly string inputUssClassName = BaseField<TValueType>.ussClassName + "__input";

		// Token: 0x040002C7 RID: 711
		public static readonly string noLabelVariantUssClassName = BaseField<TValueType>.ussClassName + "--no-label";

		// Token: 0x040002C8 RID: 712
		public static readonly string labelDraggerVariantUssClassName = BaseField<TValueType>.labelUssClassName + "--with-dragger";

		// Token: 0x040002C9 RID: 713
		public static readonly string mixedValueLabelUssClassName = BaseField<TValueType>.labelUssClassName + "--mixed-value";

		// Token: 0x040002CA RID: 714
		public static readonly string alignedFieldUssClassName = BaseField<TValueType>.ussClassName + "__aligned";

		// Token: 0x040002CB RID: 715
		private static readonly string inspectorFieldUssClassName = BaseField<TValueType>.ussClassName + "__inspector-field";

		// Token: 0x040002CC RID: 716
		protected internal static readonly string mixedValueString = "—";

		// Token: 0x040002CD RID: 717
		protected internal static readonly PropertyName serializedPropertyCopyName = "SerializedPropertyCopyName";

		// Token: 0x040002CE RID: 718
		private static CustomStyleProperty<float> s_LabelWidthRatioProperty = new CustomStyleProperty<float>("--unity-property-field-label-width-ratio");

		// Token: 0x040002CF RID: 719
		private static CustomStyleProperty<float> s_LabelExtraPaddingProperty = new CustomStyleProperty<float>("--unity-property-field-label-extra-padding");

		// Token: 0x040002D0 RID: 720
		private static CustomStyleProperty<float> s_LabelBaseMinWidthProperty = new CustomStyleProperty<float>("--unity-property-field-label-base-min-width");

		// Token: 0x040002D1 RID: 721
		private static CustomStyleProperty<float> s_LabelExtraContextWidthProperty = new CustomStyleProperty<float>("--unity-base-field-extra-context-width");

		// Token: 0x040002D2 RID: 722
		private float m_LabelWidthRatio;

		// Token: 0x040002D3 RID: 723
		private float m_LabelExtraPadding;

		// Token: 0x040002D4 RID: 724
		private float m_LabelBaseMinWidth;

		// Token: 0x040002D5 RID: 725
		private float m_LabelExtraContextWidth;

		// Token: 0x040002D6 RID: 726
		private VisualElement m_VisualInput;

		// Token: 0x040002D7 RID: 727
		internal Action<ExpressionEvaluator.Expression> expressionEvaluated;

		// Token: 0x040002D8 RID: 728
		[SerializeField]
		private TValueType m_Value;

		// Token: 0x040002DB RID: 731
		private bool m_ShowMixedValue;

		// Token: 0x040002DC RID: 732
		private Label m_MixedValueLabel;

		// Token: 0x040002DD RID: 733
		private bool m_SkipValidation;

		// Token: 0x040002DE RID: 734
		private VisualElement m_CachedContextWidthElement;

		// Token: 0x040002DF RID: 735
		private VisualElement m_CachedInspectorElement;

		// Token: 0x020000B8 RID: 184
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x06000550 RID: 1360 RVA: 0x00017D78 File Offset: 0x00015F78
			public UxmlTraits()
			{
				base.focusIndex.defaultValue = 0;
				base.focusable.defaultValue = true;
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x00017DB3 File Offset: 0x00015FB3
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				((BaseField<TValueType>)ve).label = this.m_Label.GetValueFromBag(bag, cc);
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x00017DDC File Offset: 0x00015FDC
			internal static List<string> ParseChoiceList(string choicesFromBag)
			{
				bool flag = string.IsNullOrEmpty(choicesFromBag.Trim());
				List<string> list;
				if (flag)
				{
					list = null;
				}
				else
				{
					string[] array = choicesFromBag.Split(',', StringSplitOptions.None);
					bool flag2 = array.Length != 0;
					if (flag2)
					{
						List<string> list2 = new List<string>();
						foreach (string text in array)
						{
							list2.Add(text.Trim());
						}
						list = list2;
					}
					else
					{
						list = null;
					}
				}
				return list;
			}

			// Token: 0x040002E2 RID: 738
			private UxmlStringAttributeDescription m_Label = new UxmlStringAttributeDescription
			{
				name = "label"
			};
		}
	}
}
