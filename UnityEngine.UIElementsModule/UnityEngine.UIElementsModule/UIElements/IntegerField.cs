using System;
using System.Globalization;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C4 RID: 196
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class IntegerField : TextValueField<int>
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0001A70B File Offset: 0x0001890B
		private IntegerField.IntegerInput integerInput
		{
			get
			{
				return (IntegerField.IntegerInput)base.textInputBase;
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001A718 File Offset: 0x00018918
		protected override string ValueToString(int v)
		{
			return v.ToString(base.formatString, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001A744 File Offset: 0x00018944
		protected override int StringToValue(string str)
		{
			int num;
			ExpressionEvaluator.Expression expression;
			bool flag = UINumericFieldsUtils.TryConvertStringToInt(str, base.textInputBase.originalText, out num, out expression);
			Action<ExpressionEvaluator.Expression> expressionEvaluated = this.expressionEvaluated;
			if (expressionEvaluated != null)
			{
				expressionEvaluated(expression);
			}
			return flag ? num : base.rawValue;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001A78B File Offset: 0x0001898B
		public IntegerField()
			: this(null, 1000)
		{
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001A79C File Offset: 0x0001899C
		public IntegerField(string label, int maxLength = 1000)
			: base(label, maxLength, new IntegerField.IntegerInput())
		{
			base.AddToClassList(IntegerField.ussClassName);
			base.labelElement.AddToClassList(IntegerField.labelUssClassName);
			base.visualInput.AddToClassList(IntegerField.inputUssClassName);
			base.AddLabelDragger<int>();
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001A7F0 File Offset: 0x000189F0
		internal override bool CanTryParse(string textString)
		{
			int num;
			return int.TryParse(textString, out num);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001A805 File Offset: 0x00018A05
		public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue)
		{
			this.integerInput.ApplyInputDeviceDelta(delta, speed, startValue);
		}

		// Token: 0x04000317 RID: 791
		public new static readonly string ussClassName = "unity-integer-field";

		// Token: 0x04000318 RID: 792
		public new static readonly string labelUssClassName = IntegerField.ussClassName + "__label";

		// Token: 0x04000319 RID: 793
		public new static readonly string inputUssClassName = IntegerField.ussClassName + "__input";

		// Token: 0x020000C5 RID: 197
		public new class UxmlFactory : UxmlFactory<IntegerField, IntegerField.UxmlTraits>
		{
		}

		// Token: 0x020000C6 RID: 198
		public new class UxmlTraits : TextValueFieldTraits<int, UxmlIntAttributeDescription>
		{
		}

		// Token: 0x020000C7 RID: 199
		private class IntegerInput : TextValueField<int>.TextValueInput
		{
			// Token: 0x17000109 RID: 265
			// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001A85D File Offset: 0x00018A5D
			private IntegerField parentIntegerField
			{
				get
				{
					return (IntegerField)base.parent;
				}
			}

			// Token: 0x060005CB RID: 1483 RVA: 0x0001A86A File Offset: 0x00018A6A
			internal IntegerInput()
			{
				base.formatString = UINumericFieldsUtils.k_IntFieldFormatString;
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001A880 File Offset: 0x00018A80
			protected override string allowedCharacters
			{
				get
				{
					return UINumericFieldsUtils.k_AllowedCharactersForInt;
				}
			}

			// Token: 0x060005CD RID: 1485 RVA: 0x0001A888 File Offset: 0x00018A88
			public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue)
			{
				double num = (double)NumericFieldDraggerUtility.CalculateIntDragSensitivity((long)startValue);
				float num2 = NumericFieldDraggerUtility.Acceleration(speed == DeltaSpeed.Fast, speed == DeltaSpeed.Slow);
				long num3 = (long)this.StringToValue(base.text);
				num3 += (long)Math.Round((double)NumericFieldDraggerUtility.NiceDelta(delta, num2) * num);
				bool isDelayed = this.parentIntegerField.isDelayed;
				if (isDelayed)
				{
					base.text = this.ValueToString(Mathf.ClampToInt(num3));
				}
				else
				{
					this.parentIntegerField.value = Mathf.ClampToInt(num3);
				}
			}

			// Token: 0x060005CE RID: 1486 RVA: 0x0001A910 File Offset: 0x00018B10
			protected override string ValueToString(int v)
			{
				return v.ToString(base.formatString);
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x0001A930 File Offset: 0x00018B30
			protected override int StringToValue(string str)
			{
				return this.parentIntegerField.StringToValue(str);
			}
		}
	}
}
