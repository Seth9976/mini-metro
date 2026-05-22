using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Unity.Properties.Internal
{
	// Token: 0x02000062 RID: 98
	internal static class PropertyBagStore
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00003B94 File Offset: 0x00001D94
		static PropertyBagStore()
		{
			DefaultPropertyBagInitializer.Initialize();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003BC4 File Offset: 0x00001DC4
		internal static void AddPropertyBag<TContainer>(IPropertyBag<TContainer> propertyBag)
		{
			bool flag = !TypeTraits<TContainer>.IsContainer;
			if (flag)
			{
				throw new Exception(string.Format("PropertyBagStore Type=[{0}] is not a valid container type. Type can not be primitive, enum or string.", typeof(TContainer)));
			}
			bool isAbstractOrInterface = TypeTraits<TContainer>.IsAbstractOrInterface;
			if (isAbstractOrInterface)
			{
				throw new Exception(string.Format("PropertyBagStore Type=[{0}] is not a valid container type. Type can not be abstract or interface.", typeof(TContainer)));
			}
			bool flag2 = PropertyBagStore.TypedStore<TContainer>.PropertyBag != null;
			if (flag2)
			{
				IPropertyBag<TContainer> propertyBag2 = PropertyBagStore.TypedStore<TContainer>.PropertyBag;
				bool flag3 = propertyBag2.GetType().Assembly == typeof(TContainer).Assembly;
				if (flag3)
				{
					return;
				}
				bool flag4 = propertyBag.GetType().GetCustomAttributes<CompilerGeneratedAttribute>().Any<CompilerGeneratedAttribute>();
				if (flag4)
				{
					bool flag5 = propertyBag.GetType().Assembly != typeof(TContainer).Assembly;
					if (flag5)
					{
						return;
					}
				}
			}
			PropertyBagStore.TypedStore<TContainer>.PropertyBag = propertyBag;
			bool flag6 = !PropertyBagStore.s_PropertyBags.ContainsKey(typeof(TContainer));
			if (flag6)
			{
				PropertyBagStore.s_RegisteredTypes.Add(typeof(TContainer));
			}
			PropertyBagStore.s_PropertyBags[typeof(TContainer)] = propertyBag;
			Action<Type, IPropertyBag> newTypeRegistered = PropertyBagStore.NewTypeRegistered;
			if (newTypeRegistered != null)
			{
				newTypeRegistered(typeof(TContainer), propertyBag);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003D08 File Offset: 0x00001F08
		internal static IPropertyBag<TContainer> GetPropertyBag<TContainer>()
		{
			bool flag = PropertyBagStore.TypedStore<TContainer>.PropertyBag != null;
			IPropertyBag<TContainer> propertyBag;
			if (flag)
			{
				propertyBag = PropertyBagStore.TypedStore<TContainer>.PropertyBag;
			}
			else
			{
				IPropertyBag propertyBag2 = PropertyBagStore.GetPropertyBag(typeof(TContainer));
				bool flag2 = propertyBag2 == null;
				if (flag2)
				{
					propertyBag = null;
				}
				else
				{
					IPropertyBag<TContainer> propertyBag3 = propertyBag2 as IPropertyBag<TContainer>;
					bool flag3 = propertyBag3 == null;
					if (flag3)
					{
						throw new InvalidOperationException("PropertyBag type container type mismatch.");
					}
					propertyBag = propertyBag3;
				}
			}
			return propertyBag;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00003D70 File Offset: 0x00001F70
		internal static IPropertyBag GetPropertyBag(Type type)
		{
			IPropertyBag propertyBag;
			bool flag = PropertyBagStore.s_PropertyBags.TryGetValue(type, out propertyBag);
			IPropertyBag propertyBag2;
			if (flag)
			{
				propertyBag2 = propertyBag;
			}
			else
			{
				bool flag2 = !TypeTraits.IsContainer(type);
				if (flag2)
				{
					propertyBag2 = null;
				}
				else
				{
					bool flag3 = type.IsArray && type.GetArrayRank() != 1;
					if (flag3)
					{
						propertyBag2 = null;
					}
					else
					{
						bool flag4 = type.IsInterface || type.IsAbstract;
						if (flag4)
						{
							propertyBag2 = null;
						}
						else
						{
							bool flag5 = type == typeof(object);
							if (flag5)
							{
								propertyBag2 = null;
							}
							else
							{
								bool flag6 = PropertyBagStore.s_PropertyBagProvider != null;
								if (flag6)
								{
									propertyBag = PropertyBagStore.s_PropertyBagProvider.CreatePropertyBag(type);
									bool flag7 = propertyBag == null;
									if (!flag7)
									{
										IPropertyBagRegister propertyBagRegister = propertyBag as IPropertyBagRegister;
										if (propertyBagRegister != null)
										{
											propertyBagRegister.Register();
										}
										return propertyBag;
									}
									PropertyBagStore.s_PropertyBags.TryAdd(type, null);
								}
								propertyBag2 = null;
							}
						}
					}
				}
			}
			return propertyBag2;
		}

		// Token: 0x0400003D RID: 61
		private static readonly ConcurrentDictionary<Type, IPropertyBag> s_PropertyBags = new ConcurrentDictionary<Type, IPropertyBag>();

		// Token: 0x0400003E RID: 62
		private static readonly List<Type> s_RegisteredTypes = new List<Type>();

		// Token: 0x0400003F RID: 63
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<Type, IPropertyBag> NewTypeRegistered;

		// Token: 0x04000040 RID: 64
		private static ReflectedPropertyBagProvider s_PropertyBagProvider = new ReflectedPropertyBagProvider();

		// Token: 0x02000063 RID: 99
		internal struct TypedStore<TContainer>
		{
			// Token: 0x04000041 RID: 65
			public static IPropertyBag<TContainer> PropertyBag;
		}
	}
}
