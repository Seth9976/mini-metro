using System;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000011 RID: 17
	[UsedByNativeCode]
	[Serializable]
	public struct GlyphAdjustmentRecord : IEquatable<GlyphAdjustmentRecord>
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002DE4 File Offset: 0x00000FE4
		public uint glyphIndex
		{
			get
			{
				return this.m_GlyphIndex;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002DFC File Offset: 0x00000FFC
		public GlyphValueRecord glyphValueRecord
		{
			get
			{
				return this.m_GlyphValueRecord;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002E14 File Offset: 0x00001014
		[ExcludeFromDocs]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002E38 File Offset: 0x00001038
		[ExcludeFromDocs]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002E5C File Offset: 0x0000105C
		[ExcludeFromDocs]
		public bool Equals(GlyphAdjustmentRecord other)
		{
			return base.Equals(other);
		}

		// Token: 0x04000075 RID: 117
		[NativeName("glyphIndex")]
		[SerializeField]
		private uint m_GlyphIndex;

		// Token: 0x04000076 RID: 118
		[NativeName("glyphValueRecord")]
		[SerializeField]
		private GlyphValueRecord m_GlyphValueRecord;
	}
}
