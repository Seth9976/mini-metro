using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000018 RID: 24
	[UsedByNativeCode]
	[Serializable]
	internal struct LigatureSubstitutionRecord
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000305C File Offset: 0x0000125C
		public uint[] componentGlyphIDs
		{
			get
			{
				return this.m_ComponentGlyphIDs;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003074 File Offset: 0x00001274
		public uint ligatureGlyphID
		{
			get
			{
				return this.m_LigatureGlyphID;
			}
		}

		// Token: 0x04000088 RID: 136
		[SerializeField]
		[NativeName("componentGlyphs")]
		private uint[] m_ComponentGlyphIDs;

		// Token: 0x04000089 RID: 137
		[SerializeField]
		[NativeName("ligatureGlyph")]
		private uint m_LigatureGlyphID;
	}
}
