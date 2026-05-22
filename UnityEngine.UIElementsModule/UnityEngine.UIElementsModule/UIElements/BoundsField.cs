using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000065 RID: 101
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class BoundsField : BaseField<Bounds>
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x000125CB File Offset: 0x000107CB
		public BoundsField()
			: this(null)
		{
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000125D8 File Offset: 0x000107D8
		public BoundsField(string label)
			: base(label, null)
		{
			base.delegatesFocus = false;
			base.visualInput.focusable = false;
			base.AddToClassList(BoundsField.ussClassName);
			base.visualInput.AddToClassList(BoundsField.inputUssClassName);
			base.labelElement.AddToClassList(BoundsField.labelUssClassName);
			this.m_CenterField = new Vector3Field("Center");
			this.m_CenterField.name = "unity-m_Center-input";
			this.m_CenterField.delegatesFocus = true;
			this.m_CenterField.AddToClassList(BoundsField.centerFieldUssClassName);
			this.m_CenterField.RegisterValueChangedCallback(delegate(ChangeEvent<Vector3> e)
			{
				Bounds value = this.value;
				value.center = e.newValue;
				this.value = value;
			});
			base.visualInput.hierarchy.Add(this.m_CenterField);
			this.m_ExtentsField = new Vector3Field("Extents");
			this.m_ExtentsField.name = "unity-m_Extent-input";
			this.m_ExtentsField.delegatesFocus = true;
			this.m_ExtentsField.AddToClassList(BoundsField.extentsFieldUssClassName);
			this.m_ExtentsField.RegisterValueChangedCallback(delegate(ChangeEvent<Vector3> e)
			{
				Bounds value2 = this.value;
				value2.extents = e.newValue;
				this.value = value2;
			});
			base.visualInput.hierarchy.Add(this.m_ExtentsField);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00012714 File Offset: 0x00010914
		public override void SetValueWithoutNotify(Bounds newValue)
		{
			base.SetValueWithoutNotify(newValue);
			this.m_CenterField.SetValueWithoutNotify(base.rawValue.center);
			this.m_ExtentsField.SetValueWithoutNotify(base.rawValue.extents);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001275E File Offset: 0x0001095E
		protected override void UpdateMixedValueContent()
		{
			this.m_CenterField.showMixedValue = base.showMixedValue;
			this.m_ExtentsField.showMixedValue = base.showMixedValue;
		}

		// Token: 0x040001DE RID: 478
		public new static readonly string ussClassName = "unity-bounds-field";

		// Token: 0x040001DF RID: 479
		public new static readonly string labelUssClassName = BoundsField.ussClassName + "__label";

		// Token: 0x040001E0 RID: 480
		public new static readonly string inputUssClassName = BoundsField.ussClassName + "__input";

		// Token: 0x040001E1 RID: 481
		public static readonly string centerFieldUssClassName = BoundsField.ussClassName + "__center-field";

		// Token: 0x040001E2 RID: 482
		public static readonly string extentsFieldUssClassName = BoundsField.ussClassName + "__extents-field";

		// Token: 0x040001E3 RID: 483
		private Vector3Field m_CenterField;

		// Token: 0x040001E4 RID: 484
		private Vector3Field m_ExtentsField;

		// Token: 0x02000066 RID: 102
		public new class UxmlFactory : UxmlFactory<BoundsField, BoundsField.UxmlTraits>
		{
		}

		// Token: 0x02000067 RID: 103
		public new class UxmlTraits : BaseField<Bounds>.UxmlTraits
		{
			// Token: 0x060003EC RID: 1004 RVA: 0x00012850 File Offset: 0x00010A50
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				BoundsField boundsField = (BoundsField)ve;
				boundsField.SetValueWithoutNotify(new Bounds(new Vector3(this.m_CenterXValue.GetValueFromBag(bag, cc), this.m_CenterYValue.GetValueFromBag(bag, cc), this.m_CenterZValue.GetValueFromBag(bag, cc)), new Vector3(this.m_ExtentsXValue.GetValueFromBag(bag, cc), this.m_ExtentsYValue.GetValueFromBag(bag, cc), this.m_ExtentsZValue.GetValueFromBag(bag, cc))));
			}

			// Token: 0x040001E5 RID: 485
			private UxmlFloatAttributeDescription m_CenterXValue = new UxmlFloatAttributeDescription
			{
				name = "cx"
			};

			// Token: 0x040001E6 RID: 486
			private UxmlFloatAttributeDescription m_CenterYValue = new UxmlFloatAttributeDescription
			{
				name = "cy"
			};

			// Token: 0x040001E7 RID: 487
			private UxmlFloatAttributeDescription m_CenterZValue = new UxmlFloatAttributeDescription
			{
				name = "cz"
			};

			// Token: 0x040001E8 RID: 488
			private UxmlFloatAttributeDescription m_ExtentsXValue = new UxmlFloatAttributeDescription
			{
				name = "ex"
			};

			// Token: 0x040001E9 RID: 489
			private UxmlFloatAttributeDescription m_ExtentsYValue = new UxmlFloatAttributeDescription
			{
				name = "ey"
			};

			// Token: 0x040001EA RID: 490
			private UxmlFloatAttributeDescription m_ExtentsZValue = new UxmlFloatAttributeDescription
			{
				name = "ez"
			};
		}
	}
}
