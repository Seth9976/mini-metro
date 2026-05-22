using System;
using System.Collections.Generic;

// Token: 0x020000A1 RID: 161
public static class MiniJsonExtensions
{
	// Token: 0x060004B7 RID: 1207 RVA: 0x00014BE0 File Offset: 0x00012DE0
	public static string toJson(this Dictionary<string, object> obj)
	{
		return Json.Serialize(obj);
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x00014BE8 File Offset: 0x00012DE8
	public static List<object> listFromJson(this string json)
	{
		return (List<object>)Json.Deserialize(json);
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x00014BF5 File Offset: 0x00012DF5
	public static Dictionary<string, object> dictionaryFromJson(this string json)
	{
		return (Dictionary<string, object>)Json.Deserialize(json);
	}
}
