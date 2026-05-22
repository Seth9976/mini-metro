using System;
using System.Reflection;

namespace Mono
{
	// Token: 0x0200002D RID: 45
	internal static class DependencyInjector
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002618 File Offset: 0x00000818
		internal static ISystemDependencyProvider SystemProvider
		{
			get
			{
				if (DependencyInjector.systemDependency != null)
				{
					return DependencyInjector.systemDependency;
				}
				object obj = DependencyInjector.locker;
				ISystemDependencyProvider systemDependencyProvider;
				lock (obj)
				{
					if (DependencyInjector.systemDependency != null)
					{
						systemDependencyProvider = DependencyInjector.systemDependency;
					}
					else
					{
						DependencyInjector.systemDependency = DependencyInjector.ReflectionLoad();
						if (DependencyInjector.systemDependency == null)
						{
							throw new PlatformNotSupportedException("Cannot find 'Mono.SystemDependencyProvider, System' dependency");
						}
						systemDependencyProvider = DependencyInjector.systemDependency;
					}
				}
				return systemDependencyProvider;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002690 File Offset: 0x00000890
		internal static void Register(ISystemDependencyProvider provider)
		{
			object obj = DependencyInjector.locker;
			lock (obj)
			{
				if (DependencyInjector.systemDependency != null && DependencyInjector.systemDependency != provider)
				{
					throw new InvalidOperationException();
				}
				DependencyInjector.systemDependency = provider;
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000026E4 File Offset: 0x000008E4
		private static ISystemDependencyProvider ReflectionLoad()
		{
			Type type = Type.GetType("Mono.SystemDependencyProvider, System");
			if (type == null)
			{
				return null;
			}
			PropertyInfo property = type.GetProperty("Instance", BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
			if (property == null)
			{
				return null;
			}
			return (ISystemDependencyProvider)property.GetValue(null);
		}

		// Token: 0x040000F3 RID: 243
		private static object locker = new object();

		// Token: 0x040000F4 RID: 244
		private static ISystemDependencyProvider systemDependency;
	}
}
