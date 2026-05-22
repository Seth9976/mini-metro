using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200038D RID: 909
	internal static class VisualElementUtils
	{
		// Token: 0x0600186C RID: 6252 RVA: 0x000673D4 File Offset: 0x000655D4
		public static string GetUniqueName(string nameBase)
		{
			string text = nameBase;
			int num = 2;
			while (VisualElementUtils.s_usedNames.Contains(text))
			{
				text = nameBase + num.ToString();
				num++;
			}
			VisualElementUtils.s_usedNames.Add(text);
			return text;
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0006741C File Offset: 0x0006561C
		internal static int GetFoldoutDepth(this VisualElement element)
		{
			int num = 0;
			bool flag = element.parent != null;
			if (flag)
			{
				for (VisualElement visualElement = element.parent; visualElement != null; visualElement = visualElement.parent)
				{
					bool flag2 = VisualElementUtils.s_FoldoutType.IsAssignableFrom(visualElement.GetType());
					if (flag2)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x00067478 File Offset: 0x00065678
		internal static void AssignInspectorStyleIfNecessary(this VisualElement element, string classNameToEnable)
		{
			VisualElement firstAncestorWhere = element.GetFirstAncestorWhere((VisualElement i) => i.ClassListContains(VisualElementUtils.s_InspectorElementUssClassName));
			element.EnableInClassList(classNameToEnable, firstAncestorWhere != null);
		}

		// Token: 0x04000C46 RID: 3142
		private static readonly HashSet<string> s_usedNames = new HashSet<string>();

		// Token: 0x04000C47 RID: 3143
		private static readonly Type s_FoldoutType = typeof(Foldout);

		// Token: 0x04000C48 RID: 3144
		private static readonly string s_InspectorElementUssClassName = "unity-inspector-element";
	}
}
