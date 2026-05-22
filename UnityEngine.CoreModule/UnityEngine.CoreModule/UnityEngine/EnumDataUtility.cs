using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
	// Token: 0x02000115 RID: 277
	internal static class EnumDataUtility
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x0000EC00 File Offset: 0x0000CE00
		public static EnumData GetCachedEnumData(Type enumType, EnumDataUtility.CachedType cachedType = EnumDataUtility.CachedType.IncludeObsoleteExceptErrors, Func<string, string> nicifyName = null)
		{
			EnumData enumData;
			bool flag = EnumDataUtility.s_EnumData.TryGetValue(new ValueTuple<EnumDataUtility.CachedType, Type>(cachedType, enumType), out enumData);
			EnumData enumData2;
			if (flag)
			{
				enumData2 = enumData;
			}
			else
			{
				enumData = new EnumData
				{
					underlyingType = Enum.GetUnderlyingType(enumType)
				};
				enumData.unsigned = enumData.underlyingType == typeof(byte) || enumData.underlyingType == typeof(ushort) || enumData.underlyingType == typeof(uint) || enumData.underlyingType == typeof(ulong);
				FieldInfo[] fields = enumType.GetFields(BindingFlags.Static | BindingFlags.Public);
				List<FieldInfo> list = new List<FieldInfo>();
				int num = fields.Length;
				for (int i = 0; i < num; i++)
				{
					bool flag2 = EnumDataUtility.CheckObsoleteAddition(fields[i], cachedType);
					if (flag2)
					{
						list.Add(fields[i]);
					}
				}
				bool flag3 = !list.Any<FieldInfo>();
				if (flag3)
				{
					string[] array = new string[] { "" };
					Enum[] array2 = new Enum[0];
					int[] array3 = new int[1];
					enumData.values = array2;
					enumData.flagValues = array3;
					enumData.displayNames = array;
					enumData.names = array;
					enumData.tooltip = array;
					enumData.flags = true;
					enumData.serializable = true;
					enumData2 = enumData;
				}
				else
				{
					try
					{
						string location = list.First<FieldInfo>().Module.Assembly.Location;
						bool flag4 = !string.IsNullOrEmpty(location);
						if (flag4)
						{
							list = list.OrderBy((FieldInfo f) => f.MetadataToken).ToList<FieldInfo>();
						}
					}
					catch
					{
					}
					enumData.displayNames = list.Select((FieldInfo f) => EnumDataUtility.EnumNameFromEnumField(f, nicifyName)).ToArray<string>();
					bool flag5 = enumData.displayNames.Distinct<string>().Count<string>() != enumData.displayNames.Length;
					if (flag5)
					{
						Debug.LogWarning("Enum " + enumType.Name + " has multiple entries with the same display name, this prevents selection in EnumPopup.");
					}
					enumData.tooltip = list.Select((FieldInfo f) => EnumDataUtility.EnumTooltipFromEnumField(f)).ToArray<string>();
					enumData.values = list.Select((FieldInfo f) => (Enum)f.GetValue(null)).ToArray<Enum>();
					int[] array4;
					if (!enumData.unsigned)
					{
						array4 = enumData.values.Select((Enum v) => (int)Convert.ToInt64(v)).ToArray<int>();
					}
					else
					{
						array4 = enumData.values.Select((Enum v) => (int)Convert.ToUInt64(v)).ToArray<int>();
					}
					enumData.flagValues = array4;
					enumData.names = new string[enumData.values.Length];
					for (int j = 0; j < list.Count; j++)
					{
						enumData.names[j] = list[j].Name;
					}
					bool flag6 = enumData.underlyingType == typeof(ushort);
					if (flag6)
					{
						int k = 0;
						int num2 = enumData.flagValues.Length;
						while (k < num2)
						{
							bool flag7 = (long)enumData.flagValues[k] == 65535L;
							if (flag7)
							{
								enumData.flagValues[k] = -1;
							}
							k++;
						}
					}
					else
					{
						bool flag8 = enumData.underlyingType == typeof(byte);
						if (flag8)
						{
							int l = 0;
							int num3 = enumData.flagValues.Length;
							while (l < num3)
							{
								bool flag9 = (long)enumData.flagValues[l] == 255L;
								if (flag9)
								{
									enumData.flagValues[l] = -1;
								}
								l++;
							}
						}
					}
					enumData.flags = enumType.IsDefined(typeof(FlagsAttribute), false);
					enumData.serializable = enumData.underlyingType != typeof(long) && enumData.underlyingType != typeof(ulong);
					EnumDataUtility.HandleInspectorOrderAttribute(enumType, ref enumData);
					EnumDataUtility.s_EnumData[new ValueTuple<EnumDataUtility.CachedType, Type>(cachedType, enumType)] = enumData;
					enumData2 = enumData;
				}
			}
			return enumData2;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0000F094 File Offset: 0x0000D294
		internal static void HandleInspectorOrderAttribute(Type enumType, ref EnumData enumData)
		{
			InspectorOrderAttribute inspectorOrderAttribute = Attribute.GetCustomAttribute(enumType, typeof(InspectorOrderAttribute)) as InspectorOrderAttribute;
			bool flag = inspectorOrderAttribute == null;
			if (!flag)
			{
				int num = enumData.displayNames.Length;
				int[] array = new int[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = i;
				}
				InspectorSort inspectorSort = inspectorOrderAttribute.m_inspectorSort;
				InspectorSort inspectorSort2 = inspectorSort;
				if (inspectorSort2 != InspectorSort.ByValue)
				{
					string[] array2 = new string[num];
					Array.Copy(enumData.displayNames, array2, num);
					Array.Sort<string, int>(array2, array, StringComparer.Ordinal);
				}
				else
				{
					int[] array3 = new int[num];
					Array.Copy(enumData.flagValues, array3, num);
					Array.Sort<int, int>(array3, array);
				}
				bool flag2 = inspectorOrderAttribute.m_sortDirection == InspectorSortDirection.Descending;
				if (flag2)
				{
					Array.Reverse<int>(array);
				}
				Enum[] array4 = new Enum[num];
				int[] array5 = new int[num];
				string[] array6 = new string[num];
				string[] array7 = new string[num];
				string[] array8 = new string[num];
				for (int j = 0; j < num; j++)
				{
					int num2 = array[j];
					array4[j] = enumData.values[num2];
					array5[j] = enumData.flagValues[num2];
					array6[j] = enumData.displayNames[num2];
					array7[j] = enumData.names[num2];
					array8[j] = enumData.tooltip[num2];
				}
				enumData.values = array4;
				enumData.flagValues = array5;
				enumData.displayNames = array6;
				enumData.names = array7;
				enumData.tooltip = array8;
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0000F218 File Offset: 0x0000D418
		private static bool CheckObsoleteAddition(FieldInfo field, EnumDataUtility.CachedType cachedType)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(ObsoleteAttribute), false);
			bool flag = customAttributes.Length != 0;
			bool flag3;
			if (flag)
			{
				bool flag2 = cachedType == EnumDataUtility.CachedType.ExcludeObsolete;
				if (flag2)
				{
					flag3 = false;
				}
				else
				{
					bool flag4 = cachedType == EnumDataUtility.CachedType.IncludeAllObsolete;
					flag3 = flag4 || !((ObsoleteAttribute)customAttributes.First<object>()).IsError;
				}
			}
			else
			{
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0000F278 File Offset: 0x0000D478
		private static string EnumTooltipFromEnumField(FieldInfo field)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(TooltipAttribute), false);
			bool flag = customAttributes.Length != 0;
			string text;
			if (flag)
			{
				text = ((TooltipAttribute)customAttributes.First<object>()).tooltip;
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		private static string EnumNameFromEnumField(FieldInfo field, Func<string, string> nicifyName)
		{
			EnumDataUtility.<>c__DisplayClass8_0 CS$<>8__locals1;
			CS$<>8__locals1.nicifyName = nicifyName;
			CS$<>8__locals1.field = field;
			object[] customAttributes = CS$<>8__locals1.field.GetCustomAttributes(typeof(InspectorNameAttribute), false);
			bool flag = customAttributes.Length != 0;
			string text;
			if (flag)
			{
				text = ((InspectorNameAttribute)customAttributes.First<object>()).displayName;
			}
			else
			{
				bool flag2 = CS$<>8__locals1.field.IsDefined(typeof(ObsoleteAttribute), false);
				if (flag2)
				{
					text = EnumDataUtility.<EnumNameFromEnumField>g__NicifyName|8_0(ref CS$<>8__locals1) + " (Obsolete)";
				}
				else
				{
					text = EnumDataUtility.<EnumNameFromEnumField>g__NicifyName|8_0(ref CS$<>8__locals1);
				}
			}
			return text;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0000F35C File Offset: 0x0000D55C
		[CompilerGenerated]
		internal static string <EnumNameFromEnumField>g__NicifyName|8_0(ref EnumDataUtility.<>c__DisplayClass8_0 A_0)
		{
			return (A_0.nicifyName == null) ? A_0.field.Name : A_0.nicifyName(A_0.field.Name);
		}

		// Token: 0x040004B8 RID: 1208
		private static readonly Dictionary<ValueTuple<EnumDataUtility.CachedType, Type>, EnumData> s_EnumData = new Dictionary<ValueTuple<EnumDataUtility.CachedType, Type>, EnumData>();

		// Token: 0x02000116 RID: 278
		public enum CachedType
		{
			// Token: 0x040004BA RID: 1210
			ExcludeObsolete,
			// Token: 0x040004BB RID: 1211
			IncludeObsoleteExceptErrors,
			// Token: 0x040004BC RID: 1212
			IncludeAllObsolete
		}
	}
}
