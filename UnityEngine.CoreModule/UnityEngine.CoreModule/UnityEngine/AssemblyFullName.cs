using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200010F RID: 271
	[RequiredByNativeCode(GenerateProxy = true)]
	[NativeHeader("Runtime/Mono/AssemblyFullName.h")]
	internal struct AssemblyFullName
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x0000E844 File Offset: 0x0000CA44
		public override bool Equals(object other)
		{
			if (other is AssemblyFullName)
			{
				AssemblyFullName assemblyFullName = (AssemblyFullName)other;
				if (this.Name == assemblyFullName.Name && this.Version == assemblyFullName.Version && this.PublicKeyToken == assemblyFullName.PublicKeyToken)
				{
					return this.Culture == assemblyFullName.Culture;
				}
			}
			return false;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		public override int GetHashCode()
		{
			return HashCode.Combine<string, AssemblyVersion, string, string>(this.Name, this.Version, this.PublicKeyToken, this.Culture);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0000E8E4 File Offset: 0x0000CAE4
		public override string ToString()
		{
			return string.Format("{0}, Version={1}, Culture={2}, PublicKeyToken={3}", new object[]
			{
				this.Name,
				this.Version,
				string.IsNullOrEmpty(this.Culture) ? "neutral" : this.Culture,
				this.PublicKeyToken
			});
		}

		// Token: 0x040004AA RID: 1194
		[NativeName("name")]
		public string Name;

		// Token: 0x040004AB RID: 1195
		[NativeName("version")]
		public AssemblyVersion Version;

		// Token: 0x040004AC RID: 1196
		[NativeName("publicKeyToken")]
		public string PublicKeyToken;

		// Token: 0x040004AD RID: 1197
		[NativeName("culture")]
		public string Culture;
	}
}
