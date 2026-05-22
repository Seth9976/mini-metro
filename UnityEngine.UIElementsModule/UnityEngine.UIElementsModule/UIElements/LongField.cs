using System;
using System.Globalization;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x020000CE RID: 206
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class LongField : TextValueField<long>
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001AA1C File Offset: 0x00018C1C
		private LongField.LongInput longInput
		{
			get
			{
				return (LongField.LongInput)base.textInputBase;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001AA2C File Offset: 0x00018C2C
		protected override string ValueToString(long v)
		{
			return v.ToString(base.formatString, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001AA58 File Offset: 0x00018C58
		protected override long StringToValue(string str)
		{
			long num;
			ExpressionEvaluator.Expression expression;
			bool flag = UINumericFieldsUtils.TryConvertStringToLong(str, base.textInputBase.originalText, out num, out expression);
			Action<ExpressionEvaluator.Expression> expressionEvaluated = this.expressionEvaluated;
			if (expressionEvaluated != null)
			{
				expressionEvaluated(expression);
			}
			return flag ? num : base.rawValue;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001AA9F File Offset: 0x00018C9F
		public LongField()
			: this(null, 1000)
		{
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001AAB0 File Offset: 0x00018CB0
		public LongField(string label, int maxLength = 1000)
			: base(label, maxLength, new LongField.LongInput())
		{
			base.AddToClassList(LongField.ussClassName);
			base.labelElement.AddToClassList(LongField.labelUssClassName);
			base.visualInput.AddToClassList(LongField.inputUssClassName);
			base.AddLabelDragger<long>();
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001AB04 File Offset: 0x00018D04
		internal override bool CanTryParse(string textString)
		{
			long num;
			return long.TryParse(textString, out num);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001AB19 File Offset: 0x00018D19
		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, long startValue)
		{
			this.longInput.ApplyInputDeviceDelta(delta, speed, startValue);
		}

		// Token: 0x0400031F RID: 799
		public new static readonly string ussClassName = "unity-long-field";

		// Token: 0x04000320 RID: 800
		public new static readonly string labelUssClassName = LongField.ussClassName + "__label";

		// Token: 0x04000321 RID: 801
		public new static readonly string inputUssClassName = LongField.ussClassName + "__input";

		// Token: 0x020000CF RID: 207
		public new class UxmlFactory : UxmlFactory<LongField, LongField.UxmlTraits>
		{
		}

		// Token: 0x020000D0 RID: 208
		public new class UxmlTraits : TextValueFieldTraits<long, UxmlLongAttributeDescription>
		{
		}

		// Token: 0x020000D1 RID: 209
		private class LongInput : TextValueField<long>.TextValueInput
		{
			// Token: 0x17000110 RID: 272
			// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001AB71 File Offset: 0x00018D71
			private LongField parentLongField
			{
				get
				{
					return (LongField)base.parent;
				}
			}

			// Token: 0x060005E9 RID: 1513 RVA: 0x0001AB7E File Offset: 0x00018D7E
			internal LongInput()
			{
				base.formatString = UINumericFieldsUtils.k_IntFieldFormatString;
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001AB94 File Offset: 0x00018D94
			protected override string allowedCharacters
			{
				get
				{
					return UINumericFieldsUtils.k_AllowedCharactersForInt;
				}
			}

			// Token: 0x060005EB RID: 1515 RVA: 0x0001ABAC File Offset: 0x00018DAC
			public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, long startValue)
			{
				double num = (double)NumericFieldDraggerUtility.CalculateIntDragSensitivity(startValue);
				float num2 = NumericFieldDraggerUtility.Acceleration(speed == DeltaSpeed.Fast, speed == DeltaSpeed.Slow);
				long num3 = this.StringToValue(base.text);
				long num4 = (long)Math.Round((double)NumericFieldDraggerUtility.NiceDelta(delta, num2) * num);
				num3 = this.ClampMinMaxLongValue(num4, num3);
				bool isDelayed = this.parentLongField.isDelayed;
				if (isDelayed)
				{
					base.text = this.ValueToString(num3);
				}
				else
				{
					this.parentLongField.value = num3;
				}
			}

			// Token: 0x060005EC RID: 1516 RVA: 0x0001AC30 File Offset: 0x00018E30
			private long ClampMinMaxLongValue(long niceDelta, long value)
			{
				long num = Math.Abs(niceDelta);
				bool flag = niceDelta > 0L;
				long num2;
				if (flag)
				{
					bool flag2 = value > 0L && num > long.MaxValue - value;
					if (flag2)
					{
						num2 = long.MaxValue;
					}
					else
					{
						num2 = value + niceDelta;
					}
				}
				else
				{
					bool flag3 = value < 0L && value < long.MinValue + num;
					if (flag3)
					{
						num2 = long.MinValue;
					}
					else
					{
						num2 = value - num;
					}
				}
				return num2;
			}

			// Token: 0x060005ED RID: 1517 RVA: 0x0001ACAC File Offset: 0x00018EAC
			protected override string ValueToString(long v)
			{
				return v.ToString(base.formatString);
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x0001ACCC File Offset: 0x00018ECC
			protected override long StringToValue(string str)
			{
				return this.parentLongField.StringToValue(str);
			}
		}
	}
}
