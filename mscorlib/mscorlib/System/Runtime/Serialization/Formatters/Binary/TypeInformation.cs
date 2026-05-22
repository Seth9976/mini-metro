using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000507 RID: 1287
	internal sealed class TypeInformation
	{
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060028B0 RID: 10416 RVA: 0x000A1E9A File Offset: 0x000A009A
		internal string FullTypeName
		{
			get
			{
				return this.fullTypeName;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x000A1EA2 File Offset: 0x000A00A2
		internal string AssemblyString
		{
			get
			{
				return this.assemblyString;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x000A1EAA File Offset: 0x000A00AA
		internal bool HasTypeForwardedFrom
		{
			get
			{
				return this.hasTypeForwardedFrom;
			}
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000A1EB2 File Offset: 0x000A00B2
		internal TypeInformation(string fullTypeName, string assemblyString, bool hasTypeForwardedFrom)
		{
			this.fullTypeName = fullTypeName;
			this.assemblyString = assemblyString;
			this.hasTypeForwardedFrom = hasTypeForwardedFrom;
		}

		// Token: 0x04001515 RID: 5397
		private string fullTypeName;

		// Token: 0x04001516 RID: 5398
		private string assemblyString;

		// Token: 0x04001517 RID: 5399
		private bool hasTypeForwardedFrom;
	}
}
