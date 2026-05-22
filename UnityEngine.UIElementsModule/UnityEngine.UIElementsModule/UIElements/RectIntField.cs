using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000077 RID: 119
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class RectIntField : BaseCompositeField<RectInt, IntegerField, int>
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x00013294 File Offset: 0x00011494
		internal override BaseCompositeField<RectInt, IntegerField, int>.FieldDescription[] DescribeFields()
		{
			BaseCompositeField<RectInt, IntegerField, int>.FieldDescription[] array = new BaseCompositeField<RectInt, IntegerField, int>.FieldDescription[4];
			array[0] = new BaseCompositeField<RectInt, IntegerField, int>.FieldDescription("X", "unity-x-input", (RectInt r) => r.x, delegate(ref RectInt r, int v)
			{
				r.x = v;
			});
			array[1] = new BaseCompositeField<RectInt, IntegerField, int>.FieldDescription("Y", "unity-y-input", (RectInt r) => r.y, delegate(ref RectInt r, int v)
			{
				r.y = v;
			});
			array[2] = new BaseCompositeField<RectInt, IntegerField, int>.FieldDescription("W", "unity-width-input", (RectInt r) => r.width, delegate(ref RectInt r, int v)
			{
				r.width = v;
			});
			array[3] = new BaseCompositeField<RectInt, IntegerField, int>.FieldDescription("H", "unity-height-input", (RectInt r) => r.height, delegate(ref RectInt r, int v)
			{
				r.height = v;
			});
			return array;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000133FC File Offset: 0x000115FC
		public RectIntField()
			: this(null)
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00013408 File Offset: 0x00011608
		public RectIntField(string label)
			: base(label, 2)
		{
			base.AddToClassList(RectIntField.ussClassName);
			base.AddToClassList(BaseCompositeField<RectInt, IntegerField, int>.twoLinesVariantUssClassName);
			base.labelElement.AddToClassList(RectIntField.labelUssClassName);
			base.visualInput.AddToClassList(RectIntField.inputUssClassName);
		}

		// Token: 0x0400020D RID: 525
		public new static readonly string ussClassName = "unity-rect-int-field";

		// Token: 0x0400020E RID: 526
		public new static readonly string labelUssClassName = RectIntField.ussClassName + "__label";

		// Token: 0x0400020F RID: 527
		public new static readonly string inputUssClassName = RectIntField.ussClassName + "__input";

		// Token: 0x02000078 RID: 120
		public new class UxmlFactory : UxmlFactory<RectIntField, RectIntField.UxmlTraits>
		{
		}

		// Token: 0x02000079 RID: 121
		public new class UxmlTraits : BaseField<RectInt>.UxmlTraits
		{
			// Token: 0x0600041F RID: 1055 RVA: 0x00013498 File Offset: 0x00011698
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				RectIntField rectIntField = (RectIntField)ve;
				rectIntField.SetValueWithoutNotify(new RectInt(this.m_XValue.GetValueFromBag(bag, cc), this.m_YValue.GetValueFromBag(bag, cc), this.m_WValue.GetValueFromBag(bag, cc), this.m_HValue.GetValueFromBag(bag, cc)));
			}

			// Token: 0x04000210 RID: 528
			private UxmlIntAttributeDescription m_XValue = new UxmlIntAttributeDescription
			{
				name = "x"
			};

			// Token: 0x04000211 RID: 529
			private UxmlIntAttributeDescription m_YValue = new UxmlIntAttributeDescription
			{
				name = "y"
			};

			// Token: 0x04000212 RID: 530
			private UxmlIntAttributeDescription m_WValue = new UxmlIntAttributeDescription
			{
				name = "w"
			};

			// Token: 0x04000213 RID: 531
			private UxmlIntAttributeDescription m_HValue = new UxmlIntAttributeDescription
			{
				name = "h"
			};
		}
	}
}
