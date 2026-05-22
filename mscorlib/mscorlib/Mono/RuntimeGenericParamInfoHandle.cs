using System;
using System.Reflection;

namespace Mono
{
	// Token: 0x02000033 RID: 51
	internal struct RuntimeGenericParamInfoHandle
	{
		// Token: 0x06000065 RID: 101 RVA: 0x000027F0 File Offset: 0x000009F0
		internal unsafe RuntimeGenericParamInfoHandle(IntPtr ptr)
		{
			this.value = (RuntimeStructs.GenericParamInfo*)(void*)ptr;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000027FE File Offset: 0x000009FE
		internal Type[] Constraints
		{
			get
			{
				return this.GetConstraints();
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002806 File Offset: 0x00000A06
		internal unsafe GenericParameterAttributes Attributes
		{
			get
			{
				return (GenericParameterAttributes)this.value->flags;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002814 File Offset: 0x00000A14
		private unsafe Type[] GetConstraints()
		{
			int constraintsCount = this.GetConstraintsCount();
			Type[] array = new Type[constraintsCount];
			for (int i = 0; i < constraintsCount; i++)
			{
				RuntimeClassHandle runtimeClassHandle = new RuntimeClassHandle(*(IntPtr*)(this.value->constraints + (IntPtr)i * (IntPtr)sizeof(RuntimeStructs.MonoClass*) / (IntPtr)sizeof(RuntimeStructs.MonoClass*)));
				array[i] = Type.GetTypeFromHandle(runtimeClassHandle.GetTypeHandle());
			}
			return array;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002868 File Offset: 0x00000A68
		private unsafe int GetConstraintsCount()
		{
			int num = 0;
			RuntimeStructs.MonoClass** ptr = this.value->constraints;
			while (ptr != null && *(IntPtr*)ptr != (IntPtr)((UIntPtr)0))
			{
				ptr += sizeof(RuntimeStructs.MonoClass*) / sizeof(RuntimeStructs.MonoClass*);
				num++;
			}
			return num;
		}

		// Token: 0x040000F8 RID: 248
		private unsafe RuntimeStructs.GenericParamInfo* value;
	}
}
