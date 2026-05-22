using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x0200012B RID: 299
	public class UnsignedIntegerField : TextValueField<uint>
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00027722 File Offset: 0x00025922
		private UnsignedIntegerField.UnsignedIntegerInput integerInput
		{
			get
			{
				return (UnsignedIntegerField.UnsignedIntegerInput)base.textInputBase;
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00027730 File Offset: 0x00025930
		protected override string ValueToString(uint v)
		{
			return v.ToString(base.formatString, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0002775C File Offset: 0x0002595C
		protected override uint StringToValue(string str)
		{
			uint num;
			ExpressionEvaluator.Expression expression;
			bool flag = UINumericFieldsUtils.TryConvertStringToUInt(str, base.textInputBase.originalText, out num, out expression);
			Action<ExpressionEvaluator.Expression> expressionEvaluated = this.expressionEvaluated;
			if (expressionEvaluated != null)
			{
				expressionEvaluated(expression);
			}
			return flag ? num : base.rawValue;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x000277A3 File Offset: 0x000259A3
		public UnsignedIntegerField()
			: this(null, 1000)
		{
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x000277B4 File Offset: 0x000259B4
		public UnsignedIntegerField(string label, int maxLength = 1000)
			: base(label, maxLength, new UnsignedIntegerField.UnsignedIntegerInput())
		{
			base.AddToClassList(UnsignedIntegerField.ussClassName);
			base.labelElement.AddToClassList(UnsignedIntegerField.labelUssClassName);
			base.visualInput.AddToClassList(UnsignedIntegerField.inputUssClassName);
			base.AddLabelDragger<uint>();
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00027808 File Offset: 0x00025A08
		internal override bool CanTryParse(string textString)
		{
			uint num;
			return uint.TryParse(textString, out num);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0002781D File Offset: 0x00025A1D
		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, uint startValue)
		{
			this.integerInput.ApplyInputDeviceDelta(delta, speed, startValue);
		}

		// Token: 0x040004C6 RID: 1222
		public new static readonly string ussClassName = "unity-unsigned-integer-field";

		// Token: 0x040004C7 RID: 1223
		public new static readonly string labelUssClassName = UnsignedIntegerField.ussClassName + "__label";

		// Token: 0x040004C8 RID: 1224
		public new static readonly string inputUssClassName = UnsignedIntegerField.ussClassName + "__input";

		// Token: 0x0200012C RID: 300
		public new class UxmlFactory : UxmlFactory<UnsignedIntegerField, UnsignedIntegerField.UxmlTraits>
		{
		}

		// Token: 0x0200012D RID: 301
		public new class UxmlTraits : TextValueFieldTraits<uint, UxmlUnsignedIntAttributeDescription>
		{
		}

		// Token: 0x0200012E RID: 302
		private class UnsignedIntegerInput : TextValueField<uint>.TextValueInput
		{
			// Token: 0x170001A6 RID: 422
			// (get) Token: 0x06000867 RID: 2151 RVA: 0x00027875 File Offset: 0x00025A75
			private UnsignedIntegerField parentUnsignedIntegerField
			{
				get
				{
					return (UnsignedIntegerField)base.parent;
				}
			}

			// Token: 0x06000868 RID: 2152 RVA: 0x00027882 File Offset: 0x00025A82
			internal UnsignedIntegerInput()
			{
				base.formatString = UINumericFieldsUtils.k_IntFieldFormatString;
			}

			// Token: 0x170001A7 RID: 423
			// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001A880 File Offset: 0x00018A80
			protected override string allowedCharacters
			{
				get
				{
					return UINumericFieldsUtils.k_AllowedCharactersForInt;
				}
			}

			// Token: 0x0600086A RID: 2154 RVA: 0x00027898 File Offset: 0x00025A98
			public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, uint startValue)
			{
				double num = (double)NumericFieldDraggerUtility.CalculateIntDragSensitivity((long)((ulong)startValue));
				float num2 = NumericFieldDraggerUtility.Acceleration(speed == DeltaSpeed.Fast, speed == DeltaSpeed.Slow);
				long num3 = (long)((ulong)this.StringToValue(base.text));
				num3 += (long)Math.Round((double)NumericFieldDraggerUtility.NiceDelta(delta, num2) * num);
				bool isDelayed = this.parentUnsignedIntegerField.isDelayed;
				if (isDelayed)
				{
					base.text = this.ValueToString(Mathf.ClampToUInt(num3));
				}
				else
				{
					this.parentUnsignedIntegerField.value = Mathf.ClampToUInt(num3);
				}
			}

			// Token: 0x0600086B RID: 2155 RVA: 0x00027920 File Offset: 0x00025B20
			protected override string ValueToString(uint v)
			{
				return v.ToString(base.formatString);
			}

			// Token: 0x0600086C RID: 2156 RVA: 0x00027940 File Offset: 0x00025B40
			protected override uint StringToValue(string str)
			{
				return this.parentUnsignedIntegerField.StringToValue(str);
			}
		}
	}
}
