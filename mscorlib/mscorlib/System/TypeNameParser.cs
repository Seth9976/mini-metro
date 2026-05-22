using System;
using System.Reflection;
using System.Threading;

namespace System
{
	// Token: 0x020001AC RID: 428
	internal sealed class TypeNameParser
	{
		// Token: 0x060010B0 RID: 4272 RVA: 0x00045628 File Offset: 0x00043828
		internal static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase, ref StackCrawlMark stackMark)
		{
			return TypeSpec.Parse(typeName).Resolve(assemblyResolver, typeResolver, throwOnError, ignoreCase, ref stackMark);
		}
	}
}
