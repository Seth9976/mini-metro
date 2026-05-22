using System;
using System.Collections.Generic;

// Token: 0x020000A4 RID: 164
public abstract class AGATMonoFilter : AGATFilter
{
	// Token: 0x060004CD RID: 1229
	public abstract void ProcessChunk(float[] data, int fromIndex, int length, int stride);

	// Token: 0x060004CE RID: 1230
	public abstract AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels) where T : AGATMonoFilter;

	// Token: 0x060004CF RID: 1231 RVA: 0x00014E5B File Offset: 0x0001305B
	protected static void RegisterMonoFilter(string filterName, Type filterType)
	{
		AGATMonoFilter.__filterTypesForNames.Add(filterName, filterType);
		AGATMonoFilter.__filterNamesForTypes.Add(filterType, filterName);
		if (AGATMonoFilter.__allFilterNames != null)
		{
			AGATMonoFilter.__allFilterNames = null;
		}
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x00014E82 File Offset: 0x00013082
	public static string FilterNameForType(Type t)
	{
		if (!AGATMonoFilter.__filterNamesForTypes.ContainsKey(t))
		{
			return null;
		}
		return AGATMonoFilter.__filterNamesForTypes[t];
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x00014E9E File Offset: 0x0001309E
	public static Type FilterTyperForName(string filterName)
	{
		if (!AGATMonoFilter.__filterTypesForNames.ContainsKey(filterName))
		{
			return null;
		}
		return AGATMonoFilter.__filterTypesForNames[filterName];
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x00014EBA File Offset: 0x000130BA
	public static string[] GetAllFilterNames()
	{
		if (AGATMonoFilter.__allFilterNames == null)
		{
			AGATMonoFilter.__allFilterNames = new string[AGATMonoFilter.__filterTypesForNames.Count];
			AGATMonoFilter.__filterTypesForNames.Keys.CopyTo(AGATMonoFilter.__allFilterNames, 0);
		}
		return AGATMonoFilter.__allFilterNames;
	}

	// Token: 0x040002B5 RID: 693
	private static Dictionary<string, Type> __filterTypesForNames = new Dictionary<string, Type>();

	// Token: 0x040002B6 RID: 694
	private static Dictionary<Type, string> __filterNamesForTypes = new Dictionary<Type, string>();

	// Token: 0x040002B7 RID: 695
	private static string[] __allFilterNames;
}
