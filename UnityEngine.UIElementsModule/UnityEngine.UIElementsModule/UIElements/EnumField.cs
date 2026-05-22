using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000097 RID: 151
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class EnumField : BaseField<Enum>
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x000145BB File Offset: 0x000127BB
		internal bool includeObsoleteValues
		{
			get
			{
				return this.m_IncludeObsoleteValues;
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000145C4 File Offset: 0x000127C4
		private void Initialize(Enum defaultValue)
		{
			this.m_TextElement = new TextElement();
			this.m_TextElement.AddToClassList(EnumField.textUssClassName);
			this.m_TextElement.pickingMode = PickingMode.Ignore;
			base.visualInput.Add(this.m_TextElement);
			this.m_ArrowElement = new VisualElement();
			this.m_ArrowElement.AddToClassList(EnumField.arrowUssClassName);
			this.m_ArrowElement.pickingMode = PickingMode.Ignore;
			base.visualInput.Add(this.m_ArrowElement);
			bool flag = defaultValue != null;
			if (flag)
			{
				this.Init(defaultValue);
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001465A File Offset: 0x0001285A
		public EnumField()
			: this(null, null)
		{
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00014668 File Offset: 0x00012868
		public EnumField(string label, Enum defaultValue = null)
			: base(label, null)
		{
			base.AddToClassList(EnumField.ussClassName);
			base.labelElement.AddToClassList(EnumField.labelUssClassName);
			base.visualInput.AddToClassList(EnumField.inputUssClassName);
			this.Initialize(defaultValue);
			base.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDownEvent), TrickleDown.NoTrickleDown);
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

		// Token: 0x0600048F RID: 1167 RVA: 0x00014718 File Offset: 0x00012918
		public void Init(Enum defaultValue)
		{
			this.Init(defaultValue, false);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00014724 File Offset: 0x00012924
		public void Init(Enum defaultValue, bool includeObsoleteValues)
		{
			bool flag = defaultValue == null;
			if (flag)
			{
				throw new ArgumentNullException("defaultValue");
			}
			this.m_IncludeObsoleteValues = includeObsoleteValues;
			this.PopulateDataFromType(defaultValue.GetType());
			bool flag2 = !object.Equals(base.rawValue, defaultValue);
			if (flag2)
			{
				this.SetValueWithoutNotify(defaultValue);
			}
			else
			{
				this.UpdateValueLabel(defaultValue);
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001477F File Offset: 0x0001297F
		internal void PopulateDataFromType(Type enumType)
		{
			this.m_EnumType = enumType;
			this.m_EnumData = EnumDataUtility.GetCachedEnumData(this.m_EnumType, this.includeObsoleteValues ? EnumDataUtility.CachedType.IncludeObsoleteExceptErrors : EnumDataUtility.CachedType.ExcludeObsolete, null);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000147A8 File Offset: 0x000129A8
		public override void SetValueWithoutNotify(Enum newValue)
		{
			bool flag = !object.Equals(base.rawValue, newValue);
			if (flag)
			{
				base.SetValueWithoutNotify(newValue);
				bool flag2 = this.m_EnumType == null;
				if (!flag2)
				{
					this.UpdateValueLabel(newValue);
				}
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000147F0 File Offset: 0x000129F0
		private void UpdateValueLabel(Enum value)
		{
			int num = Array.IndexOf<Enum>(this.m_EnumData.values, value);
			bool flag = (num >= 0) & (num < this.m_EnumData.values.Length);
			if (flag)
			{
				this.m_TextElement.text = this.m_EnumData.displayNames[num];
			}
			else
			{
				this.m_TextElement.text = string.Empty;
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001485C File Offset: 0x00012A5C
		private void OnPointerDownEvent(PointerDownEvent evt)
		{
			this.ProcessPointerDown<PointerDownEvent>(evt);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00014868 File Offset: 0x00012A68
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

		// Token: 0x06000496 RID: 1174 RVA: 0x000148A0 File Offset: 0x00012AA0
		private bool ContainsPointer(int pointerId)
		{
			VisualElement topElementUnderPointer = base.elementPanel.GetTopElementUnderPointer(pointerId);
			return this == topElementUnderPointer || base.visualInput == topElementUnderPointer;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000148D0 File Offset: 0x00012AD0
		private void ProcessPointerDown<T>(PointerEventBase<T> evt) where T : PointerEventBase<T>, new()
		{
			bool flag = evt.button == 0;
			if (flag)
			{
				bool flag2 = this.ContainsPointer(evt.pointerId);
				if (flag2)
				{
					this.ShowMenu();
					evt.StopPropagation();
				}
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001490D File Offset: 0x00012B0D
		private void OnNavigationSubmit(NavigationSubmitEvent evt)
		{
			this.ShowMenu();
			evt.StopPropagation();
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00014920 File Offset: 0x00012B20
		internal void ShowMenu()
		{
			bool flag = this.m_EnumType == null;
			if (!flag)
			{
				IGenericMenu genericMenu = ((this.createMenuCallback != null) ? this.createMenuCallback() : base.elementPanel.CreateMenu());
				int num = Array.IndexOf<Enum>(this.m_EnumData.values, this.value);
				for (int i = 0; i < this.m_EnumData.values.Length; i++)
				{
					bool flag2 = num == i;
					genericMenu.AddItem(this.m_EnumData.displayNames[i], flag2, delegate(object contentView)
					{
						this.ChangeValueFromMenu(contentView);
					}, this.m_EnumData.values[i]);
				}
				genericMenu.DropDown(base.visualInput.worldBound, this, true);
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000149E4 File Offset: 0x00012BE4
		private void ChangeValueFromMenu(object menuItem)
		{
			this.value = menuItem as Enum;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000149F4 File Offset: 0x00012BF4
		protected override void UpdateMixedValueContent()
		{
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				this.m_TextElement.text = BaseField<Enum>.mixedValueString;
			}
			else
			{
				this.UpdateValueLabel(this.value);
			}
			this.m_TextElement.EnableInClassList(EnumField.labelUssClassName, base.showMixedValue);
			this.m_TextElement.EnableInClassList(BaseField<Enum>.mixedValueLabelUssClassName, base.showMixedValue);
		}

		// Token: 0x04000263 RID: 611
		private Type m_EnumType;

		// Token: 0x04000264 RID: 612
		private bool m_IncludeObsoleteValues;

		// Token: 0x04000265 RID: 613
		private TextElement m_TextElement;

		// Token: 0x04000266 RID: 614
		private VisualElement m_ArrowElement;

		// Token: 0x04000267 RID: 615
		private EnumData m_EnumData;

		// Token: 0x04000268 RID: 616
		internal Func<IGenericMenu> createMenuCallback;

		// Token: 0x04000269 RID: 617
		public new static readonly string ussClassName = "unity-enum-field";

		// Token: 0x0400026A RID: 618
		public static readonly string textUssClassName = EnumField.ussClassName + "__text";

		// Token: 0x0400026B RID: 619
		public static readonly string arrowUssClassName = EnumField.ussClassName + "__arrow";

		// Token: 0x0400026C RID: 620
		public new static readonly string labelUssClassName = EnumField.ussClassName + "__label";

		// Token: 0x0400026D RID: 621
		public new static readonly string inputUssClassName = EnumField.ussClassName + "__input";

		// Token: 0x02000098 RID: 152
		public new class UxmlFactory : UxmlFactory<EnumField, EnumField.UxmlTraits>
		{
		}

		// Token: 0x02000099 RID: 153
		public new class UxmlTraits : BaseField<Enum>.UxmlTraits
		{
			// Token: 0x0600049F RID: 1183 RVA: 0x00014ADC File Offset: 0x00012CDC
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				Type type;
				Enum @enum;
				bool flag2;
				bool flag = EnumFieldHelpers.ExtractValue(bag, cc, out type, out @enum, out flag2);
				if (flag)
				{
					EnumField enumField = (EnumField)ve;
					enumField.Init(@enum, flag2);
				}
				else
				{
					bool flag3 = null != type;
					if (flag3)
					{
						EnumField enumField2 = (EnumField)ve;
						enumField2.m_EnumType = type;
						bool flag4 = enumField2.m_EnumType != null;
						if (flag4)
						{
							enumField2.PopulateDataFromType(enumField2.m_EnumType);
						}
						enumField2.value = null;
					}
					else
					{
						EnumField enumField3 = (EnumField)ve;
						enumField3.m_EnumType = null;
						enumField3.value = null;
					}
				}
			}

			// Token: 0x0400026E RID: 622
			private UxmlTypeAttributeDescription<Enum> m_Type = EnumFieldHelpers.type;

			// Token: 0x0400026F RID: 623
			private UxmlStringAttributeDescription m_Value = EnumFieldHelpers.value;

			// Token: 0x04000270 RID: 624
			private UxmlBoolAttributeDescription m_IncludeObsoleteValues = EnumFieldHelpers.includeObsoleteValues;
		}
	}
}
