using System;
using System.Globalization;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x0200009B RID: 155
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class FloatField : TextValueField<float>
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00014BDA File Offset: 0x00012DDA
		private FloatField.FloatInput floatInput
		{
			get
			{
				return (FloatField.FloatInput)base.textInputBase;
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00014BE8 File Offset: 0x00012DE8
		protected override string ValueToString(float v)
		{
			return v.ToString(base.formatString, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00014C14 File Offset: 0x00012E14
		protected override float StringToValue(string str)
		{
			float num;
			ExpressionEvaluator.Expression expression;
			bool flag = UINumericFieldsUtils.TryConvertStringToFloat(str, base.textInputBase.originalText, out num, out expression);
			Action<ExpressionEvaluator.Expression> expressionEvaluated = this.expressionEvaluated;
			if (expressionEvaluated != null)
			{
				expressionEvaluated(expression);
			}
			return flag ? num : base.rawValue;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00014C5B File Offset: 0x00012E5B
		public FloatField()
			: this(null, 1000)
		{
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00014C6C File Offset: 0x00012E6C
		public FloatField(string label, int maxLength = 1000)
			: base(label, maxLength, new FloatField.FloatInput())
		{
			base.AddToClassList(FloatField.ussClassName);
			base.labelElement.AddToClassList(FloatField.labelUssClassName);
			base.visualInput.AddToClassList(FloatField.inputUssClassName);
			base.AddLabelDragger<float>();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00014CC0 File Offset: 0x00012EC0
		internal override bool CanTryParse(string textString)
		{
			float num;
			return float.TryParse(textString, out num);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00014CD5 File Offset: 0x00012ED5
		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue)
		{
			this.floatInput.ApplyInputDeviceDelta(delta, speed, startValue);
		}

		// Token: 0x04000273 RID: 627
		public new static readonly string ussClassName = "unity-float-field";

		// Token: 0x04000274 RID: 628
		public new static readonly string labelUssClassName = FloatField.ussClassName + "__label";

		// Token: 0x04000275 RID: 629
		public new static readonly string inputUssClassName = FloatField.ussClassName + "__input";

		// Token: 0x0200009C RID: 156
		public new class UxmlFactory : UxmlFactory<FloatField, FloatField.UxmlTraits>
		{
		}

		// Token: 0x0200009D RID: 157
		public new class UxmlTraits : TextValueFieldTraits<float, UxmlFloatAttributeDescription>
		{
		}

		// Token: 0x0200009E RID: 158
		private class FloatInput : TextValueField<float>.TextValueInput
		{
			// Token: 0x170000CB RID: 203
			// (get) Token: 0x060004AE RID: 1198 RVA: 0x00014D2D File Offset: 0x00012F2D
			private FloatField parentFloatField
			{
				get
				{
					return (FloatField)base.parent;
				}
			}

			// Token: 0x060004AF RID: 1199 RVA: 0x00014D3A File Offset: 0x00012F3A
			internal FloatInput()
			{
				base.formatString = UINumericFieldsUtils.k_FloatFieldFormatString;
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00014334 File Offset: 0x00012534
			protected override string allowedCharacters
			{
				get
				{
					return UINumericFieldsUtils.k_AllowedCharactersForFloat;
				}
			}

			// Token: 0x060004B1 RID: 1201 RVA: 0x00014D50 File Offset: 0x00012F50
			public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue)
			{
				double num = NumericFieldDraggerUtility.CalculateFloatDragSensitivity((double)startValue);
				float num2 = NumericFieldDraggerUtility.Acceleration(speed == DeltaSpeed.Fast, speed == DeltaSpeed.Slow);
				double num3 = (double)this.StringToValue(base.text);
				num3 += (double)NumericFieldDraggerUtility.NiceDelta(delta, num2) * num;
				num3 = Mathf.RoundBasedOnMinimumDifference(num3, num);
				bool isDelayed = this.parentFloatField.isDelayed;
				if (isDelayed)
				{
					base.text = this.ValueToString(Mathf.ClampToFloat(num3));
				}
				else
				{
					this.parentFloatField.value = Mathf.ClampToFloat(num3);
				}
			}

			// Token: 0x060004B2 RID: 1202 RVA: 0x00014DD8 File Offset: 0x00012FD8
			protected override string ValueToString(float v)
			{
				return v.ToString(base.formatString);
			}

			// Token: 0x060004B3 RID: 1203 RVA: 0x00014DF8 File Offset: 0x00012FF8
			protected override float StringToValue(string str)
			{
				return this.parentFloatField.StringToValue(str);
			}
		}
	}
}
