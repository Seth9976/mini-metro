using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000048 RID: 72
	public abstract class BaseBoolField : BaseField<bool>
	{
		// Token: 0x060002AD RID: 685 RVA: 0x0000C49C File Offset: 0x0000A69C
		public BaseBoolField(string label)
			: base(label, null)
		{
			this.m_CheckMark = new VisualElement
			{
				name = "unity-checkmark",
				pickingMode = PickingMode.Ignore
			};
			base.visualInput.Add(this.m_CheckMark);
			base.visualInput.pickingMode = PickingMode.Position;
			this.text = null;
			this.AddManipulator(this.m_Clickable = new Clickable(new Action<EventBase>(this.OnClickEvent)));
			base.RegisterCallback<NavigationSubmitEvent>(new EventCallback<NavigationSubmitEvent>(this.OnNavigationSubmit), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000C52E File Offset: 0x0000A72E
		private void OnNavigationSubmit(NavigationSubmitEvent evt)
		{
			this.ToggleValue();
			evt.StopPropagation();
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000C540 File Offset: 0x0000A740
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000C564 File Offset: 0x0000A764
		public string text
		{
			get
			{
				Label label = this.m_Label;
				return (label != null) ? label.text : null;
			}
			set
			{
				bool flag = !string.IsNullOrEmpty(value);
				if (flag)
				{
					bool flag2 = this.m_Label == null;
					if (flag2)
					{
						this.InitLabel();
					}
					this.m_Label.text = value;
				}
				else
				{
					bool flag3 = this.m_Label != null;
					if (flag3)
					{
						this.m_Label.RemoveFromHierarchy();
						this.m_Label = null;
					}
				}
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
		protected virtual void InitLabel()
		{
			this.m_Label = new Label();
			base.visualInput.Add(this.m_Label);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000C5E8 File Offset: 0x0000A7E8
		public override void SetValueWithoutNotify(bool newValue)
		{
			if (newValue)
			{
				base.visualInput.pseudoStates |= PseudoStates.Checked;
				base.pseudoStates |= PseudoStates.Checked;
			}
			else
			{
				base.visualInput.pseudoStates &= ~PseudoStates.Checked;
				base.pseudoStates &= ~PseudoStates.Checked;
			}
			base.SetValueWithoutNotify(newValue);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000C654 File Offset: 0x0000A854
		private void OnClickEvent(EventBase evt)
		{
			bool flag = evt.eventTypeId == EventBase<MouseUpEvent>.TypeId();
			if (flag)
			{
				IMouseEvent mouseEvent = (IMouseEvent)evt;
				bool flag2 = mouseEvent.button == 0;
				if (flag2)
				{
					this.ToggleValue();
				}
			}
			else
			{
				bool flag3 = evt.eventTypeId == EventBase<PointerUpEvent>.TypeId() || evt.eventTypeId == EventBase<ClickEvent>.TypeId();
				if (flag3)
				{
					IPointerEvent pointerEvent = (IPointerEvent)evt;
					bool flag4 = pointerEvent.button == 0;
					if (flag4)
					{
						this.ToggleValue();
					}
				}
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		protected virtual void ToggleValue()
		{
			this.value = !this.value;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000C6EC File Offset: 0x0000A8EC
		protected override void UpdateMixedValueContent()
		{
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				base.visualInput.pseudoStates &= ~PseudoStates.Checked;
				base.pseudoStates &= ~PseudoStates.Checked;
				this.m_CheckMark.RemoveFromHierarchy();
				base.visualInput.Add(base.mixedValueLabel);
				this.m_OriginalText = this.text;
				this.text = "";
			}
			else
			{
				base.mixedValueLabel.RemoveFromHierarchy();
				base.visualInput.Add(this.m_CheckMark);
				bool flag = this.m_OriginalText != null;
				if (flag)
				{
					this.text = this.m_OriginalText;
				}
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000C79D File Offset: 0x0000A99D
		internal override void RegisterEditingCallbacks()
		{
			base.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(base.StartEditing), TrickleDown.NoTrickleDown);
			base.RegisterCallback<FocusOutEvent>(new EventCallback<FocusOutEvent>(base.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000C7C8 File Offset: 0x0000A9C8
		internal override void UnregisterEditingCallbacks()
		{
			base.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(base.StartEditing), TrickleDown.NoTrickleDown);
			base.UnregisterCallback<FocusOutEvent>(new EventCallback<FocusOutEvent>(base.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x04000104 RID: 260
		protected Label m_Label;

		// Token: 0x04000105 RID: 261
		protected readonly VisualElement m_CheckMark;

		// Token: 0x04000106 RID: 262
		internal Clickable m_Clickable;

		// Token: 0x04000107 RID: 263
		private string m_OriginalText;
	}
}
