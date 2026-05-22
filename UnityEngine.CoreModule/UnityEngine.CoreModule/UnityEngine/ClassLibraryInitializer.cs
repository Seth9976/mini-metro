using System;
using System.IO;
using System.Reflection;
using Microsoft.Win32.SafeHandles;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200010C RID: 268
	internal static class ClassLibraryInitializer
	{
		// Token: 0x060005C0 RID: 1472 RVA: 0x0000E63C File Offset: 0x0000C83C
		[RequiredByNativeCode]
		private static void Init()
		{
			UnityLogWriter.Init();
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0000E648 File Offset: 0x0000C848
		[RequiredByNativeCode]
		private static void InitStdErrWithHandle(IntPtr fileHandle)
		{
			SafeFileHandle safeFileHandle = new SafeFileHandle(fileHandle, false);
			bool flag = !safeFileHandle.IsInvalid;
			if (flag)
			{
				StreamWriter streamWriter = new StreamWriter(new FileStream(safeFileHandle, FileAccess.Write))
				{
					AutoFlush = true
				};
				Console.SetError(streamWriter);
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0000E689 File Offset: 0x0000C889
		[RequiredByNativeCode]
		private static void InitAssemblyRedirections()
		{
			AppDomain.CurrentDomain.AssemblyResolve += delegate(object _, ResolveEventArgs args)
			{
				AssemblyName assemblyName = new AssemblyName(args.Name);
				Assembly assembly2;
				try
				{
					Assembly assembly = AppDomain.CurrentDomain.Load(assemblyName.Name);
					assembly2 = assembly;
				}
				catch
				{
					assembly2 = null;
				}
				return assembly2;
			};
		}
	}
}
