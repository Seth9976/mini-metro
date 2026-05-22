using System;
using System.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000042 RID: 66
	[ExcludeFromObjectFactory]
	[ExcludeFromPreset]
	[Serializable]
	public class TextStyleSheet : ScriptableObject
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00021944 File Offset: 0x0001FB44
		internal List<TextStyle> styles
		{
			get
			{
				return this.m_StyleList;
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0002195C File Offset: 0x0001FB5C
		private void Reset()
		{
			this.LoadStyleDictionaryInternal();
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00021968 File Offset: 0x0001FB68
		public TextStyle GetStyle(int hashCode)
		{
			bool flag = this.m_StyleLookupDictionary == null;
			if (flag)
			{
				this.LoadStyleDictionaryInternal();
			}
			TextStyle textStyle;
			bool flag2 = this.m_StyleLookupDictionary.TryGetValue(hashCode, out textStyle);
			TextStyle textStyle2;
			if (flag2)
			{
				textStyle2 = textStyle;
			}
			else
			{
				textStyle2 = null;
			}
			return textStyle2;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000219A8 File Offset: 0x0001FBA8
		public TextStyle GetStyle(string name)
		{
			bool flag = this.m_StyleLookupDictionary == null;
			if (flag)
			{
				this.LoadStyleDictionaryInternal();
			}
			int hashCodeCaseInSensitive = TextUtilities.GetHashCodeCaseInSensitive(name);
			TextStyle textStyle;
			bool flag2 = this.m_StyleLookupDictionary.TryGetValue(hashCodeCaseInSensitive, out textStyle);
			TextStyle textStyle2;
			if (flag2)
			{
				textStyle2 = textStyle;
			}
			else
			{
				textStyle2 = null;
			}
			return textStyle2;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0002195C File Offset: 0x0001FB5C
		public void RefreshStyles()
		{
			this.LoadStyleDictionaryInternal();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x000219F0 File Offset: 0x0001FBF0
		private void LoadStyleDictionaryInternal()
		{
			bool flag = this.m_StyleLookupDictionary == null;
			if (flag)
			{
				this.m_StyleLookupDictionary = new Dictionary<int, TextStyle>();
			}
			else
			{
				this.m_StyleLookupDictionary.Clear();
			}
			for (int i = 0; i < this.m_StyleList.Count; i++)
			{
				this.m_StyleList[i].RefreshStyle();
				bool flag2 = !this.m_StyleLookupDictionary.ContainsKey(this.m_StyleList[i].hashCode);
				if (flag2)
				{
					this.m_StyleLookupDictionary.Add(this.m_StyleList[i].hashCode, this.m_StyleList[i]);
				}
			}
			int hashCodeCaseInSensitive = TextUtilities.GetHashCodeCaseInSensitive("Normal");
			bool flag3 = !this.m_StyleLookupDictionary.ContainsKey(hashCodeCaseInSensitive);
			if (flag3)
			{
				TextStyle textStyle = new TextStyle("Normal", string.Empty, string.Empty);
				this.m_StyleList.Add(textStyle);
				this.m_StyleLookupDictionary.Add(hashCodeCaseInSensitive, textStyle);
			}
		}

		// Token: 0x04000395 RID: 917
		[SerializeField]
		private List<TextStyle> m_StyleList = new List<TextStyle>(1);

		// Token: 0x04000396 RID: 918
		private Dictionary<int, TextStyle> m_StyleLookupDictionary;
	}
}
