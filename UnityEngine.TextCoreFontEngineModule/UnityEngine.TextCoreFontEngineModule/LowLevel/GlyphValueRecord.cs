using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000010 RID: 16
	[UsedByNativeCode]
	[Serializable]
	public struct GlyphValueRecord : IEquatable<GlyphValueRecord>
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002C90 File Offset: 0x00000E90
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002CA8 File Offset: 0x00000EA8
		public float xPlacement
		{
			get
			{
				return this.m_XPlacement;
			}
			set
			{
				this.m_XPlacement = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002CB4 File Offset: 0x00000EB4
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002CCC File Offset: 0x00000ECC
		public float yPlacement
		{
			get
			{
				return this.m_YPlacement;
			}
			set
			{
				this.m_YPlacement = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public float xAdvance
		{
			get
			{
				return this.m_XAdvance;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public float yAdvance
		{
			get
			{
				return this.m_YAdvance;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002D08 File Offset: 0x00000F08
		public static GlyphValueRecord operator +(GlyphValueRecord a, GlyphValueRecord b)
		{
			GlyphValueRecord glyphValueRecord;
			glyphValueRecord.m_XPlacement = a.xPlacement + b.xPlacement;
			glyphValueRecord.m_YPlacement = a.yPlacement + b.yPlacement;
			glyphValueRecord.m_XAdvance = a.xAdvance + b.xAdvance;
			glyphValueRecord.m_YAdvance = a.yAdvance + b.yAdvance;
			return glyphValueRecord;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002D74 File Offset: 0x00000F74
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002D98 File Offset: 0x00000F98
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002DBC File Offset: 0x00000FBC
		public bool Equals(GlyphValueRecord other)
		{
			return base.Equals(other);
		}

		// Token: 0x04000071 RID: 113
		[NativeName("xPlacement")]
		[SerializeField]
		private float m_XPlacement;

		// Token: 0x04000072 RID: 114
		[NativeName("yPlacement")]
		[SerializeField]
		private float m_YPlacement;

		// Token: 0x04000073 RID: 115
		[SerializeField]
		[NativeName("xAdvance")]
		private float m_XAdvance;

		// Token: 0x04000074 RID: 116
		[SerializeField]
		[NativeName("yAdvance")]
		private float m_YAdvance;
	}
}
