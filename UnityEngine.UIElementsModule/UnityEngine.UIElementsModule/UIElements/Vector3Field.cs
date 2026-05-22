using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x0200007F RID: 127
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class Vector3Field : BaseCompositeField<Vector3, FloatField, float>
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x000137B0 File Offset: 0x000119B0
		internal override BaseCompositeField<Vector3, FloatField, float>.FieldDescription[] DescribeFields()
		{
			BaseCompositeField<Vector3, FloatField, float>.FieldDescription[] array = new BaseCompositeField<Vector3, FloatField, float>.FieldDescription[3];
			array[0] = new BaseCompositeField<Vector3, FloatField, float>.FieldDescription("X", "unity-x-input", (Vector3 r) => r.x, delegate(ref Vector3 r, float v)
			{
				r.x = v;
			});
			array[1] = new BaseCompositeField<Vector3, FloatField, float>.FieldDescription("Y", "unity-y-input", (Vector3 r) => r.y, delegate(ref Vector3 r, float v)
			{
				r.y = v;
			});
			array[2] = new BaseCompositeField<Vector3, FloatField, float>.FieldDescription("Z", "unity-z-input", (Vector3 r) => r.z, delegate(ref Vector3 r, float v)
			{
				r.z = v;
			});
			return array;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000138C4 File Offset: 0x00011AC4
		public Vector3Field()
			: this(null)
		{
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x000138CF File Offset: 0x00011ACF
		public Vector3Field(string label)
			: base(label, 3)
		{
			base.AddToClassList(Vector3Field.ussClassName);
			base.labelElement.AddToClassList(Vector3Field.labelUssClassName);
			base.visualInput.AddToClassList(Vector3Field.inputUssClassName);
		}

		// Token: 0x04000227 RID: 551
		public new static readonly string ussClassName = "unity-vector3-field";

		// Token: 0x04000228 RID: 552
		public new static readonly string labelUssClassName = Vector3Field.ussClassName + "__label";

		// Token: 0x04000229 RID: 553
		public new static readonly string inputUssClassName = Vector3Field.ussClassName + "__input";

		// Token: 0x02000080 RID: 128
		public new class UxmlFactory : UxmlFactory<Vector3Field, Vector3Field.UxmlTraits>
		{
		}

		// Token: 0x02000081 RID: 129
		public new class UxmlTraits : BaseField<Vector3>.UxmlTraits
		{
			// Token: 0x0600043D RID: 1085 RVA: 0x00013948 File Offset: 0x00011B48
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				Vector3Field vector3Field = (Vector3Field)ve;
				vector3Field.SetValueWithoutNotify(new Vector3(this.m_XValue.GetValueFromBag(bag, cc), this.m_YValue.GetValueFromBag(bag, cc), this.m_ZValue.GetValueFromBag(bag, cc)));
			}

			// Token: 0x0400022A RID: 554
			private UxmlFloatAttributeDescription m_XValue = new UxmlFloatAttributeDescription
			{
				name = "x"
			};

			// Token: 0x0400022B RID: 555
			private UxmlFloatAttributeDescription m_YValue = new UxmlFloatAttributeDescription
			{
				name = "y"
			};

			// Token: 0x0400022C RID: 556
			private UxmlFloatAttributeDescription m_ZValue = new UxmlFloatAttributeDescription
			{
				name = "z"
			};
		}
	}
}
