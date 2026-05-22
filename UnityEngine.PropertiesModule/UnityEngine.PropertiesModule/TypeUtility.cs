using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Unity.Properties.Internal;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Scripting;

namespace Unity.Properties
{
	// Token: 0x0200002A RID: 42
	public static class TypeUtility
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00002AE0 File Offset: 0x00000CE0
		static TypeUtility()
		{
			TypeUtility.SetExplicitInstantiationMethod<string>(() => string.Empty);
			foreach (MethodInfo methodInfo in typeof(TypeUtility).GetMethods(BindingFlags.Static | BindingFlags.NonPublic))
			{
				bool flag = methodInfo.Name != "CreateTypeConstructor" || !methodInfo.IsGenericMethod;
				if (!flag)
				{
					TypeUtility.s_CreateTypeConstructor = methodInfo;
					break;
				}
			}
			bool flag2 = null == TypeUtility.s_CreateTypeConstructor;
			if (flag2)
			{
				throw new InvalidProgramException();
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002BC0 File Offset: 0x00000DC0
		public static string GetTypeDisplayName(Type type)
		{
			string typeDisplayName;
			bool flag = TypeUtility.s_CachedResolvedName.TryGetValue(type, out typeDisplayName);
			string text;
			if (flag)
			{
				text = typeDisplayName;
			}
			else
			{
				int num = 0;
				typeDisplayName = TypeUtility.GetTypeDisplayName(type, type.GetGenericArguments(), ref num);
				TypeUtility.s_CachedResolvedName[type] = typeDisplayName;
				text = typeDisplayName;
			}
			return text;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002C08 File Offset: 0x00000E08
		private static string GetTypeDisplayName(Type type, IReadOnlyList<Type> args, ref int argIndex)
		{
			bool flag = type == typeof(int);
			string text;
			if (flag)
			{
				text = "int";
			}
			else
			{
				bool flag2 = type == typeof(uint);
				if (flag2)
				{
					text = "uint";
				}
				else
				{
					bool flag3 = type == typeof(short);
					if (flag3)
					{
						text = "short";
					}
					else
					{
						bool flag4 = type == typeof(ushort);
						if (flag4)
						{
							text = "ushort";
						}
						else
						{
							bool flag5 = type == typeof(byte);
							if (flag5)
							{
								text = "byte";
							}
							else
							{
								bool flag6 = type == typeof(char);
								if (flag6)
								{
									text = "char";
								}
								else
								{
									bool flag7 = type == typeof(bool);
									if (flag7)
									{
										text = "bool";
									}
									else
									{
										bool flag8 = type == typeof(long);
										if (flag8)
										{
											text = "long";
										}
										else
										{
											bool flag9 = type == typeof(ulong);
											if (flag9)
											{
												text = "ulong";
											}
											else
											{
												bool flag10 = type == typeof(float);
												if (flag10)
												{
													text = "float";
												}
												else
												{
													bool flag11 = type == typeof(double);
													if (flag11)
													{
														text = "double";
													}
													else
													{
														bool flag12 = type == typeof(string);
														if (flag12)
														{
															text = "string";
														}
														else
														{
															string text2 = type.Name;
															bool isGenericParameter = type.IsGenericParameter;
															if (isGenericParameter)
															{
																text = text2;
															}
															else
															{
																bool isNested = type.IsNested;
																if (isNested)
																{
																	text2 = TypeUtility.GetTypeDisplayName(type.DeclaringType, args, ref argIndex) + "." + text2;
																}
																bool flag13 = !type.IsGenericType;
																if (flag13)
																{
																	text = text2;
																}
																else
																{
																	int num = text2.IndexOf('`');
																	int num2 = type.GetGenericArguments().Length;
																	bool flag14 = num > -1;
																	if (flag14)
																	{
																		num2 = int.Parse(text2.Substring(num + 1));
																		text2 = text2.Remove(num);
																	}
																	StringBuilder stringBuilder = null;
																	object obj = TypeUtility.syncedPoolObject;
																	lock (obj)
																	{
																		stringBuilder = TypeUtility.s_Builders.Get();
																	}
																	try
																	{
																		int num3 = 0;
																		while (num3 < num2 && argIndex < args.Count)
																		{
																			bool flag16 = num3 != 0;
																			if (flag16)
																			{
																				stringBuilder.Append(", ");
																			}
																			stringBuilder.Append(TypeUtility.GetTypeDisplayName(args[argIndex]));
																			num3++;
																			argIndex++;
																		}
																		bool flag17 = stringBuilder.Length > 0;
																		if (flag17)
																		{
																			text2 = string.Format("{0}<{1}>", text2, stringBuilder);
																		}
																	}
																	finally
																	{
																		object obj2 = TypeUtility.syncedPoolObject;
																		lock (obj2)
																		{
																			TypeUtility.s_Builders.Release(stringBuilder);
																		}
																	}
																	text = text2;
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002F4C File Offset: 0x0000114C
		public static Type GetRootType(this Type type)
		{
			bool isInterface = type.IsInterface;
			Type type2;
			if (isInterface)
			{
				type2 = null;
			}
			else
			{
				Type type3 = (type.IsValueType ? typeof(ValueType) : typeof(object));
				while (type3 != type.BaseType)
				{
					type = type.BaseType;
				}
				type2 = type;
			}
			return type2;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002FA8 File Offset: 0x000011A8
		[Preserve]
		private static TypeUtility.ITypeConstructor CreateTypeConstructor(Type type)
		{
			IPropertyBag propertyBag = PropertyBagStore.GetPropertyBag(type);
			bool flag = propertyBag != null;
			TypeUtility.ITypeConstructor typeConstructor;
			if (flag)
			{
				TypeUtility.TypeConstructorVisitor typeConstructorVisitor = new TypeUtility.TypeConstructorVisitor();
				propertyBag.Accept(typeConstructorVisitor);
				typeConstructor = typeConstructorVisitor.TypeConstructor;
			}
			else
			{
				bool containsGenericParameters = type.ContainsGenericParameters;
				if (containsGenericParameters)
				{
					TypeUtility.NonConstructable nonConstructable = new TypeUtility.NonConstructable();
					TypeUtility.s_TypeConstructors[type] = nonConstructable;
					typeConstructor = nonConstructable;
				}
				else
				{
					typeConstructor = TypeUtility.s_CreateTypeConstructor.MakeGenericMethod(new Type[] { type }).Invoke(null, null) as TypeUtility.ITypeConstructor;
				}
			}
			return typeConstructor;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003028 File Offset: 0x00001228
		private static TypeUtility.ITypeConstructor<T> CreateTypeConstructor<T>()
		{
			TypeUtility.TypeConstructor<T> typeConstructor = new TypeUtility.TypeConstructor<T>();
			TypeUtility.Cache<T>.TypeConstructor = typeConstructor;
			TypeUtility.s_TypeConstructors[typeof(T)] = typeConstructor;
			return typeConstructor;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003060 File Offset: 0x00001260
		private static TypeUtility.ITypeConstructor GetTypeConstructor(Type type)
		{
			TypeUtility.ITypeConstructor typeConstructor;
			return TypeUtility.s_TypeConstructors.TryGetValue(type, out typeConstructor) ? typeConstructor : TypeUtility.CreateTypeConstructor(type);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000308C File Offset: 0x0000128C
		private static TypeUtility.ITypeConstructor<T> GetTypeConstructor<T>()
		{
			return (TypeUtility.Cache<T>.TypeConstructor != null) ? TypeUtility.Cache<T>.TypeConstructor : TypeUtility.CreateTypeConstructor<T>();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000030B1 File Offset: 0x000012B1
		public static bool CanBeInstantiated(Type type)
		{
			return TypeUtility.GetTypeConstructor(type).CanBeInstantiated;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000030BE File Offset: 0x000012BE
		public static bool CanBeInstantiated<T>()
		{
			return TypeUtility.GetTypeConstructor<T>().CanBeInstantiated;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000030CA File Offset: 0x000012CA
		public static void SetExplicitInstantiationMethod<T>(Func<T> constructor)
		{
			TypeUtility.GetTypeConstructor<T>().SetExplicitConstructor(constructor);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000030D8 File Offset: 0x000012D8
		public static T Instantiate<T>()
		{
			TypeUtility.ITypeConstructor<T> typeConstructor = TypeUtility.GetTypeConstructor<T>();
			TypeUtility.CheckCanBeInstantiated<T>(typeConstructor);
			return typeConstructor.Instantiate();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003100 File Offset: 0x00001300
		public static bool TryInstantiate<T>(out T instance)
		{
			TypeUtility.ITypeConstructor<T> typeConstructor = TypeUtility.GetTypeConstructor<T>();
			bool canBeInstantiated = typeConstructor.CanBeInstantiated;
			bool flag;
			if (canBeInstantiated)
			{
				instance = typeConstructor.Instantiate();
				flag = true;
			}
			else
			{
				instance = default(T);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000313C File Offset: 0x0000133C
		public static T Instantiate<T>(Type derivedType)
		{
			TypeUtility.ITypeConstructor typeConstructor = TypeUtility.GetTypeConstructor(derivedType);
			TypeUtility.CheckIsAssignableFrom(typeof(T), derivedType);
			TypeUtility.CheckCanBeInstantiated(typeConstructor, derivedType);
			return (T)((object)typeConstructor.Instantiate());
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000317C File Offset: 0x0000137C
		public static bool TryInstantiate<T>(Type derivedType, out T value)
		{
			bool flag = !typeof(T).IsAssignableFrom(derivedType);
			bool flag2;
			if (flag)
			{
				value = default(T);
				value = default(T);
				flag2 = false;
			}
			else
			{
				TypeUtility.ITypeConstructor typeConstructor = TypeUtility.GetTypeConstructor(derivedType);
				bool flag3 = !typeConstructor.CanBeInstantiated;
				if (flag3)
				{
					value = default(T);
					flag2 = false;
				}
				else
				{
					value = (T)((object)typeConstructor.Instantiate());
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000031EC File Offset: 0x000013EC
		public static TArray InstantiateArray<TArray>(int count = 0)
		{
			bool flag = count < 0;
			if (flag)
			{
				throw new ArgumentException(string.Format("{0}: Cannot construct an array with {1}={2}", "TypeUtility", "count", count));
			}
			IPropertyBag<TArray> propertyBag = PropertyBagStore.GetPropertyBag<TArray>();
			IConstructorWithCount<TArray> constructorWithCount = propertyBag as IConstructorWithCount<TArray>;
			bool flag2 = constructorWithCount != null;
			TArray tarray;
			if (flag2)
			{
				tarray = constructorWithCount.InstantiateWithCount(count);
			}
			else
			{
				Type typeFromHandle = typeof(TArray);
				bool flag3 = !typeFromHandle.IsArray;
				if (flag3)
				{
					throw new ArgumentException("TypeUtility: Cannot construct an array, since " + typeof(TArray).Name + " is not an array type.");
				}
				Type elementType = typeFromHandle.GetElementType();
				bool flag4 = null == elementType;
				if (flag4)
				{
					throw new ArgumentException("TypeUtility: Cannot construct an array, since " + typeof(TArray).Name + ".GetElementType() returned null.");
				}
				tarray = (TArray)((object)Array.CreateInstance(elementType, count));
			}
			return tarray;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000032D8 File Offset: 0x000014D8
		public static bool TryInstantiateArray<TArray>(int count, out TArray instance)
		{
			bool flag = count < 0;
			bool flag2;
			if (flag)
			{
				instance = default(TArray);
				flag2 = false;
			}
			else
			{
				IPropertyBag<TArray> propertyBag = PropertyBagStore.GetPropertyBag<TArray>();
				IConstructorWithCount<TArray> constructorWithCount = propertyBag as IConstructorWithCount<TArray>;
				bool flag3 = constructorWithCount != null;
				if (flag3)
				{
					try
					{
						instance = constructorWithCount.InstantiateWithCount(count);
						return true;
					}
					catch
					{
					}
				}
				Type typeFromHandle = typeof(TArray);
				bool flag4 = !typeFromHandle.IsArray;
				if (flag4)
				{
					instance = default(TArray);
					flag2 = false;
				}
				else
				{
					Type elementType = typeFromHandle.GetElementType();
					bool flag5 = null == elementType;
					if (flag5)
					{
						instance = default(TArray);
						flag2 = false;
					}
					else
					{
						instance = (TArray)((object)Array.CreateInstance(elementType, count));
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000033A4 File Offset: 0x000015A4
		public static TArray InstantiateArray<TArray>(Type derivedType, int count = 0)
		{
			bool flag = count < 0;
			if (flag)
			{
				throw new ArgumentException(string.Format("{0}: Cannot instantiate an array with {1}={2}", "TypeUtility", "count", count));
			}
			IPropertyBag propertyBag = PropertyBagStore.GetPropertyBag(derivedType);
			IConstructorWithCount<TArray> constructorWithCount = propertyBag as IConstructorWithCount<TArray>;
			bool flag2 = constructorWithCount != null;
			TArray tarray;
			if (flag2)
			{
				tarray = constructorWithCount.InstantiateWithCount(count);
			}
			else
			{
				Type typeFromHandle = typeof(TArray);
				bool flag3 = !typeFromHandle.IsArray;
				if (flag3)
				{
					throw new ArgumentException("TypeUtility: Cannot instantiate an array, since " + typeof(TArray).Name + " is not an array type.");
				}
				Type elementType = typeFromHandle.GetElementType();
				bool flag4 = null == elementType;
				if (flag4)
				{
					throw new ArgumentException("TypeUtility: Cannot instantiate an array, since " + typeof(TArray).Name + ".GetElementType() returned null.");
				}
				tarray = (TArray)((object)Array.CreateInstance(elementType, count));
			}
			return tarray;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003490 File Offset: 0x00001690
		private static void CheckIsAssignableFrom(Type type, Type derivedType)
		{
			bool flag = !type.IsAssignableFrom(derivedType);
			if (flag)
			{
				throw new ArgumentException(string.Concat(new string[] { "Could not create instance of type `", derivedType.Name, "` and convert to `", type.Name, "`: The given type is not assignable to target type." }));
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000034E8 File Offset: 0x000016E8
		private static void CheckCanBeInstantiated<T>(TypeUtility.ITypeConstructor<T> constructor)
		{
			bool flag = !constructor.CanBeInstantiated;
			if (flag)
			{
				throw new InvalidOperationException("Type `" + typeof(T).Name + "` could not be instantiated. A parameter-less constructor or an explicit construction method is required.");
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003528 File Offset: 0x00001728
		private static void CheckCanBeInstantiated(TypeUtility.ITypeConstructor constructor, Type type)
		{
			bool flag = !constructor.CanBeInstantiated;
			if (flag)
			{
				throw new InvalidOperationException("Type `" + type.Name + "` could not be instantiated. A parameter-less constructor or an explicit construction method is required.");
			}
		}

		// Token: 0x04000032 RID: 50
		private static readonly ConcurrentDictionary<Type, TypeUtility.ITypeConstructor> s_TypeConstructors = new ConcurrentDictionary<Type, TypeUtility.ITypeConstructor>();

		// Token: 0x04000033 RID: 51
		private static readonly MethodInfo s_CreateTypeConstructor;

		// Token: 0x04000034 RID: 52
		private static readonly ConcurrentDictionary<Type, string> s_CachedResolvedName = new ConcurrentDictionary<Type, string>();

		// Token: 0x04000035 RID: 53
		private static readonly ObjectPool<StringBuilder> s_Builders = new ObjectPool<StringBuilder>(() => new StringBuilder(), null, delegate(StringBuilder sb)
		{
			sb.Clear();
		}, null, true, 10, 10000);

		// Token: 0x04000036 RID: 54
		private static readonly object syncedPoolObject = new object();

		// Token: 0x0200002B RID: 43
		private interface ITypeConstructor
		{
			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600007E RID: 126
			bool CanBeInstantiated { get; }

			// Token: 0x0600007F RID: 127
			object Instantiate();
		}

		// Token: 0x0200002C RID: 44
		private interface ITypeConstructor<T> : TypeUtility.ITypeConstructor
		{
			// Token: 0x06000080 RID: 128
			T Instantiate();

			// Token: 0x06000081 RID: 129
			void SetExplicitConstructor(Func<T> constructor);
		}

		// Token: 0x0200002D RID: 45
		private class TypeConstructor<T> : TypeUtility.ITypeConstructor<T>, TypeUtility.ITypeConstructor
		{
			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000082 RID: 130 RVA: 0x00003560 File Offset: 0x00001760
			bool TypeUtility.ITypeConstructor.CanBeInstantiated
			{
				get
				{
					bool flag = this.m_ExplicitConstructor != null;
					bool flag2;
					if (flag)
					{
						flag2 = true;
					}
					else
					{
						bool flag3 = this.m_OverrideConstructor != null;
						if (flag3)
						{
							bool flag4 = this.m_OverrideConstructor.InstantiationKind == InstantiationKind.NotInstantiatable;
							if (flag4)
							{
								return false;
							}
							bool flag5 = this.m_OverrideConstructor.InstantiationKind == InstantiationKind.PropertyBagOverride;
							if (flag5)
							{
								return true;
							}
						}
						flag2 = this.m_ImplicitConstructor != null;
					}
					return flag2;
				}
			}

			// Token: 0x06000083 RID: 131 RVA: 0x000035C9 File Offset: 0x000017C9
			public TypeConstructor()
			{
				this.m_OverrideConstructor = PropertyBagStore.GetPropertyBag<T>() as IConstructor<T>;
				this.SetImplicitConstructor();
			}

			// Token: 0x06000084 RID: 132 RVA: 0x000035EC File Offset: 0x000017EC
			private void SetImplicitConstructor()
			{
				Type typeFromHandle = typeof(T);
				bool isValueType = typeFromHandle.IsValueType;
				if (isValueType)
				{
					this.m_ImplicitConstructor = new Func<T>(TypeUtility.TypeConstructor<T>.CreateValueTypeInstance);
				}
				else
				{
					bool isAbstract = typeFromHandle.IsAbstract;
					if (!isAbstract)
					{
						bool flag = typeof(ScriptableObject).IsAssignableFrom(typeFromHandle);
						if (flag)
						{
							this.m_ImplicitConstructor = new Func<T>(TypeUtility.TypeConstructor<T>.CreateScriptableObjectInstance);
						}
						else
						{
							bool flag2 = null != typeFromHandle.GetConstructor(Array.Empty<Type>());
							if (flag2)
							{
								this.m_ImplicitConstructor = new Func<T>(TypeUtility.TypeConstructor<T>.CreateClassInstance);
							}
						}
					}
				}
			}

			// Token: 0x06000085 RID: 133 RVA: 0x00003688 File Offset: 0x00001888
			private static T CreateValueTypeInstance()
			{
				return default(T);
			}

			// Token: 0x06000086 RID: 134 RVA: 0x000036A4 File Offset: 0x000018A4
			private static T CreateScriptableObjectInstance()
			{
				return (T)((object)ScriptableObject.CreateInstance(typeof(T)));
			}

			// Token: 0x06000087 RID: 135 RVA: 0x000036CC File Offset: 0x000018CC
			private static T CreateClassInstance()
			{
				return Activator.CreateInstance<T>();
			}

			// Token: 0x06000088 RID: 136 RVA: 0x000036E3 File Offset: 0x000018E3
			public void SetExplicitConstructor(Func<T> constructor)
			{
				this.m_ExplicitConstructor = constructor;
			}

			// Token: 0x06000089 RID: 137 RVA: 0x000036F0 File Offset: 0x000018F0
			T TypeUtility.ITypeConstructor<T>.Instantiate()
			{
				bool flag = this.m_ExplicitConstructor != null;
				T t;
				if (flag)
				{
					t = this.m_ExplicitConstructor();
				}
				else
				{
					bool flag2 = this.m_OverrideConstructor != null;
					if (flag2)
					{
						bool flag3 = this.m_OverrideConstructor.InstantiationKind == InstantiationKind.NotInstantiatable;
						if (flag3)
						{
							throw new InvalidOperationException("The type '" + typeof(T).Name + "' is not constructable.");
						}
						bool flag4 = this.m_OverrideConstructor.InstantiationKind == InstantiationKind.PropertyBagOverride;
						if (flag4)
						{
							return this.m_OverrideConstructor.Instantiate();
						}
					}
					bool flag5 = this.m_ImplicitConstructor != null;
					if (!flag5)
					{
						throw new InvalidOperationException("The type '" + typeof(T).Name + "' is not constructable.");
					}
					t = this.m_ImplicitConstructor();
				}
				return t;
			}

			// Token: 0x0600008A RID: 138 RVA: 0x000037C6 File Offset: 0x000019C6
			object TypeUtility.ITypeConstructor.Instantiate()
			{
				return ((TypeUtility.ITypeConstructor<T>)this).Instantiate();
			}

			// Token: 0x04000037 RID: 55
			private Func<T> m_ExplicitConstructor;

			// Token: 0x04000038 RID: 56
			private Func<T> m_ImplicitConstructor;

			// Token: 0x04000039 RID: 57
			private IConstructor<T> m_OverrideConstructor;
		}

		// Token: 0x0200002E RID: 46
		private class NonConstructable : TypeUtility.ITypeConstructor
		{
			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600008B RID: 139 RVA: 0x000037D3 File Offset: 0x000019D3
			bool TypeUtility.ITypeConstructor.CanBeInstantiated
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600008C RID: 140 RVA: 0x000037D6 File Offset: 0x000019D6
			public object Instantiate()
			{
				throw new InvalidOperationException("The type is not instantiatable.");
			}
		}

		// Token: 0x0200002F RID: 47
		private struct Cache<T>
		{
			// Token: 0x0400003A RID: 58
			public static TypeUtility.ITypeConstructor<T> TypeConstructor;
		}

		// Token: 0x02000030 RID: 48
		private class TypeConstructorVisitor : ITypeVisitor
		{
			// Token: 0x0600008E RID: 142 RVA: 0x000037E2 File Offset: 0x000019E2
			public void Visit<TContainer>()
			{
				this.TypeConstructor = TypeUtility.CreateTypeConstructor<TContainer>();
			}

			// Token: 0x0400003B RID: 59
			public TypeUtility.ITypeConstructor TypeConstructor;
		}
	}
}
