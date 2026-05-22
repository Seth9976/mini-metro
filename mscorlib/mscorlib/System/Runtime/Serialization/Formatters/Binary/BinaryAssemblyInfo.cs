using System;
using System.Reflection;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004E9 RID: 1257
	internal sealed class BinaryAssemblyInfo
	{
		// Token: 0x060027C1 RID: 10177 RVA: 0x0009DAE9 File Offset: 0x0009BCE9
		internal BinaryAssemblyInfo(string assemblyString)
		{
			this.assemblyString = assemblyString;
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x0009DAF8 File Offset: 0x0009BCF8
		internal BinaryAssemblyInfo(string assemblyString, Assembly assembly)
		{
			this.assemblyString = assemblyString;
			this.assembly = assembly;
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x0009DB10 File Offset: 0x0009BD10
		internal Assembly GetAssembly()
		{
			if (this.assembly == null)
			{
				this.assembly = FormatterServices.LoadAssemblyFromStringNoThrow(this.assemblyString);
				if (this.assembly == null)
				{
					throw new SerializationException(Environment.GetResourceString("Unable to find assembly '{0}'.", new object[] { this.assemblyString }));
				}
			}
			return this.assembly;
		}

		// Token: 0x04001421 RID: 5153
		internal string assemblyString;

		// Token: 0x04001422 RID: 5154
		private Assembly assembly;
	}
}
