using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000258 RID: 600
	[UsedByNativeCode]
	public struct VertexAttributeDescriptor : IEquatable<VertexAttributeDescriptor>
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x000149BB File Offset: 0x00012BBB
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x000149C3 File Offset: 0x00012BC3
		public VertexAttribute attribute { readonly get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x000149CC File Offset: 0x00012BCC
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x000149D4 File Offset: 0x00012BD4
		public VertexAttributeFormat format { readonly get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x000149DD File Offset: 0x00012BDD
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x000149E5 File Offset: 0x00012BE5
		public int dimension { readonly get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x000149EE File Offset: 0x00012BEE
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x000149F6 File Offset: 0x00012BF6
		public int stream { readonly get; set; }

		// Token: 0x060008D6 RID: 2262 RVA: 0x000149FF File Offset: 0x00012BFF
		public VertexAttributeDescriptor(VertexAttribute attribute = VertexAttribute.Position, VertexAttributeFormat format = VertexAttributeFormat.Float32, int dimension = 3, int stream = 0)
		{
			this.attribute = attribute;
			this.format = format;
			this.dimension = dimension;
			this.stream = stream;
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00014A24 File Offset: 0x00012C24
		public override string ToString()
		{
			return string.Format("(attr={0} fmt={1} dim={2} stream={3})", new object[] { this.attribute, this.format, this.dimension, this.stream });
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00014A80 File Offset: 0x00012C80
		public override int GetHashCode()
		{
			int num = 17;
			num = (int)(num * 23 + this.attribute);
			num = (int)(num * 23 + this.format);
			num = num * 23 + this.dimension;
			return num * 23 + this.stream;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00014AC8 File Offset: 0x00012CC8
		public override bool Equals(object other)
		{
			bool flag = !(other is VertexAttributeDescriptor);
			return !flag && this.Equals((VertexAttributeDescriptor)other);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00014AFC File Offset: 0x00012CFC
		public bool Equals(VertexAttributeDescriptor other)
		{
			return this.attribute == other.attribute && this.format == other.format && this.dimension == other.dimension && this.stream == other.stream;
		}
	}
}
