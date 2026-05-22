using System;

namespace UnityEngine
{
	// Token: 0x02000150 RID: 336
	internal static class UINumericFieldsUtils
	{
		// Token: 0x06000707 RID: 1799 RVA: 0x00011038 File Offset: 0x0000F238
		public static bool TryConvertStringToDouble(string str, out double value, out ExpressionEvaluator.Expression expr)
		{
			expr = null;
			string text = str.ToLower();
			string text2 = text;
			string text3 = text2;
			if (!(text3 == "inf") && !(text3 == "infinity"))
			{
				if (!(text3 == "-inf") && !(text3 == "-infinity"))
				{
					if (!(text3 == "nan"))
					{
						return ExpressionEvaluator.Evaluate<double>(str, out value, out expr);
					}
					value = double.NaN;
				}
				else
				{
					value = double.NegativeInfinity;
				}
			}
			else
			{
				value = double.PositiveInfinity;
			}
			return true;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000110D0 File Offset: 0x0000F2D0
		public static bool TryConvertStringToDouble(string str, string initialValueAsString, out double value, out ExpressionEvaluator.Expression expression)
		{
			bool flag = UINumericFieldsUtils.TryConvertStringToDouble(str, out value, out expression);
			bool flag2 = !flag && expression != null && !string.IsNullOrEmpty(initialValueAsString);
			if (flag2)
			{
				double num;
				ExpressionEvaluator.Expression expression2;
				bool flag3 = UINumericFieldsUtils.TryConvertStringToDouble(initialValueAsString, out num, out expression2);
				if (flag3)
				{
					value = num;
					flag = expression.Evaluate<double>(ref value, 0, 1);
				}
			}
			return flag;
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00011128 File Offset: 0x0000F328
		public static bool TryConvertStringToFloat(string str, string initialValueAsString, out float value, out ExpressionEvaluator.Expression expression)
		{
			double num;
			bool flag = UINumericFieldsUtils.TryConvertStringToDouble(str, initialValueAsString, out num, out expression);
			value = Mathf.ClampToFloat(num);
			return flag;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00011150 File Offset: 0x0000F350
		public static bool TryConvertStringToLong(string str, out long value, out ExpressionEvaluator.Expression expr)
		{
			return ExpressionEvaluator.Evaluate<long>(str, out value, out expr);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0001116C File Offset: 0x0000F36C
		public static bool TryConvertStringToLong(string str, string initialValueAsString, out long value, out ExpressionEvaluator.Expression expression)
		{
			bool flag = UINumericFieldsUtils.TryConvertStringToLong(str, out value, out expression);
			bool flag2 = !flag && expression != null && !string.IsNullOrEmpty(initialValueAsString);
			if (flag2)
			{
				long num;
				ExpressionEvaluator.Expression expression2;
				bool flag3 = UINumericFieldsUtils.TryConvertStringToLong(initialValueAsString, out num, out expression2);
				if (flag3)
				{
					value = num;
					flag = expression.Evaluate<long>(ref value, 0, 1);
				}
			}
			return flag;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000111C4 File Offset: 0x0000F3C4
		public static bool TryConvertStringToULong(string str, out ulong value, out ExpressionEvaluator.Expression expr)
		{
			return ExpressionEvaluator.Evaluate<ulong>(str, out value, out expr);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000111E0 File Offset: 0x0000F3E0
		public static bool TryConvertStringToULong(string str, string initialValueAsString, out ulong value, out ExpressionEvaluator.Expression expression)
		{
			bool flag = UINumericFieldsUtils.TryConvertStringToULong(str, out value, out expression);
			bool flag2 = !flag && expression != null && !string.IsNullOrEmpty(initialValueAsString);
			if (flag2)
			{
				ulong num;
				ExpressionEvaluator.Expression expression2;
				bool flag3 = UINumericFieldsUtils.TryConvertStringToULong(initialValueAsString, out num, out expression2);
				if (flag3)
				{
					value = num;
					flag = expression.Evaluate<ulong>(ref value, 0, 1);
				}
			}
			return flag;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00011238 File Offset: 0x0000F438
		public static bool TryConvertStringToInt(string str, string initialValueAsString, out int value, out ExpressionEvaluator.Expression expression)
		{
			long num;
			bool flag = UINumericFieldsUtils.TryConvertStringToLong(str, initialValueAsString, out num, out expression);
			value = Mathf.ClampToInt(num);
			return flag;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00011260 File Offset: 0x0000F460
		public static bool TryConvertStringToUInt(string str, string initialValueAsString, out uint value, out ExpressionEvaluator.Expression expression)
		{
			long num;
			bool flag = UINumericFieldsUtils.TryConvertStringToLong(str, initialValueAsString, out num, out expression);
			value = Mathf.ClampToUInt(num);
			return flag;
		}

		// Token: 0x04000521 RID: 1313
		public static readonly string k_AllowedCharactersForFloat = "inftynaeINFTYNAE0123456789.,-*/+%^()cosqrludxvRL=pP#";

		// Token: 0x04000522 RID: 1314
		public static readonly string k_AllowedCharactersForInt = "0123456789-*/+%^()cosintaqrtelfundxvRL,=pPI#";

		// Token: 0x04000523 RID: 1315
		public static readonly string k_DoubleFieldFormatString = "R";

		// Token: 0x04000524 RID: 1316
		public static readonly string k_FloatFieldFormatString = "g7";

		// Token: 0x04000525 RID: 1317
		public static readonly string k_IntFieldFormatString = "#######0";
	}
}
