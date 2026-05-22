using System;
using System.Runtime.CompilerServices;

namespace Mono
{
	// Token: 0x02000031 RID: 49
	internal struct RuntimeClassHandle
	{
		// Token: 0x0600005D RID: 93 RVA: 0x00002744 File Offset: 0x00000944
		internal unsafe RuntimeClassHandle(RuntimeStructs.MonoClass* value)
		{
			this.value = value;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000274D File Offset: 0x0000094D
		internal unsafe RuntimeClassHandle(IntPtr ptr)
		{
			this.value = (RuntimeStructs.MonoClass*)(void*)ptr;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000275B File Offset: 0x0000095B
		internal unsafe RuntimeStructs.MonoClass* Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002764 File Offset: 0x00000964
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && this.value == ((RuntimeClassHandle)obj).Value;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000027AC File Offset: 0x000009AC
		public unsafe override int GetHashCode()
		{
			return ((IntPtr)((void*)this.value)).GetHashCode();
		}

		// Token: 0x06000062 RID: 98
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern IntPtr GetTypeFromClass(RuntimeStructs.MonoClass* klass);

		// Token: 0x06000063 RID: 99 RVA: 0x000027CC File Offset: 0x000009CC
		internal RuntimeTypeHandle GetTypeHandle()
		{
			return new RuntimeTypeHandle(RuntimeClassHandle.GetTypeFromClass(this.value));
		}

		// Token: 0x040000F6 RID: 246
		private unsafe RuntimeStructs.MonoClass* value;
	}
}
