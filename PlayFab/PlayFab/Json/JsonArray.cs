using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;

namespace PlayFab.Json
{
	// Token: 0x0200003E RID: 62
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("simple-json", "1.0.0")]
	public class JsonArray : List<object>
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x00013830 File Offset: 0x00011A30
		public JsonArray()
		{
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00013838 File Offset: 0x00011A38
		public JsonArray(int capacity)
			: base(capacity)
		{
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00013841 File Offset: 0x00011A41
		public override string ToString()
		{
			return PlayFabSimpleJson.SerializeObject(this, null) ?? string.Empty;
		}
	}
}
