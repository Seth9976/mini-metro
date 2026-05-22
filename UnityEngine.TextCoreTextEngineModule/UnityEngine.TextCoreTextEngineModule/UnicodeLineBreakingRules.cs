using System;
using System.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class UnicodeLineBreakingRules
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00021BC6 File Offset: 0x0001FDC6
		public TextAsset leadingCharacters
		{
			get
			{
				return this.m_LeadingCharacters;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00021BCE File Offset: 0x0001FDCE
		public TextAsset followingCharacters
		{
			get
			{
				return this.m_FollowingCharacters;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00021BD8 File Offset: 0x0001FDD8
		internal HashSet<uint> leadingCharactersLookup
		{
			get
			{
				bool flag = this.m_LeadingCharactersLookup == null;
				if (flag)
				{
					this.LoadLineBreakingRules(this.leadingCharacters, this.followingCharacters);
				}
				return this.m_LeadingCharactersLookup;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00021C10 File Offset: 0x0001FE10
		internal HashSet<uint> followingCharactersLookup
		{
			get
			{
				bool flag = this.m_LeadingCharactersLookup == null;
				if (flag)
				{
					this.LoadLineBreakingRules(this.leadingCharacters, this.followingCharacters);
				}
				return this.m_FollowingCharactersLookup;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00021C48 File Offset: 0x0001FE48
		public bool useModernHangulLineBreakingRules
		{
			get
			{
				return this.m_UseModernHangulLineBreakingRules;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00021C50 File Offset: 0x0001FE50
		internal void LoadLineBreakingRules()
		{
			bool flag = this.m_LeadingCharactersLookup == null;
			if (flag)
			{
				bool flag2 = this.m_LeadingCharacters == null;
				if (flag2)
				{
					this.m_LeadingCharacters = Resources.Load<TextAsset>("LineBreaking Leading Characters");
				}
				this.m_LeadingCharactersLookup = ((this.m_LeadingCharacters != null) ? UnicodeLineBreakingRules.GetCharacters(this.m_LeadingCharacters) : new HashSet<uint>());
				bool flag3 = this.m_FollowingCharacters == null;
				if (flag3)
				{
					this.m_FollowingCharacters = Resources.Load<TextAsset>("LineBreaking Following Characters");
				}
				this.m_FollowingCharactersLookup = ((this.m_FollowingCharacters != null) ? UnicodeLineBreakingRules.GetCharacters(this.m_FollowingCharacters) : new HashSet<uint>());
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00021CFC File Offset: 0x0001FEFC
		internal void LoadLineBreakingRules(TextAsset leadingRules, TextAsset followingRules)
		{
			bool flag = this.m_LeadingCharactersLookup == null;
			if (flag)
			{
				bool flag2 = leadingRules == null;
				if (flag2)
				{
					leadingRules = Resources.Load<TextAsset>("LineBreaking Leading Characters");
				}
				this.m_LeadingCharactersLookup = ((leadingRules != null) ? UnicodeLineBreakingRules.GetCharacters(leadingRules) : new HashSet<uint>());
				bool flag3 = followingRules == null;
				if (flag3)
				{
					followingRules = Resources.Load<TextAsset>("LineBreaking Following Characters");
				}
				this.m_FollowingCharactersLookup = ((followingRules != null) ? UnicodeLineBreakingRules.GetCharacters(followingRules) : new HashSet<uint>());
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00021D80 File Offset: 0x0001FF80
		private static HashSet<uint> GetCharacters(TextAsset file)
		{
			HashSet<uint> hashSet = new HashSet<uint>();
			string text = file.text;
			for (int i = 0; i < text.Length; i++)
			{
				hashSet.Add((uint)text[i]);
			}
			return hashSet;
		}

		// Token: 0x04000397 RID: 919
		[SerializeField]
		private TextAsset m_UnicodeLineBreakingRules;

		// Token: 0x04000398 RID: 920
		[SerializeField]
		private TextAsset m_LeadingCharacters;

		// Token: 0x04000399 RID: 921
		[SerializeField]
		private TextAsset m_FollowingCharacters;

		// Token: 0x0400039A RID: 922
		[SerializeField]
		private bool m_UseModernHangulLineBreakingRules;

		// Token: 0x0400039B RID: 923
		private HashSet<uint> m_LeadingCharactersLookup;

		// Token: 0x0400039C RID: 924
		private HashSet<uint> m_FollowingCharactersLookup;
	}
}
