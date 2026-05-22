using System;
using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000050 RID: 80
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public abstract class BasePopupField<TValueType, TValueChoice> : BaseField<TValueType>
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000DD2C File Offset: 0x0000BF2C
		protected TextElement textElement
		{
			get
			{
				return this.m_TextElement;
			}
		}

		// Token: 0x060002EA RID: 746
		internal abstract string GetValueToDisplay();

		// Token: 0x060002EB RID: 747
		internal abstract string GetListItemToDisplay(TValueType item);

		// Token: 0x060002EC RID: 748
		internal abstract void AddMenuItems(IGenericMenu menu);

		// Token: 0x17000094 RID: 148
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000DD44 File Offset: 0x0000BF44
		public virtual List<TValueChoice> choices
		{
			set
			{
				bool flag = value == null;
				if (flag)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Choices = value;
				this.SetValueWithoutNotify(base.rawValue);
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000DD79 File Offset: 0x0000BF79
		public override void SetValueWithoutNotify(TValueType newValue)
		{
			base.SetValueWithoutNotify(newValue);
			((INotifyValueChanged<string>)this.m_TextElement).SetValueWithoutNotify(this.GetValueToDisplay());
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000DD98 File Offset: 0x0000BF98
		internal BasePopupField(string label)
			: base(label, null)
		{
			base.AddToClassList(BasePopupField<TValueType, TValueChoice>.ussClassName);
			base.labelElement.AddToClassList(BasePopupField<TValueType, TValueChoice>.labelUssClassName);
			this.m_TextElement = new BasePopupField<TValueType, TValueChoice>.PopupTextElement
			{
				pickingMode = PickingMode.Ignore
			};
			this.m_TextElement.AddToClassList(BasePopupField<TValueType, TValueChoice>.textUssClassName);
			base.visualInput.AddToClassList(BasePopupField<TValueType, TValueChoice>.inputUssClassName);
			base.visualInput.Add(this.m_TextElement);
			this.m_ArrowElement = new VisualElement();
			this.m_ArrowElement.AddToClassList(BasePopupField<TValueType, TValueChoice>.arrowUssClassName);
			this.m_ArrowElement.pickingMode = PickingMode.Ignore;
			base.visualInput.Add(this.m_ArrowElement);
			this.choices = new List<TValueChoice>();
			base.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDownEvent), TrickleDown.NoTrickleDown);
			base.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUpEvent), TrickleDown.NoTrickleDown);
			base.RegisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMoveEvent), TrickleDown.NoTrickleDown);
			base.RegisterCallback<MouseDownEvent>(delegate(MouseDownEvent e)
			{
				bool flag = e.button == 0;
				if (flag)
				{
					e.StopPropagation();
				}
			}, TrickleDown.NoTrickleDown);
			base.RegisterCallback<NavigationSubmitEvent>(new EventCallback<NavigationSubmitEvent>(this.OnNavigationSubmit), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000DED1 File Offset: 0x0000C0D1
		private void OnPointerDownEvent(PointerDownEvent evt)
		{
			this.ProcessPointerDown<PointerDownEvent>(evt);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000DEDC File Offset: 0x0000C0DC
		private void OnPointerUpEvent(PointerUpEvent evt)
		{
			bool flag = evt.button == 0 && this.ContainsPointer(evt.pointerId);
			if (flag)
			{
				evt.StopPropagation();
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000DF10 File Offset: 0x0000C110
		private void OnPointerMoveEvent(PointerMoveEvent evt)
		{
			bool flag = evt.button == 0;
			if (flag)
			{
				bool flag2 = (evt.pressedButtons & 1) != 0;
				if (flag2)
				{
					this.ProcessPointerDown<PointerMoveEvent>(evt);
				}
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000DF48 File Offset: 0x0000C148
		private bool ContainsPointer(int pointerId)
		{
			VisualElement topElementUnderPointer = base.elementPanel.GetTopElementUnderPointer(pointerId);
			return this == topElementUnderPointer || base.visualInput == topElementUnderPointer;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000DF78 File Offset: 0x0000C178
		private void ProcessPointerDown<T>(PointerEventBase<T> evt) where T : PointerEventBase<T>, new()
		{
			bool flag = evt.button == 0;
			if (flag)
			{
				bool flag2 = this.ContainsPointer(evt.pointerId);
				if (flag2)
				{
					base.schedule.Execute(new Action(this.ShowMenu));
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000DFC6 File Offset: 0x0000C1C6
		private void OnNavigationSubmit(NavigationSubmitEvent evt)
		{
			this.ShowMenu();
			evt.StopPropagation();
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
		internal void ShowMenu()
		{
			IGenericMenu genericMenu = ((this.createMenuCallback != null) ? this.createMenuCallback() : base.elementPanel.CreateMenu());
			this.AddMenuItems(genericMenu);
			genericMenu.DropDown(base.visualInput.worldBound, this, true);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000E024 File Offset: 0x0000C224
		protected override void UpdateMixedValueContent()
		{
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				((INotifyValueChanged<string>)this.m_TextElement).SetValueWithoutNotify(BaseField<TValueType>.mixedValueString);
			}
			this.textElement.EnableInClassList(BaseField<TValueType>.mixedValueLabelUssClassName, base.showMixedValue);
		}

		// Token: 0x0400014C RID: 332
		internal List<TValueChoice> m_Choices;

		// Token: 0x0400014D RID: 333
		private TextElement m_TextElement;

		// Token: 0x0400014E RID: 334
		private VisualElement m_ArrowElement;

		// Token: 0x0400014F RID: 335
		internal Func<TValueChoice, string> m_FormatSelectedValueCallback;

		// Token: 0x04000150 RID: 336
		internal Func<TValueChoice, string> m_FormatListItemCallback;

		// Token: 0x04000151 RID: 337
		internal Func<IGenericMenu> createMenuCallback;

		// Token: 0x04000152 RID: 338
		public new static readonly string ussClassName = "unity-base-popup-field";

		// Token: 0x04000153 RID: 339
		public static readonly string textUssClassName = BasePopupField<TValueType, TValueChoice>.ussClassName + "__text";

		// Token: 0x04000154 RID: 340
		public static readonly string arrowUssClassName = BasePopupField<TValueType, TValueChoice>.ussClassName + "__arrow";

		// Token: 0x04000155 RID: 341
		public new static readonly string labelUssClassName = BasePopupField<TValueType, TValueChoice>.ussClassName + "__label";

		// Token: 0x04000156 RID: 342
		public new static readonly string inputUssClassName = BasePopupField<TValueType, TValueChoice>.ussClassName + "__input";

		// Token: 0x02000051 RID: 81
		private class PopupTextElement : TextElement
		{
			// Token: 0x060002F9 RID: 761 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
			protected internal override Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
			{
				string text = this.text;
				bool flag = string.IsNullOrEmpty(text);
				if (flag)
				{
					text = " ";
				}
				return base.MeasureTextSize(text, desiredWidth, widthMode, desiredHeight, heightMode);
			}
		}
	}
}
