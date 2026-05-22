using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200010E RID: 270
	[RequiredByNativeCode(GenerateProxy = true)]
	[NativeHeader("Runtime/Mono/AssemblyFullName.h")]
	internal struct AssemblyVersion
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x0000E70C File Offset: 0x0000C90C
		public static bool operator ==(AssemblyVersion lhs, AssemblyVersion rhs)
		{
			return lhs.major == rhs.major && lhs.minor == rhs.minor && lhs.build == rhs.build && lhs.revision == rhs.revision;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0000E75C File Offset: 0x0000C95C
		public override string ToString()
		{
			return string.Format("{0}.{1}.{2}.{3}", new object[] { this.major, this.minor, this.build, this.revision });
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
		public override bool Equals(object other)
		{
			if (other is AssemblyVersion)
			{
				AssemblyVersion assemblyVersion = (AssemblyVersion)other;
				if (this.major == assemblyVersion.major && this.minor == assemblyVersion.minor && this.build == assemblyVersion.build)
				{
					return this.revision == assemblyVersion.revision;
				}
			}
			return false;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0000E814 File Offset: 0x0000CA14
		public override int GetHashCode()
		{
			return HashCode.Combine<ushort, ushort, ushort, ushort>(this.major, this.minor, this.build, this.revision);
		}

		// Token: 0x040004A6 RID: 1190
		public ushort major;

		// Token: 0x040004A7 RID: 1191
		public ushort minor;

		// Token: 0x040004A8 RID: 1192
		public ushort build;

		// Token: 0x040004A9 RID: 1193
		public ushort revision;
	}
}
