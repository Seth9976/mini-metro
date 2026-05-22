using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;

namespace Unity.Cloud.UserReporting.Plugin.SimpleJson
{
	// Token: 0x02000369 RID: 873
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("simple-json", "1.0.0")]
	public class JsonArray : List<object>
	{
		// Token: 0x06002408 RID: 9224 RVA: 0x000E1031 File Offset: 0x000DF231
		public JsonArray()
		{
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x000E1039 File Offset: 0x000DF239
		public JsonArray(int capacity)
			: base(capacity)
		{
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x000E1042 File Offset: 0x000DF242
		public override string ToString()
		{
			return SimpleJson.SerializeObject(this) ?? string.Empty;
		}
	}
}
