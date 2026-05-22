using System;
using System.Reflection;
using UnityEngine;

namespace Unity.Properties
{
	// Token: 0x02000025 RID: 37
	public static class TypeTraits<T>
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002922 File Offset: 0x00000B22
		public static bool IsValueType { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002929 File Offset: 0x00000B29
		public static bool IsPrimitive { get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002930 File Offset: 0x00000B30
		public static bool IsInterface { get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002937 File Offset: 0x00000B37
		public static bool IsAbstract { get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000293E File Offset: 0x00000B3E
		public static bool IsArray { get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002945 File Offset: 0x00000B45
		public static bool IsEnum { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000294C File Offset: 0x00000B4C
		public static bool IsNullable { get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002953 File Offset: 0x00000B53
		public static bool IsObject { get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000295A File Offset: 0x00000B5A
		public static bool IsString { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002961 File Offset: 0x00000B61
		public static bool IsContainer { get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00002968 File Offset: 0x00000B68
		public static bool CanBeNull { get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000296F File Offset: 0x00000B6F
		public static bool IsAbstractOrInterface { get; }

		// Token: 0x06000065 RID: 101 RVA: 0x00002978 File Offset: 0x00000B78
		static TypeTraits()
		{
			Type typeFromHandle = typeof(T);
			TypeTraits<T>.IsValueType = typeFromHandle.IsValueType;
			TypeTraits<T>.IsPrimitive = typeFromHandle.IsPrimitive;
			TypeTraits<T>.IsInterface = typeFromHandle.IsInterface;
			TypeTraits<T>.IsAbstract = typeFromHandle.IsAbstract;
			TypeTraits<T>.IsArray = typeFromHandle.IsArray;
			TypeTraits<T>.IsEnum = typeFromHandle.IsEnum;
			TypeTraits<T>.<IsEnumFlags>k__BackingField = TypeTraits<T>.IsEnum && typeFromHandle.GetCustomAttribute<FlagsAttribute>() != null;
			TypeTraits<T>.IsNullable = Nullable.GetUnderlyingType(typeof(T)) != null;
			TypeTraits<T>.<IsMultidimensionalArray>k__BackingField = TypeTraits<T>.IsArray && typeof(T).GetArrayRank() != 1;
			TypeTraits<T>.IsObject = typeFromHandle == typeof(object);
			TypeTraits<T>.IsString = typeFromHandle == typeof(string);
			TypeTraits<T>.IsContainer = TypeTraits.IsContainer(typeFromHandle);
			TypeTraits<T>.CanBeNull = !TypeTraits<T>.IsValueType;
			TypeTraits<T>.<IsPrimitiveOrString>k__BackingField = TypeTraits<T>.IsPrimitive || TypeTraits<T>.IsString;
			TypeTraits<T>.IsAbstractOrInterface = TypeTraits<T>.IsAbstract || TypeTraits<T>.IsInterface;
			TypeTraits<T>.CanBeNull |= TypeTraits<T>.IsNullable;
			TypeTraits<T>.<IsLazyLoadReference>k__BackingField = typeFromHandle.IsGenericType && typeFromHandle.GetGenericTypeDefinition() == typeof(LazyLoadReference<>);
			TypeTraits<T>.<IsUnityObject>k__BackingField = typeof(global::UnityEngine.Object).IsAssignableFrom(typeFromHandle);
		}
	}
}
