using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using UnityEngine;

namespace Unity.Profiling
{
	// Token: 0x02000024 RID: 36
	public struct DebugScreenCapture
	{
		// Token: 0x17000005 RID: 5
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000025BF File Offset: 0x000007BF
		public NativeArray<byte> RawImageDataReference
		{
			[CompilerGenerated]
			set
			{
				this.<RawImageDataReference>k__BackingField = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000025C8 File Offset: 0x000007C8
		public TextureFormat ImageFormat
		{
			[CompilerGenerated]
			set
			{
				this.<ImageFormat>k__BackingField = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000025D1 File Offset: 0x000007D1
		public int Width
		{
			[CompilerGenerated]
			set
			{
				this.<Width>k__BackingField = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000025DA File Offset: 0x000007DA
		public int Height
		{
			[CompilerGenerated]
			set
			{
				this.<Height>k__BackingField = value;
			}
		}
	}
}
