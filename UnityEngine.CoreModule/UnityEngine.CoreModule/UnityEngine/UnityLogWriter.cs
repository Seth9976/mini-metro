using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000D6 RID: 214
	[NativeHeader("Runtime/Export/Logging/UnityLogWriter.bindings.h")]
	internal class UnityLogWriter : TextWriter
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x0000975C File Offset: 0x0000795C
		[ThreadAndSerializationSafe]
		public static void WriteStringToUnityLog(string s)
		{
			bool flag = s == null;
			if (!flag)
			{
				UnityLogWriter.WriteStringToUnityLogImpl(s);
			}
		}

		// Token: 0x06000422 RID: 1058
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void WriteStringToUnityLogImpl(string s);

		// Token: 0x06000423 RID: 1059 RVA: 0x0000977B File Offset: 0x0000797B
		public static void Init()
		{
			Console.SetOut(new UnityLogWriter());
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0000978C File Offset: 0x0000798C
		public override Encoding Encoding
		{
			get
			{
				return Encoding.UTF8;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x000097A3 File Offset: 0x000079A3
		public override void Write(char value)
		{
			UnityLogWriter.WriteStringToUnityLog(value.ToString());
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000097B3 File Offset: 0x000079B3
		public override void Write(string s)
		{
			UnityLogWriter.WriteStringToUnityLog(s);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000097BD File Offset: 0x000079BD
		public override void Write(char[] buffer, int index, int count)
		{
			UnityLogWriter.WriteStringToUnityLogImpl(new string(buffer, index, count));
		}
	}
}
