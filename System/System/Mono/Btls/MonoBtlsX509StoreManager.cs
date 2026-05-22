using System;
using System.IO;
using Mono.Security.X509;

namespace Mono.Btls
{
	// Token: 0x020000DF RID: 223
	internal static class MonoBtlsX509StoreManager
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		private static void Initialize()
		{
			if (MonoBtlsX509StoreManager.initialized)
			{
				return;
			}
			try
			{
				MonoBtlsX509StoreManager.DoInitialize();
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("MonoBtlsX509StoreManager.Initialize() threw exception: {0}", ex);
			}
			finally
			{
				MonoBtlsX509StoreManager.initialized = true;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000D740 File Offset: 0x0000B940
		private static void DoInitialize()
		{
			string newCurrentUserPath = X509StoreManager.NewCurrentUserPath;
			MonoBtlsX509StoreManager.userTrustedRootPath = Path.Combine(newCurrentUserPath, "Trust");
			MonoBtlsX509StoreManager.userIntermediateCAPath = Path.Combine(newCurrentUserPath, "CA");
			MonoBtlsX509StoreManager.userUntrustedPath = Path.Combine(newCurrentUserPath, "Disallowed");
			string newLocalMachinePath = X509StoreManager.NewLocalMachinePath;
			MonoBtlsX509StoreManager.machineTrustedRootPath = Path.Combine(newLocalMachinePath, "Trust");
			MonoBtlsX509StoreManager.machineIntermediateCAPath = Path.Combine(newLocalMachinePath, "CA");
			MonoBtlsX509StoreManager.machineUntrustedPath = Path.Combine(newLocalMachinePath, "Disallowed");
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000D7B8 File Offset: 0x0000B9B8
		public static string GetStorePath(MonoBtlsX509StoreType type)
		{
			MonoBtlsX509StoreManager.Initialize();
			switch (type)
			{
			case MonoBtlsX509StoreType.MachineTrustedRoots:
				return MonoBtlsX509StoreManager.machineTrustedRootPath;
			case MonoBtlsX509StoreType.MachineIntermediateCA:
				return MonoBtlsX509StoreManager.machineIntermediateCAPath;
			case MonoBtlsX509StoreType.MachineUntrusted:
				return MonoBtlsX509StoreManager.machineUntrustedPath;
			case MonoBtlsX509StoreType.UserTrustedRoots:
				return MonoBtlsX509StoreManager.userTrustedRootPath;
			case MonoBtlsX509StoreType.UserIntermediateCA:
				return MonoBtlsX509StoreManager.userIntermediateCAPath;
			case MonoBtlsX509StoreType.UserUntrusted:
				return MonoBtlsX509StoreManager.userUntrustedPath;
			default:
				throw new NotSupportedException();
			}
		}

		// Token: 0x0400038C RID: 908
		private static bool initialized;

		// Token: 0x0400038D RID: 909
		private static string machineTrustedRootPath;

		// Token: 0x0400038E RID: 910
		private static string machineIntermediateCAPath;

		// Token: 0x0400038F RID: 911
		private static string machineUntrustedPath;

		// Token: 0x04000390 RID: 912
		private static string userTrustedRootPath;

		// Token: 0x04000391 RID: 913
		private static string userIntermediateCAPath;

		// Token: 0x04000392 RID: 914
		private static string userUntrustedPath;
	}
}
