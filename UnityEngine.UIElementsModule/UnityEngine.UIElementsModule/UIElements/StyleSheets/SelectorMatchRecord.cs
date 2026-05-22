using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200040A RID: 1034
	internal struct SelectorMatchRecord
	{
		// Token: 0x06001BA2 RID: 7074 RVA: 0x00081C8A File Offset: 0x0007FE8A
		public SelectorMatchRecord(StyleSheet sheet, int styleSheetIndexInStack)
		{
			this = default(SelectorMatchRecord);
			this.sheet = sheet;
			this.styleSheetIndexInStack = styleSheetIndexInStack;
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x00081CA4 File Offset: 0x0007FEA4
		public static int Compare(SelectorMatchRecord a, SelectorMatchRecord b)
		{
			bool flag = a.sheet.isDefaultStyleSheet != b.sheet.isDefaultStyleSheet;
			int num;
			if (flag)
			{
				num = (a.sheet.isDefaultStyleSheet ? (-1) : 1);
			}
			else
			{
				int num2 = a.complexSelector.specificity.CompareTo(b.complexSelector.specificity);
				bool flag2 = num2 == 0;
				if (flag2)
				{
					num2 = a.styleSheetIndexInStack.CompareTo(b.styleSheetIndexInStack);
				}
				bool flag3 = num2 == 0;
				if (flag3)
				{
					num2 = a.complexSelector.orderInStyleSheet.CompareTo(b.complexSelector.orderInStyleSheet);
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x04000FA9 RID: 4009
		public StyleSheet sheet;

		// Token: 0x04000FAA RID: 4010
		public int styleSheetIndexInStack;

		// Token: 0x04000FAB RID: 4011
		public StyleComplexSelector complexSelector;
	}
}
