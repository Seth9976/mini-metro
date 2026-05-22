using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mono.Btls;
using Mono.Unity;

namespace Mono.Net.Security
{
	// Token: 0x02000086 RID: 134
	internal static class MonoTlsProviderFactory
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x000077E4 File Offset: 0x000059E4
		internal static MobileTlsProvider GetProviderInternal()
		{
			object obj = MonoTlsProviderFactory.locker;
			MobileTlsProvider mobileTlsProvider;
			lock (obj)
			{
				MonoTlsProviderFactory.InitializeInternal();
				mobileTlsProvider = MonoTlsProviderFactory.defaultProvider;
			}
			return mobileTlsProvider;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000782C File Offset: 0x00005A2C
		internal static void InitializeInternal()
		{
			object obj = MonoTlsProviderFactory.locker;
			lock (obj)
			{
				if (!MonoTlsProviderFactory.initialized)
				{
					SystemDependencyProvider.Initialize();
					MonoTlsProviderFactory.InitializeProviderRegistration();
					MobileTlsProvider mobileTlsProvider;
					try
					{
						mobileTlsProvider = MonoTlsProviderFactory.CreateDefaultProviderImpl();
					}
					catch (Exception ex)
					{
						throw new NotSupportedException("TLS Support not available.", ex);
					}
					if (mobileTlsProvider == null)
					{
						throw new NotSupportedException("TLS Support not available.");
					}
					if (!MonoTlsProviderFactory.providerCache.ContainsKey(mobileTlsProvider.ID))
					{
						MonoTlsProviderFactory.providerCache.Add(mobileTlsProvider.ID, mobileTlsProvider);
					}
					MonoTlsProviderFactory.defaultProvider = mobileTlsProvider;
					MonoTlsProviderFactory.initialized = true;
				}
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000078D8 File Offset: 0x00005AD8
		private static MobileTlsProvider LookupProvider(string name, bool throwOnError)
		{
			object obj = MonoTlsProviderFactory.locker;
			MobileTlsProvider mobileTlsProvider;
			lock (obj)
			{
				MonoTlsProviderFactory.InitializeProviderRegistration();
				Tuple<Guid, string> tuple;
				MobileTlsProvider mobileTlsProvider2;
				if (!MonoTlsProviderFactory.providerRegistration.TryGetValue(name, out tuple))
				{
					if (throwOnError)
					{
						throw new NotSupportedException(string.Format("No such TLS Provider: `{0}'.", name));
					}
					mobileTlsProvider = null;
				}
				else if (MonoTlsProviderFactory.providerCache.TryGetValue(tuple.Item1, out mobileTlsProvider2))
				{
					mobileTlsProvider = mobileTlsProvider2;
				}
				else
				{
					Type type = Type.GetType(tuple.Item2, false);
					if (type == null && throwOnError)
					{
						throw new NotSupportedException(string.Format("Could not find TLS Provider: `{0}'.", tuple.Item2));
					}
					try
					{
						mobileTlsProvider2 = (MobileTlsProvider)Activator.CreateInstance(type, true);
					}
					catch (Exception ex)
					{
						throw new NotSupportedException(string.Format("Unable to instantiate TLS Provider `{0}'.", type), ex);
					}
					if (mobileTlsProvider2 == null)
					{
						if (throwOnError)
						{
							throw new NotSupportedException(string.Format("No such TLS Provider: `{0}'.", name));
						}
						mobileTlsProvider = null;
					}
					else
					{
						MonoTlsProviderFactory.providerCache.Add(tuple.Item1, mobileTlsProvider2);
						mobileTlsProvider = mobileTlsProvider2;
					}
				}
			}
			return mobileTlsProvider;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000079F4 File Offset: 0x00005BF4
		private static void InitializeProviderRegistration()
		{
			object obj = MonoTlsProviderFactory.locker;
			lock (obj)
			{
				if (MonoTlsProviderFactory.providerRegistration == null)
				{
					MonoTlsProviderFactory.providerRegistration = new Dictionary<string, Tuple<Guid, string>>();
					MonoTlsProviderFactory.providerCache = new Dictionary<Guid, MobileTlsProvider>();
					if (UnityTls.IsSupported)
					{
						MonoTlsProviderFactory.PopulateUnityProviders();
					}
					else
					{
						MonoTlsProviderFactory.PopulateProviders();
					}
				}
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00007A60 File Offset: 0x00005C60
		private static void PopulateUnityProviders()
		{
			Tuple<Guid, string> tuple = new Tuple<Guid, string>(MonoTlsProviderFactory.UnityTlsId, "Mono.Unity.UnityTlsProvider");
			MonoTlsProviderFactory.providerRegistration.Add("default", tuple);
			MonoTlsProviderFactory.providerRegistration.Add("unitytls", tuple);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00007AA0 File Offset: 0x00005CA0
		private static void PopulateProviders()
		{
			Tuple<Guid, string> tuple = null;
			Tuple<Guid, string> tuple2 = null;
			if (MonoTlsProviderFactory.IsBtlsSupported())
			{
				tuple2 = new Tuple<Guid, string>(MonoTlsProviderFactory.BtlsId, typeof(MonoBtlsProvider).FullName);
				MonoTlsProviderFactory.providerRegistration.Add("btls", tuple2);
			}
			Tuple<Guid, string> tuple3 = tuple ?? tuple2;
			if (tuple3 != null)
			{
				MonoTlsProviderFactory.providerRegistration.Add("default", tuple3);
				MonoTlsProviderFactory.providerRegistration.Add("legacy", tuple3);
			}
		}

		// Token: 0x060001F8 RID: 504
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsBtlsSupported();

		// Token: 0x060001F9 RID: 505 RVA: 0x00007B0C File Offset: 0x00005D0C
		private static MobileTlsProvider CreateDefaultProviderImpl()
		{
			string text = Environment.GetEnvironmentVariable("MONO_TLS_PROVIDER");
			if (string.IsNullOrEmpty(text))
			{
				text = "default";
			}
			if (!(text == "default") && !(text == "legacy"))
			{
				if (!(text == "btls"))
				{
					if (!(text == "unitytls"))
					{
						return MonoTlsProviderFactory.LookupProvider(text, true);
					}
					goto IL_006E;
				}
			}
			else
			{
				if (UnityTls.IsSupported)
				{
					goto IL_006E;
				}
				if (!MonoTlsProviderFactory.IsBtlsSupported())
				{
					throw new NotSupportedException("TLS Support not available.");
				}
			}
			return new MonoBtlsProvider();
			IL_006E:
			return new UnityTlsProvider();
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00007B94 File Offset: 0x00005D94
		internal static MobileTlsProvider GetProvider()
		{
			return MonoTlsProviderFactory.GetProviderInternal();
		}

		// Token: 0x040001CC RID: 460
		private static object locker = new object();

		// Token: 0x040001CD RID: 461
		private static bool initialized;

		// Token: 0x040001CE RID: 462
		private static MobileTlsProvider defaultProvider;

		// Token: 0x040001CF RID: 463
		private static Dictionary<string, Tuple<Guid, string>> providerRegistration;

		// Token: 0x040001D0 RID: 464
		private static Dictionary<Guid, MobileTlsProvider> providerCache;

		// Token: 0x040001D1 RID: 465
		internal static readonly Guid UnityTlsId = new Guid("06414A97-74F6-488F-877B-A6CA9BBEB82E");

		// Token: 0x040001D2 RID: 466
		internal static readonly Guid AppleTlsId = new Guid("981af8af-a3a3-419a-9f01-a518e3a17c1c");

		// Token: 0x040001D3 RID: 467
		internal static readonly Guid BtlsId = new Guid("432d18c9-9348-4b90-bfbf-9f2a10e1f15b");
	}
}
