using System;
using System.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000396 RID: 918
	internal class StyleMatchingContext
	{
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x00067E83 File Offset: 0x00066083
		public int styleSheetCount
		{
			get
			{
				return this.m_StyleSheetStack.Count;
			}
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00067E90 File Offset: 0x00066090
		public StyleMatchingContext(Action<VisualElement, MatchResultInfo> processResult)
		{
			this.m_StyleSheetStack = new List<StyleSheet>();
			this.variableContext = StyleVariableContext.none;
			this.currentElement = null;
			this.processResult = processResult;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00067ECC File Offset: 0x000660CC
		public void AddStyleSheet(StyleSheet sheet)
		{
			bool flag = sheet == null;
			if (!flag)
			{
				this.m_StyleSheetStack.Add(sheet);
			}
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00067EF4 File Offset: 0x000660F4
		public void RemoveStyleSheetRange(int index, int count)
		{
			this.m_StyleSheetStack.RemoveRange(index, count);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00067F08 File Offset: 0x00066108
		public StyleSheet GetStyleSheetAt(int index)
		{
			return this.m_StyleSheetStack[index];
		}

		// Token: 0x04000C6F RID: 3183
		private List<StyleSheet> m_StyleSheetStack;

		// Token: 0x04000C70 RID: 3184
		public StyleVariableContext variableContext;

		// Token: 0x04000C71 RID: 3185
		public VisualElement currentElement;

		// Token: 0x04000C72 RID: 3186
		public Action<VisualElement, MatchResultInfo> processResult;

		// Token: 0x04000C73 RID: 3187
		public AncestorFilter ancestorFilter = new AncestorFilter();
	}
}
