using System;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E6 RID: 742
	public struct StylePropertyName : IEquatable<StylePropertyName>
	{
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x0005AD02 File Offset: 0x00058F02
		internal readonly StylePropertyId id { get; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x0005AD0A File Offset: 0x00058F0A
		private readonly string name { get; }

		// Token: 0x0600150C RID: 5388 RVA: 0x0005AD14 File Offset: 0x00058F14
		internal static StylePropertyId StylePropertyIdFromString(string name)
		{
			StylePropertyId stylePropertyId;
			bool flag = StylePropertyUtil.s_NameToId.TryGetValue(name, out stylePropertyId);
			StylePropertyId stylePropertyId2;
			if (flag)
			{
				stylePropertyId2 = stylePropertyId;
			}
			else
			{
				stylePropertyId2 = StylePropertyId.Unknown;
			}
			return stylePropertyId2;
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0005AD40 File Offset: 0x00058F40
		internal StylePropertyName(StylePropertyId stylePropertyId)
		{
			this.id = stylePropertyId;
			this.name = null;
			string text;
			bool flag = StylePropertyUtil.s_IdToName.TryGetValue(stylePropertyId, out text);
			if (flag)
			{
				this.name = text;
			}
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0005AD78 File Offset: 0x00058F78
		public StylePropertyName(string name)
		{
			this.id = StylePropertyName.StylePropertyIdFromString(name);
			this.name = null;
			bool flag = this.id > StylePropertyId.Unknown;
			if (flag)
			{
				this.name = name;
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0005ADB0 File Offset: 0x00058FB0
		public static bool operator ==(StylePropertyName lhs, StylePropertyName rhs)
		{
			return lhs.id == rhs.id;
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0005ADD4 File Offset: 0x00058FD4
		public static bool operator !=(StylePropertyName lhs, StylePropertyName rhs)
		{
			return lhs.id != rhs.id;
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0005ADFC File Offset: 0x00058FFC
		public static implicit operator StylePropertyName(string name)
		{
			return new StylePropertyName(name);
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x0005AE14 File Offset: 0x00059014
		public override int GetHashCode()
		{
			return (int)this.id;
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0005AE2C File Offset: 0x0005902C
		public override bool Equals(object other)
		{
			return other is StylePropertyName && this.Equals((StylePropertyName)other);
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0005AE58 File Offset: 0x00059058
		public bool Equals(StylePropertyName other)
		{
			return this == other;
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0005AE78 File Offset: 0x00059078
		public override string ToString()
		{
			return this.name;
		}
	}
}
