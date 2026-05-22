using System;
using System.Globalization;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x0200008F RID: 143
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class DoubleField : TextValueField<double>
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x000141BE File Offset: 0x000123BE
		private DoubleField.DoubleInput doubleInput
		{
			get
			{
				return (DoubleField.DoubleInput)base.textInputBase;
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000141CC File Offset: 0x000123CC
		protected override string ValueToString(double v)
		{
			return v.ToString(base.formatString, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000141F8 File Offset: 0x000123F8
		protected override double StringToValue(string str)
		{
			double num;
			ExpressionEvaluator.Expression expression;
			bool flag = UINumericFieldsUtils.TryConvertStringToDouble(str, base.textInputBase.originalText, out num, out expression);
			Action<ExpressionEvaluator.Expression> expressionEvaluated = this.expressionEvaluated;
			if (expressionEvaluated != null)
			{
				expressionEvaluated(expression);
			}
			return flag ? num : base.rawValue;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001423F File Offset: 0x0001243F
		public DoubleField()
			: this(null, 1000)
		{
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00014250 File Offset: 0x00012450
		public DoubleField(string label, int maxLength = 1000)
			: base(label, maxLength, new DoubleField.DoubleInput())
		{
			base.AddToClassList(DoubleField.ussClassName);
			base.labelElement.AddToClassList(DoubleField.labelUssClassName);
			base.visualInput.AddToClassList(DoubleField.inputUssClassName);
			base.AddLabelDragger<double>();
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000142A4 File Offset: 0x000124A4
		internal override bool CanTryParse(string textString)
		{
			double num;
			return double.TryParse(textString, out num);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000142B9 File Offset: 0x000124B9
		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, double startValue)
		{
			this.doubleInput.ApplyInputDeviceDelta(delta, speed, startValue);
		}

		// Token: 0x0400025B RID: 603
		public new static readonly string ussClassName = "unity-double-field";

		// Token: 0x0400025C RID: 604
		public new static readonly string labelUssClassName = DoubleField.ussClassName + "__label";

		// Token: 0x0400025D RID: 605
		public new static readonly string inputUssClassName = DoubleField.ussClassName + "__input";

		// Token: 0x02000090 RID: 144
		public new class UxmlFactory : UxmlFactory<DoubleField, DoubleField.UxmlTraits>
		{
		}

		// Token: 0x02000091 RID: 145
		public new class UxmlTraits : TextValueFieldTraits<double, UxmlDoubleAttributeDescription>
		{
		}

		// Token: 0x02000092 RID: 146
		private class DoubleInput : TextValueField<double>.TextValueInput
		{
			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x0600047E RID: 1150 RVA: 0x00014311 File Offset: 0x00012511
			private DoubleField parentDoubleField
			{
				get
				{
					return (DoubleField)base.parent;
				}
			}

			// Token: 0x0600047F RID: 1151 RVA: 0x0001431E File Offset: 0x0001251E
			internal DoubleInput()
			{
				base.formatString = UINumericFieldsUtils.k_DoubleFieldFormatString;
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000480 RID: 1152 RVA: 0x00014334 File Offset: 0x00012534
			protected override string allowedCharacters
			{
				get
				{
					return UINumericFieldsUtils.k_AllowedCharactersForFloat;
				}
			}

			// Token: 0x06000481 RID: 1153 RVA: 0x0001433C File Offset: 0x0001253C
			public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, double startValue)
			{
				double num = NumericFieldDraggerUtility.CalculateFloatDragSensitivity(startValue);
				float num2 = NumericFieldDraggerUtility.Acceleration(speed == DeltaSpeed.Fast, speed == DeltaSpeed.Slow);
				double num3 = this.StringToValue(base.text);
				num3 += (double)NumericFieldDraggerUtility.NiceDelta(delta, num2) * num;
				num3 = Mathf.RoundBasedOnMinimumDifference(num3, num);
				bool isDelayed = this.parentDoubleField.isDelayed;
				if (isDelayed)
				{
					base.text = this.ValueToString(num3);
				}
				else
				{
					this.parentDoubleField.value = num3;
				}
			}

			// Token: 0x06000482 RID: 1154 RVA: 0x000143B8 File Offset: 0x000125B8
			protected override string ValueToString(double v)
			{
				return v.ToString(base.formatString);
			}

			// Token: 0x06000483 RID: 1155 RVA: 0x000143D8 File Offset: 0x000125D8
			protected override double StringToValue(string str)
			{
				return this.parentDoubleField.StringToValue(str);
			}
		}
	}
}
