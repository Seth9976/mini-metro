using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x0200012F RID: 303
	public class UnsignedLongField : TextValueField<ulong>
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0002795E File Offset: 0x00025B5E
		private UnsignedLongField.UnsignedLongInput unsignedLongInput
		{
			get
			{
				return (UnsignedLongField.UnsignedLongInput)base.textInputBase;
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0002796C File Offset: 0x00025B6C
		protected override string ValueToString(ulong v)
		{
			return v.ToString(base.formatString, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00027998 File Offset: 0x00025B98
		protected override ulong StringToValue(string str)
		{
			ulong num;
			ExpressionEvaluator.Expression expression;
			bool flag = UINumericFieldsUtils.TryConvertStringToULong(str, base.textInputBase.originalText, out num, out expression);
			Action<ExpressionEvaluator.Expression> expressionEvaluated = this.expressionEvaluated;
			if (expressionEvaluated != null)
			{
				expressionEvaluated(expression);
			}
			return flag ? num : base.rawValue;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x000279DF File Offset: 0x00025BDF
		public UnsignedLongField()
			: this(null, 1000)
		{
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000279F0 File Offset: 0x00025BF0
		public UnsignedLongField(string label, int maxLength = 1000)
			: base(label, maxLength, new UnsignedLongField.UnsignedLongInput())
		{
			base.AddToClassList(UnsignedLongField.ussClassName);
			base.labelElement.AddToClassList(UnsignedLongField.labelUssClassName);
			base.visualInput.AddToClassList(UnsignedLongField.inputUssClassName);
			base.AddLabelDragger<ulong>();
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00027A44 File Offset: 0x00025C44
		internal override bool CanTryParse(string textString)
		{
			ulong num;
			return ulong.TryParse(textString, out num);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00027A59 File Offset: 0x00025C59
		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, ulong startValue)
		{
			this.unsignedLongInput.ApplyInputDeviceDelta(delta, speed, startValue);
		}

		// Token: 0x040004C9 RID: 1225
		public new static readonly string ussClassName = "unity-unsigned-long-field";

		// Token: 0x040004CA RID: 1226
		public new static readonly string labelUssClassName = UnsignedLongField.ussClassName + "__label";

		// Token: 0x040004CB RID: 1227
		public new static readonly string inputUssClassName = UnsignedLongField.ussClassName + "__input";

		// Token: 0x02000130 RID: 304
		public new class UxmlFactory : UxmlFactory<UnsignedLongField, UnsignedLongField.UxmlTraits>
		{
		}

		// Token: 0x02000131 RID: 305
		public new class UxmlTraits : TextValueFieldTraits<ulong, UxmlUnsignedLongAttributeDescription>
		{
		}

		// Token: 0x02000132 RID: 306
		private class UnsignedLongInput : TextValueField<ulong>.TextValueInput
		{
			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x06000877 RID: 2167 RVA: 0x00027AB1 File Offset: 0x00025CB1
			private UnsignedLongField parentUnsignedLongField
			{
				get
				{
					return (UnsignedLongField)base.parent;
				}
			}

			// Token: 0x06000878 RID: 2168 RVA: 0x00027ABE File Offset: 0x00025CBE
			internal UnsignedLongInput()
			{
				base.formatString = UINumericFieldsUtils.k_IntFieldFormatString;
			}

			// Token: 0x170001AA RID: 426
			// (get) Token: 0x06000879 RID: 2169 RVA: 0x0001A880 File Offset: 0x00018A80
			protected override string allowedCharacters
			{
				get
				{
					return UINumericFieldsUtils.k_AllowedCharactersForInt;
				}
			}

			// Token: 0x0600087A RID: 2170 RVA: 0x00027AD4 File Offset: 0x00025CD4
			public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, ulong startValue)
			{
				double num = NumericFieldDraggerUtility.CalculateIntDragSensitivity(startValue);
				float num2 = NumericFieldDraggerUtility.Acceleration(speed == DeltaSpeed.Fast, speed == DeltaSpeed.Slow);
				ulong num3 = this.StringToValue(base.text);
				long num4 = (long)Math.Round((double)NumericFieldDraggerUtility.NiceDelta(delta, num2) * num);
				num3 = this.ClampToMinMaxULongValue(num4, num3);
				bool isDelayed = this.parentUnsignedLongField.isDelayed;
				if (isDelayed)
				{
					base.text = this.ValueToString(num3);
				}
				else
				{
					this.parentUnsignedLongField.value = num3;
				}
			}

			// Token: 0x0600087B RID: 2171 RVA: 0x00027B58 File Offset: 0x00025D58
			private ulong ClampToMinMaxULongValue(long niceDelta, ulong value)
			{
				ulong num = (ulong)Math.Abs(niceDelta);
				bool flag = niceDelta > 0L;
				ulong num2;
				if (flag)
				{
					bool flag2 = num > ulong.MaxValue - value;
					if (flag2)
					{
						num2 = ulong.MaxValue;
					}
					else
					{
						num2 = value + num;
					}
				}
				else
				{
					bool flag3 = num > value;
					if (flag3)
					{
						num2 = 0UL;
					}
					else
					{
						num2 = value - num;
					}
				}
				return num2;
			}

			// Token: 0x0600087C RID: 2172 RVA: 0x00027BA8 File Offset: 0x00025DA8
			protected override string ValueToString(ulong v)
			{
				return v.ToString(base.formatString);
			}

			// Token: 0x0600087D RID: 2173 RVA: 0x00027BC8 File Offset: 0x00025DC8
			protected override ulong StringToValue(string str)
			{
				return this.parentUnsignedLongField.StringToValue(str);
			}
		}
	}
}
