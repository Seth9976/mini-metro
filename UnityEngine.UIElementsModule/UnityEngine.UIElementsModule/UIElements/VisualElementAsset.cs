using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200035E RID: 862
	[Serializable]
	internal class VisualElementAsset : UxmlAsset, ISerializationCallbackReceiver
	{
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x00063F7C File Offset: 0x0006217C
		public int ruleIndex
		{
			get
			{
				return this.m_RuleIndex;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x00063F94 File Offset: 0x00062194
		public string[] classes
		{
			get
			{
				return this.m_Classes;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00063FAC File Offset: 0x000621AC
		public List<string> stylesheetPaths
		{
			get
			{
				List<string> list;
				if ((list = this.m_StylesheetPaths) == null)
				{
					list = (this.m_StylesheetPaths = new List<string>());
				}
				return list;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x00063FD6 File Offset: 0x000621D6
		public bool hasStylesheetPaths
		{
			get
			{
				return this.m_StylesheetPaths != null;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x00063FE4 File Offset: 0x000621E4
		public List<StyleSheet> stylesheets
		{
			get
			{
				List<StyleSheet> list;
				if ((list = this.m_Stylesheets) == null)
				{
					list = (this.m_Stylesheets = new List<StyleSheet>());
				}
				return list;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060017B4 RID: 6068 RVA: 0x0006400E File Offset: 0x0006220E
		public bool hasStylesheets
		{
			get
			{
				return this.m_Stylesheets != null;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x00064019 File Offset: 0x00062219
		internal bool skipClone
		{
			get
			{
				return this.m_SkipClone;
			}
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x00002F4A File Offset: 0x0000114A
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x00064024 File Offset: 0x00062224
		public void OnAfterDeserialize()
		{
			bool flag = !string.IsNullOrEmpty(this.m_Name) && !this.m_Properties.Contains("name");
			if (flag)
			{
				base.SetAttribute("name", this.m_Name);
			}
			bool flag2 = !string.IsNullOrEmpty(this.m_Text) && !this.m_Properties.Contains("text");
			if (flag2)
			{
				base.SetAttribute("text", this.m_Text);
			}
			bool flag3 = this.m_PickingMode != PickingMode.Position && !this.m_Properties.Contains("picking-mode") && !this.m_Properties.Contains("pickingMode");
			if (flag3)
			{
				base.SetAttribute("picking-mode", this.m_PickingMode.ToString());
			}
		}

		// Token: 0x04000B94 RID: 2964
		[SerializeField]
		private string m_Name;

		// Token: 0x04000B95 RID: 2965
		[SerializeField]
		private int m_RuleIndex;

		// Token: 0x04000B96 RID: 2966
		[SerializeField]
		private string m_Text;

		// Token: 0x04000B97 RID: 2967
		[SerializeField]
		private PickingMode m_PickingMode;

		// Token: 0x04000B98 RID: 2968
		[SerializeField]
		private string[] m_Classes;

		// Token: 0x04000B99 RID: 2969
		[SerializeField]
		private List<string> m_StylesheetPaths;

		// Token: 0x04000B9A RID: 2970
		[SerializeField]
		private List<StyleSheet> m_Stylesheets;

		// Token: 0x04000B9B RID: 2971
		[SerializeField]
		private bool m_SkipClone;
	}
}
