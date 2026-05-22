using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000068 RID: 104
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class BoundsIntField : BaseField<BoundsInt>
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x00012972 File Offset: 0x00010B72
		public BoundsIntField()
			: this(null)
		{
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00012980 File Offset: 0x00010B80
		public BoundsIntField(string label)
			: base(label, null)
		{
			base.delegatesFocus = false;
			base.visualInput.focusable = false;
			base.AddToClassList(BoundsIntField.ussClassName);
			base.visualInput.AddToClassList(BoundsIntField.inputUssClassName);
			base.labelElement.AddToClassList(BoundsIntField.labelUssClassName);
			this.m_PositionField = new Vector3IntField("Position");
			this.m_PositionField.name = "unity-m_Position-input";
			this.m_PositionField.delegatesFocus = true;
			this.m_PositionField.AddToClassList(BoundsIntField.positionUssClassName);
			this.m_PositionField.RegisterValueChangedCallback(delegate(ChangeEvent<Vector3Int> e)
			{
				BoundsInt value = this.value;
				value.position = e.newValue;
				this.value = value;
			});
			base.visualInput.hierarchy.Add(this.m_PositionField);
			this.m_SizeField = new Vector3IntField("Size");
			this.m_SizeField.name = "unity-m_Size-input";
			this.m_SizeField.delegatesFocus = true;
			this.m_SizeField.AddToClassList(BoundsIntField.sizeUssClassName);
			this.m_SizeField.RegisterValueChangedCallback(delegate(ChangeEvent<Vector3Int> e)
			{
				BoundsInt value2 = this.value;
				value2.size = e.newValue;
				this.value = value2;
			});
			base.visualInput.hierarchy.Add(this.m_SizeField);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00012ABC File Offset: 0x00010CBC
		public override void SetValueWithoutNotify(BoundsInt newValue)
		{
			base.SetValueWithoutNotify(newValue);
			this.m_PositionField.SetValueWithoutNotify(base.rawValue.position);
			this.m_SizeField.SetValueWithoutNotify(base.rawValue.size);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00012B06 File Offset: 0x00010D06
		protected override void UpdateMixedValueContent()
		{
			this.m_PositionField.showMixedValue = base.showMixedValue;
			this.m_SizeField.showMixedValue = base.showMixedValue;
		}

		// Token: 0x040001EB RID: 491
		private Vector3IntField m_PositionField;

		// Token: 0x040001EC RID: 492
		private Vector3IntField m_SizeField;

		// Token: 0x040001ED RID: 493
		public new static readonly string ussClassName = "unity-bounds-int-field";

		// Token: 0x040001EE RID: 494
		public new static readonly string labelUssClassName = BoundsIntField.ussClassName + "__label";

		// Token: 0x040001EF RID: 495
		public new static readonly string inputUssClassName = BoundsIntField.ussClassName + "__input";

		// Token: 0x040001F0 RID: 496
		public static readonly string positionUssClassName = BoundsIntField.ussClassName + "__position-field";

		// Token: 0x040001F1 RID: 497
		public static readonly string sizeUssClassName = BoundsIntField.ussClassName + "__size-field";

		// Token: 0x02000069 RID: 105
		public new class UxmlFactory : UxmlFactory<BoundsIntField, BoundsIntField.UxmlTraits>
		{
		}

		// Token: 0x0200006A RID: 106
		public new class UxmlTraits : BaseField<BoundsInt>.UxmlTraits
		{
			// Token: 0x060003F6 RID: 1014 RVA: 0x00012BF8 File Offset: 0x00010DF8
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				BoundsIntField boundsIntField = (BoundsIntField)ve;
				boundsIntField.SetValueWithoutNotify(new BoundsInt(new Vector3Int(this.m_PositionXValue.GetValueFromBag(bag, cc), this.m_PositionYValue.GetValueFromBag(bag, cc), this.m_PositionZValue.GetValueFromBag(bag, cc)), new Vector3Int(this.m_SizeXValue.GetValueFromBag(bag, cc), this.m_SizeYValue.GetValueFromBag(bag, cc), this.m_SizeZValue.GetValueFromBag(bag, cc))));
			}

			// Token: 0x040001F2 RID: 498
			private UxmlIntAttributeDescription m_PositionXValue = new UxmlIntAttributeDescription
			{
				name = "px"
			};

			// Token: 0x040001F3 RID: 499
			private UxmlIntAttributeDescription m_PositionYValue = new UxmlIntAttributeDescription
			{
				name = "py"
			};

			// Token: 0x040001F4 RID: 500
			private UxmlIntAttributeDescription m_PositionZValue = new UxmlIntAttributeDescription
			{
				name = "pz"
			};

			// Token: 0x040001F5 RID: 501
			private UxmlIntAttributeDescription m_SizeXValue = new UxmlIntAttributeDescription
			{
				name = "sx"
			};

			// Token: 0x040001F6 RID: 502
			private UxmlIntAttributeDescription m_SizeYValue = new UxmlIntAttributeDescription
			{
				name = "sy"
			};

			// Token: 0x040001F7 RID: 503
			private UxmlIntAttributeDescription m_SizeZValue = new UxmlIntAttributeDescription
			{
				name = "sz"
			};
		}
	}
}
