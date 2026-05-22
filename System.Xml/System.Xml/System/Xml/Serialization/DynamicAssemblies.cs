using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;

namespace System.Xml.Serialization
{
	// Token: 0x02000181 RID: 385
	internal static class DynamicAssemblies
	{
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x00077D44 File Offset: 0x00075F44
		private static FileIOPermission UnrestrictedFileIOPermission
		{
			get
			{
				if (DynamicAssemblies.fileIOPermission == null)
				{
					DynamicAssemblies.fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
				}
				return DynamicAssemblies.fileIOPermission;
			}
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x00077D64 File Offset: 0x00075F64
		internal static bool IsTypeDynamic(Type type)
		{
			object obj = DynamicAssemblies.tableIsTypeDynamic[type];
			if (obj == null)
			{
				DynamicAssemblies.UnrestrictedFileIOPermission.Assert();
				Assembly assembly = type.Assembly;
				bool flag = assembly.IsDynamic || string.IsNullOrEmpty(assembly.Location);
				if (!flag)
				{
					if (type.IsArray)
					{
						flag = DynamicAssemblies.IsTypeDynamic(type.GetElementType());
					}
					else if (type.IsGenericType)
					{
						Type[] genericArguments = type.GetGenericArguments();
						if (genericArguments != null)
						{
							foreach (Type type2 in genericArguments)
							{
								if (!(type2 == null) && !type2.IsGenericParameter)
								{
									flag = DynamicAssemblies.IsTypeDynamic(type2);
									if (flag)
									{
										break;
									}
								}
							}
						}
					}
				}
				obj = (DynamicAssemblies.tableIsTypeDynamic[type] = flag);
			}
			return (bool)obj;
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00077E28 File Offset: 0x00076028
		internal static bool IsTypeDynamic(Type[] arguments)
		{
			for (int i = 0; i < arguments.Length; i++)
			{
				if (DynamicAssemblies.IsTypeDynamic(arguments[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00077E54 File Offset: 0x00076054
		internal static void Add(Assembly a)
		{
			Hashtable hashtable = DynamicAssemblies.nameToAssemblyMap;
			lock (hashtable)
			{
				if (DynamicAssemblies.assemblyToNameMap[a] == null)
				{
					Assembly assembly = DynamicAssemblies.nameToAssemblyMap[a.FullName] as Assembly;
					string text = null;
					if (assembly == null)
					{
						text = a.FullName;
					}
					else if (assembly != a)
					{
						text = a.FullName + ", " + DynamicAssemblies.nameToAssemblyMap.Count.ToString();
					}
					if (text != null)
					{
						DynamicAssemblies.nameToAssemblyMap.Add(text, a);
						DynamicAssemblies.assemblyToNameMap.Add(a, text);
					}
				}
			}
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x00077F20 File Offset: 0x00076120
		internal static Assembly Get(string fullName)
		{
			if (DynamicAssemblies.nameToAssemblyMap == null)
			{
				return null;
			}
			return (Assembly)DynamicAssemblies.nameToAssemblyMap[fullName];
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x00077F3F File Offset: 0x0007613F
		internal static string GetName(Assembly a)
		{
			if (DynamicAssemblies.assemblyToNameMap == null)
			{
				return null;
			}
			return (string)DynamicAssemblies.assemblyToNameMap[a];
		}

		// Token: 0x0400081E RID: 2078
		private static ArrayList assembliesInConfig = new ArrayList();

		// Token: 0x0400081F RID: 2079
		private static volatile Hashtable nameToAssemblyMap = new Hashtable();

		// Token: 0x04000820 RID: 2080
		private static volatile Hashtable assemblyToNameMap = new Hashtable();

		// Token: 0x04000821 RID: 2081
		private static Hashtable tableIsTypeDynamic = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04000822 RID: 2082
		private static volatile FileIOPermission fileIOPermission;
	}
}
