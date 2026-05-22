using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200012B RID: 299
	internal class ScriptingUtility
	{
		// Token: 0x06000659 RID: 1625 RVA: 0x0000FBBC File Offset: 0x0000DDBC
		[RequiredByNativeCode]
		private static bool IsManagedCodeWorking()
		{
			ScriptingUtility.TestClass testClass = new ScriptingUtility.TestClass
			{
				value = 42
			};
			return testClass.value == 42;
		}

		// Token: 0x0200012C RID: 300
		private struct TestClass
		{
			// Token: 0x040004DA RID: 1242
			public int value;
		}
	}
}
