using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace PlayFab.Json
{
	// Token: 0x02000044 RID: 68
	[GeneratedCode("reflection-utils", "1.0.0")]
	internal class ReflectionUtils
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x00012C2E File Offset: 0x00010E2E
		public static Type GetTypeInfo(Type type)
		{
			return type;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000154FB File Offset: 0x000136FB
		public static Attribute GetAttribute(MemberInfo info, Type type)
		{
			if (info == null || type == null || !Attribute.IsDefined(info, type))
			{
				return null;
			}
			return Attribute.GetCustomAttribute(info, type);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00015524 File Offset: 0x00013724
		public static Type GetGenericListElementType(Type type)
		{
			if (type == typeof(object))
			{
				return type;
			}
			foreach (Type type2 in ((IEnumerable<Type>)type.GetInterfaces()))
			{
				if (ReflectionUtils.IsTypeGeneric(type2) && type2.GetGenericTypeDefinition() == typeof(IList<>))
				{
					return ReflectionUtils.GetGenericTypeArguments(type2)[0];
				}
			}
			return ReflectionUtils.GetGenericTypeArguments(type)[0];
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000155B4 File Offset: 0x000137B4
		public static Attribute GetAttribute(Type objectType, Type attributeType)
		{
			if (objectType == null || attributeType == null || !Attribute.IsDefined(objectType, attributeType))
			{
				return null;
			}
			return Attribute.GetCustomAttribute(objectType, attributeType);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000155DA File Offset: 0x000137DA
		public static Type[] GetGenericTypeArguments(Type type)
		{
			return type.GetGenericArguments();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000155E2 File Offset: 0x000137E2
		public static bool IsTypeGeneric(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000155F0 File Offset: 0x000137F0
		public static bool IsTypeGenericeCollectionInterface(Type type)
		{
			if (!ReflectionUtils.IsTypeGeneric(type))
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00015644 File Offset: 0x00013844
		public static bool IsAssignableFrom(Type type1, Type type2)
		{
			return ReflectionUtils.GetTypeInfo(type1).IsAssignableFrom(ReflectionUtils.GetTypeInfo(type2));
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00015658 File Offset: 0x00013858
		public static bool IsTypeDictionary(Type type)
		{
			if (typeof(IDictionary).IsAssignableFrom(type))
			{
				return true;
			}
			if (!ReflectionUtils.GetTypeInfo(type).IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IDictionary<, >) || genericTypeDefinition == typeof(Dictionary<, >);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x000156B3 File Offset: 0x000138B3
		public static bool IsNullableType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000156D9 File Offset: 0x000138D9
		public static object ToNullableType(object obj, Type nullableType)
		{
			if (obj != null)
			{
				return Convert.ChangeType(obj, Nullable.GetUnderlyingType(nullableType), CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000156F1 File Offset: 0x000138F1
		public static bool IsValueType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsValueType;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x000156FE File Offset: 0x000138FE
		public static IEnumerable<ConstructorInfo> GetConstructors(Type type)
		{
			return type.GetConstructors();
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00015708 File Offset: 0x00013908
		public static ConstructorInfo GetConstructorInfo(Type type, params Type[] argsType)
		{
			foreach (ConstructorInfo constructorInfo in ReflectionUtils.GetConstructors(type))
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				if (argsType.Length == parameters.Length)
				{
					int num = 0;
					bool flag = true;
					ParameterInfo[] parameters2 = constructorInfo.GetParameters();
					for (int i = 0; i < parameters2.Length; i++)
					{
						if (parameters2[i].ParameterType != argsType[num])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return constructorInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x000157A4 File Offset: 0x000139A4
		public static IEnumerable<PropertyInfo> GetProperties(Type type)
		{
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000157AE File Offset: 0x000139AE
		public static IEnumerable<FieldInfo> GetFields(Type type)
		{
			return type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000157B8 File Offset: 0x000139B8
		public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetGetMethod(true);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000157C1 File Offset: 0x000139C1
		public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetSetMethod(true);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000157CA File Offset: 0x000139CA
		public static ReflectionUtils.ConstructorDelegate GetContructor(ConstructorInfo constructorInfo)
		{
			return ReflectionUtils.GetConstructorByReflection(constructorInfo);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000157D2 File Offset: 0x000139D2
		public static ReflectionUtils.ConstructorDelegate GetContructor(Type type, params Type[] argsType)
		{
			return ReflectionUtils.GetConstructorByReflection(type, argsType);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000157DB File Offset: 0x000139DB
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo)
		{
			return (object[] args) => constructorInfo.Invoke(args);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x000157F4 File Offset: 0x000139F4
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(Type type, params Type[] argsType)
		{
			ConstructorInfo constructorInfo = ReflectionUtils.GetConstructorInfo(type, argsType);
			if (!(constructorInfo == null))
			{
				return ReflectionUtils.GetConstructorByReflection(constructorInfo);
			}
			return null;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0001581A File Offset: 0x00013A1A
		public static ReflectionUtils.GetDelegate GetGetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(propertyInfo);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00015822 File Offset: 0x00013A22
		public static ReflectionUtils.GetDelegate GetGetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(fieldInfo);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001582A File Offset: 0x00013A2A
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetGetterMethodInfo(propertyInfo);
			return (object source) => methodInfo.Invoke(source, ReflectionUtils.EmptyObjects);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00015848 File Offset: 0x00013A48
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo)
		{
			return (object source) => fieldInfo.GetValue(source);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00015861 File Offset: 0x00013A61
		public static ReflectionUtils.SetDelegate GetSetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(propertyInfo);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00015869 File Offset: 0x00013A69
		public static ReflectionUtils.SetDelegate GetSetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(fieldInfo);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00015871 File Offset: 0x00013A71
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetSetterMethodInfo(propertyInfo);
			return delegate(object source, object value)
			{
				if (ReflectionUtils._1ObjArray == null)
				{
					ReflectionUtils._1ObjArray = new object[1];
				}
				ReflectionUtils._1ObjArray[0] = value;
				methodInfo.Invoke(source, ReflectionUtils._1ObjArray);
			};
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001588F File Offset: 0x00013A8F
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo)
		{
			return delegate(object source, object value)
			{
				fieldInfo.SetValue(source, value);
			};
		}

		// Token: 0x0400036B RID: 875
		private static readonly object[] EmptyObjects = new object[0];

		// Token: 0x0400036C RID: 876
		[ThreadStatic]
		private static object[] _1ObjArray;

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000417 RID: 1047
		public delegate object GetDelegate(object source);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x0600041B RID: 1051
		public delegate void SetDelegate(object source, object value);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x0600041F RID: 1055
		public delegate object ConstructorDelegate(params object[] args);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x06000423 RID: 1059
		public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey key);

		// Token: 0x02000049 RID: 73
		public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
		{
			// Token: 0x06000426 RID: 1062 RVA: 0x000158B5 File Offset: 0x00013AB5
			public ThreadSafeDictionary(ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory)
			{
				this._valueFactory = valueFactory;
			}

			// Token: 0x06000427 RID: 1063 RVA: 0x000158D0 File Offset: 0x00013AD0
			private TValue Get(TKey key)
			{
				if (this._dictionary == null)
				{
					return this.AddValue(key);
				}
				TValue tvalue;
				if (!this._dictionary.TryGetValue(key, out tvalue))
				{
					return this.AddValue(key);
				}
				return tvalue;
			}

			// Token: 0x06000428 RID: 1064 RVA: 0x00015908 File Offset: 0x00013B08
			private TValue AddValue(TKey key)
			{
				TValue tvalue = this._valueFactory(key);
				object @lock = this._lock;
				lock (@lock)
				{
					if (this._dictionary == null)
					{
						this._dictionary = new Dictionary<TKey, TValue>();
						this._dictionary[key] = tvalue;
					}
					else
					{
						TValue tvalue2;
						if (this._dictionary.TryGetValue(key, out tvalue2))
						{
							return tvalue2;
						}
						Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(this._dictionary);
						dictionary[key] = tvalue;
						this._dictionary = dictionary;
					}
				}
				return tvalue;
			}

			// Token: 0x06000429 RID: 1065 RVA: 0x000159A8 File Offset: 0x00013BA8
			public void Add(TKey key, TValue value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600042A RID: 1066 RVA: 0x000159AF File Offset: 0x00013BAF
			public bool ContainsKey(TKey key)
			{
				return this._dictionary.ContainsKey(key);
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600042B RID: 1067 RVA: 0x000159BD File Offset: 0x00013BBD
			public ICollection<TKey> Keys
			{
				get
				{
					return this._dictionary.Keys;
				}
			}

			// Token: 0x0600042C RID: 1068 RVA: 0x000159A8 File Offset: 0x00013BA8
			public bool Remove(TKey key)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600042D RID: 1069 RVA: 0x000159CA File Offset: 0x00013BCA
			public bool TryGetValue(TKey key, out TValue value)
			{
				value = this[key];
				return true;
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600042E RID: 1070 RVA: 0x000159DA File Offset: 0x00013BDA
			public ICollection<TValue> Values
			{
				get
				{
					return this._dictionary.Values;
				}
			}

			// Token: 0x17000026 RID: 38
			public TValue this[TKey key]
			{
				get
				{
					return this.Get(key);
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x06000431 RID: 1073 RVA: 0x000159A8 File Offset: 0x00013BA8
			public void Add(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000432 RID: 1074 RVA: 0x000159A8 File Offset: 0x00013BA8
			public void Clear()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000433 RID: 1075 RVA: 0x000159A8 File Offset: 0x00013BA8
			public bool Contains(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x000159A8 File Offset: 0x00013BA8
			public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
				throw new NotImplementedException();
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x06000435 RID: 1077 RVA: 0x000159F0 File Offset: 0x00013BF0
			public int Count
			{
				get
				{
					return this._dictionary.Count;
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000436 RID: 1078 RVA: 0x000159A8 File Offset: 0x00013BA8
			public bool IsReadOnly
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x06000437 RID: 1079 RVA: 0x000159A8 File Offset: 0x00013BA8
			public bool Remove(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000438 RID: 1080 RVA: 0x000159FD File Offset: 0x00013BFD
			public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x06000439 RID: 1081 RVA: 0x000159FD File Offset: 0x00013BFD
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x0400036D RID: 877
			private readonly object _lock = new object();

			// Token: 0x0400036E RID: 878
			private readonly ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;

			// Token: 0x0400036F RID: 879
			private Dictionary<TKey, TValue> _dictionary;
		}
	}
}
