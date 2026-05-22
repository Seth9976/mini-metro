using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200000F RID: 15
	[NativeType(Header = "Modules/XR/Subsystems/Display/XRDisplaySubsystem.h")]
	[UsedByNativeCode]
	[NativeConditional("ENABLE_XR")]
	[NativeHeader("Modules/XR/XRPrefix.h")]
	public class XRDisplaySubsystem : IntegratedSubsystem<XRDisplaySubsystemDescriptor>
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002580 File Offset: 0x00000780
		[RequiredByNativeCode]
		private void InvokeDisplayFocusChanged(bool focus)
		{
			bool flag = this.displayFocusChanged != null;
			if (flag)
			{
				this.displayFocusChanged(focus);
			}
		}

		// Token: 0x04000043 RID: 67
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action<bool> displayFocusChanged;

		// Token: 0x02000010 RID: 16
		[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.bindings.h")]
		[NativeHeader("Runtime/Graphics/RenderTextureDesc.h")]
		[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
		public struct XRRenderPass
		{
			// Token: 0x04000044 RID: 68
			private IntPtr displaySubsystemInstance;

			// Token: 0x04000045 RID: 69
			public int renderPassIndex;

			// Token: 0x04000046 RID: 70
			public RenderTargetIdentifier renderTarget;

			// Token: 0x04000047 RID: 71
			public RenderTextureDescriptor renderTargetDesc;

			// Token: 0x04000048 RID: 72
			public bool hasMotionVectorPass;

			// Token: 0x04000049 RID: 73
			public RenderTargetIdentifier motionVectorRenderTarget;

			// Token: 0x0400004A RID: 74
			public RenderTextureDescriptor motionVectorRenderTargetDesc;

			// Token: 0x0400004B RID: 75
			public bool shouldFillOutDepth;

			// Token: 0x0400004C RID: 76
			public int cullingPassIndex;

			// Token: 0x0400004D RID: 77
			public IntPtr foveatedRenderingInfo;
		}

		// Token: 0x02000011 RID: 17
		[NativeHeader("Runtime/Graphics/RenderTexture.h")]
		[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.bindings.h")]
		public struct XRBlitParams
		{
			// Token: 0x0400004E RID: 78
			public RenderTexture srcTex;

			// Token: 0x0400004F RID: 79
			public int srcTexArraySlice;

			// Token: 0x04000050 RID: 80
			public Rect srcRect;

			// Token: 0x04000051 RID: 81
			public Rect destRect;

			// Token: 0x04000052 RID: 82
			public IntPtr foveatedRenderingInfo;

			// Token: 0x04000053 RID: 83
			public bool srcHdrEncoded;

			// Token: 0x04000054 RID: 84
			public ColorGamut srcHdrColorGamut;

			// Token: 0x04000055 RID: 85
			public int srcHdrMaxLuminance;
		}

		// Token: 0x02000012 RID: 18
		[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.bindings.h")]
		public struct XRMirrorViewBlitDesc
		{
			// Token: 0x04000056 RID: 86
			private IntPtr displaySubsystemInstance;

			// Token: 0x04000057 RID: 87
			public bool nativeBlitAvailable;

			// Token: 0x04000058 RID: 88
			public bool nativeBlitInvalidStates;

			// Token: 0x04000059 RID: 89
			public int blitParamsCount;
		}
	}
}
