using System;
using System.Reflection;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x020000F4 RID: 244
	internal class MethodBuilderInfo
	{
		// Token: 0x06000D2D RID: 3373 RVA: 0x0003AB90 File Offset: 0x00038D90
		public MethodBuilderInfo(MethodBuilder methodBuilder, Type[] parameterTypes)
		{
			this.MethodBuilder = methodBuilder;
			this.ParameterTypes = parameterTypes;
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00003060 File Offset: 0x00001260
		public void Validate(Type returnType, Type[] parameterTypes, MethodAttributes attributes)
		{
		}

		// Token: 0x04000599 RID: 1433
		public readonly MethodBuilder MethodBuilder;

		// Token: 0x0400059A RID: 1434
		public readonly Type[] ParameterTypes;
	}
}
