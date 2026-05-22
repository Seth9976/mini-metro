using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Unity.Cloud.UserReporting.Plugin.SimpleJson.Reflection
{
	// Token: 0x0200036E RID: 878
	[GeneratedCode("reflection-utils", "1.0.0")]
	internal class ReflectionUtils
	{
		// Token: 0x0600244B RID: 9291 RVA: 0x000E2B47 File Offset: 0x000E0D47
		public static Type GetTypeInfo(Type type)
		{
			return type;
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x000E2B4A File Offset: 0x000E0D4A
		public static global::System.Attribute GetAttribute(MemberInfo info, Type type)
		{
			if (info == null || type == null || !global::System.Attribute.IsDefined(info, type))
			{
				return null;
			}
			return global::System.Attribute.GetCustomAttribute(info, type);
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x000E2B70 File Offset: 0x000E0D70
		public static Type GetGenericListElementType(Type type)
		{
			foreach (Type type2 in ((IEnumerable<Type>)type.GetInterfaces()))
			{
				if (ReflectionUtils.IsTypeGeneric(type2) && type2.GetGenericTypeDefinition() == typeof(IList<>))
				{
					return ReflectionUtils.GetGenericTypeArguments(type2)[0];
				}
			}
			return ReflectionUtils.GetGenericTypeArguments(type)[0];
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x000E2BEC File Offset: 0x000E0DEC
		public static global::System.Attribute GetAttribute(Type objectType, Type attributeType)
		{
			if (objectType == null || attributeType == null || !global::System.Attribute.IsDefined(objectType, attributeType))
			{
				return null;
			}
			return global::System.Attribute.GetCustomAttribute(objectType, attributeType);
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x000E2C12 File Offset: 0x000E0E12
		public static Type[] GetGenericTypeArguments(Type type)
		{
			return type.GetGenericArguments();
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x000E2C1A File Offset: 0x000E0E1A
		public static bool IsTypeGeneric(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType;
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x000E2C28 File Offset: 0x000E0E28
		public static bool IsTypeGenericeCollectionInterface(Type type)
		{
			if (!ReflectionUtils.IsTypeGeneric(type))
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x000E2C7C File Offset: 0x000E0E7C
		public static bool IsAssignableFrom(Type type1, Type type2)
		{
			return ReflectionUtils.GetTypeInfo(type1).IsAssignableFrom(ReflectionUtils.GetTypeInfo(type2));
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x000E2C8F File Offset: 0x000E0E8F
		public static bool IsTypeDictionary(Type type)
		{
			return typeof(IDictionary).IsAssignableFrom(type) || (ReflectionUtils.GetTypeInfo(type).IsGenericType && type.GetGenericTypeDefinition() == typeof(IDictionary<, >));
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x000E2CC9 File Offset: 0x000E0EC9
		public static bool IsNullableType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x000E2CEF File Offset: 0x000E0EEF
		public static object ToNullableType(object obj, Type nullableType)
		{
			if (obj != null)
			{
				return Convert.ChangeType(obj, Nullable.GetUnderlyingType(nullableType), CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x000E2D07 File Offset: 0x000E0F07
		public static bool IsValueType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsValueType;
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x000E2D14 File Offset: 0x000E0F14
		public static IEnumerable<ConstructorInfo> GetConstructors(Type type)
		{
			return type.GetConstructors();
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x000E2D1C File Offset: 0x000E0F1C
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

		// Token: 0x06002459 RID: 9305 RVA: 0x000E2DB8 File Offset: 0x000E0FB8
		public static IEnumerable<PropertyInfo> GetProperties(Type type)
		{
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000E2DC2 File Offset: 0x000E0FC2
		public static IEnumerable<FieldInfo> GetFields(Type type)
		{
			return type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x000E2DCC File Offset: 0x000E0FCC
		public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetGetMethod(true);
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000E2DD5 File Offset: 0x000E0FD5
		public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetSetMethod(true);
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000E2DDE File Offset: 0x000E0FDE
		public static ReflectionUtils.ConstructorDelegate GetContructor(ConstructorInfo constructorInfo)
		{
			return ReflectionUtils.GetConstructorByReflection(constructorInfo);
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x000E2DE6 File Offset: 0x000E0FE6
		public static ReflectionUtils.ConstructorDelegate GetContructor(Type type, params Type[] argsType)
		{
			return ReflectionUtils.GetConstructorByReflection(type, argsType);
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000E2DEF File Offset: 0x000E0FEF
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo)
		{
			return (object[] args) => constructorInfo.Invoke(args);
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x000E2E08 File Offset: 0x000E1008
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(Type type, params Type[] argsType)
		{
			ConstructorInfo constructorInfo = ReflectionUtils.GetConstructorInfo(type, argsType);
			if (!(constructorInfo == null))
			{
				return ReflectionUtils.GetConstructorByReflection(constructorInfo);
			}
			return null;
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000E2E2E File Offset: 0x000E102E
		public static ReflectionUtils.GetDelegate GetGetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(propertyInfo);
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x000E2E36 File Offset: 0x000E1036
		public static ReflectionUtils.GetDelegate GetGetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(fieldInfo);
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x000E2E3E File Offset: 0x000E103E
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetGetterMethodInfo(propertyInfo);
			return (object source) => methodInfo.Invoke(source, ReflectionUtils.EmptyObjects);
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x000E2E5C File Offset: 0x000E105C
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo)
		{
			return (object source) => fieldInfo.GetValue(source);
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000E2E75 File Offset: 0x000E1075
		public static ReflectionUtils.SetDelegate GetSetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(propertyInfo);
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000E2E7D File Offset: 0x000E107D
		public static ReflectionUtils.SetDelegate GetSetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(fieldInfo);
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000E2E85 File Offset: 0x000E1085
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetSetterMethodInfo(propertyInfo);
			return delegate(object source, object value)
			{
				methodInfo.Invoke(source, new object[] { value });
			};
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000E2EA3 File Offset: 0x000E10A3
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo)
		{
			return delegate(object source, object value)
			{
				fieldInfo.SetValue(source, value);
			};
		}

		// Token: 0x04001890 RID: 6288
		private static readonly object[] EmptyObjects = new object[0];

		// Token: 0x0200036F RID: 879
		// (Invoke) Token: 0x0600246C RID: 9324
		public delegate object GetDelegate(object source);

		// Token: 0x02000370 RID: 880
		// (Invoke) Token: 0x06002470 RID: 9328
		public delegate void SetDelegate(object source, object value);

		// Token: 0x02000371 RID: 881
		// (Invoke) Token: 0x06002474 RID: 9332
		public delegate object ConstructorDelegate(params object[] args);

		// Token: 0x02000372 RID: 882
		// (Invoke) Token: 0x06002478 RID: 9336
		public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey key);

		// Token: 0x02000373 RID: 883
		public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
		{
			// Token: 0x0600247B RID: 9339 RVA: 0x000E2EC9 File Offset: 0x000E10C9
			public ThreadSafeDictionary(ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory)
			{
				this._valueFactory = valueFactory;
			}

			// Token: 0x1700092E RID: 2350
			// (get) Token: 0x0600247C RID: 9340 RVA: 0x000E2EE3 File Offset: 0x000E10E3
			public int Count
			{
				get
				{
					return this._dictionary.Count;
				}
			}

			// Token: 0x1700092F RID: 2351
			// (get) Token: 0x0600247D RID: 9341 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public bool IsReadOnly
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x17000930 RID: 2352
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

			// Token: 0x17000931 RID: 2353
			// (get) Token: 0x06002480 RID: 9344 RVA: 0x000E2EF9 File Offset: 0x000E10F9
			public ICollection<TKey> Keys
			{
				get
				{
					return this._dictionary.Keys;
				}
			}

			// Token: 0x17000932 RID: 2354
			// (get) Token: 0x06002481 RID: 9345 RVA: 0x000E2F06 File Offset: 0x000E1106
			public ICollection<TValue> Values
			{
				get
				{
					return this._dictionary.Values;
				}
			}

			// Token: 0x06002482 RID: 9346 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public void Add(TKey key, TValue value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002483 RID: 9347 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public void Add(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002484 RID: 9348 RVA: 0x000E2F14 File Offset: 0x000E1114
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

			// Token: 0x06002485 RID: 9349 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public void Clear()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002486 RID: 9350 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public bool Contains(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002487 RID: 9351 RVA: 0x000E2FB4 File Offset: 0x000E11B4
			public bool ContainsKey(TKey key)
			{
				return this._dictionary.ContainsKey(key);
			}

			// Token: 0x06002488 RID: 9352 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002489 RID: 9353 RVA: 0x000E2FC4 File Offset: 0x000E11C4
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

			// Token: 0x0600248A RID: 9354 RVA: 0x000E2FFA File Offset: 0x000E11FA
			public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x0600248B RID: 9355 RVA: 0x000E2FFA File Offset: 0x000E11FA
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x0600248C RID: 9356 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public bool Remove(TKey key)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600248D RID: 9357 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
			public bool Remove(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600248E RID: 9358 RVA: 0x000E300C File Offset: 0x000E120C
			public bool TryGetValue(TKey key, out TValue value)
			{
				value = this[key];
				return true;
			}

			// Token: 0x04001891 RID: 6289
			private Dictionary<TKey, TValue> _dictionary;

			// Token: 0x04001892 RID: 6290
			private readonly object _lock = new object();

			// Token: 0x04001893 RID: 6291
			private readonly ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;
		}
	}
}
