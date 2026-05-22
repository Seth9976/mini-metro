using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003A1 RID: 929
	[VisibleToOtherModules(new string[] { "Unity.UIElements" })]
	[NativeHeader("ModuleOverrides/com.unity.ui/Core/Native/Renderer/UIRendererUtility.h")]
	internal class Utility
	{
		// Token: 0x060018D4 RID: 6356 RVA: 0x00068E6C File Offset: 0x0006706C
		public static void SetVectorArray<T>(MaterialPropertyBlock props, int name, NativeSlice<T> vector4s) where T : struct
		{
			int num = vector4s.Length * vector4s.Stride / 16;
			Utility.SetVectorArray(props, name, new IntPtr(vector4s.GetUnsafePtr<T>()), num);
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060018D5 RID: 6357 RVA: 0x00068EA4 File Offset: 0x000670A4
		// (remove) Token: 0x060018D6 RID: 6358 RVA: 0x00068ED8 File Offset: 0x000670D8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<bool> GraphicsResourcesRecreate;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060018D7 RID: 6359 RVA: 0x00068F0C File Offset: 0x0006710C
		// (remove) Token: 0x060018D8 RID: 6360 RVA: 0x00068F40 File Offset: 0x00067140
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action EngineUpdate;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060018D9 RID: 6361 RVA: 0x00068F74 File Offset: 0x00067174
		// (remove) Token: 0x060018DA RID: 6362 RVA: 0x00068FA8 File Offset: 0x000671A8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action FlushPendingResources;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060018DB RID: 6363 RVA: 0x00068FDC File Offset: 0x000671DC
		// (remove) Token: 0x060018DC RID: 6364 RVA: 0x00069010 File Offset: 0x00067210
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<Camera> RegisterIntermediateRenderers;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060018DD RID: 6365 RVA: 0x00069044 File Offset: 0x00067244
		// (remove) Token: 0x060018DE RID: 6366 RVA: 0x00069078 File Offset: 0x00067278
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<IntPtr> RenderNodeExecute;

		// Token: 0x060018DF RID: 6367 RVA: 0x000690AB File Offset: 0x000672AB
		[RequiredByNativeCode]
		internal static void RaiseGraphicsResourcesRecreate(bool recreate)
		{
			Action<bool> graphicsResourcesRecreate = Utility.GraphicsResourcesRecreate;
			if (graphicsResourcesRecreate != null)
			{
				graphicsResourcesRecreate(recreate);
			}
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x000690C0 File Offset: 0x000672C0
		[RequiredByNativeCode]
		internal static void RaiseEngineUpdate()
		{
			bool flag = Utility.EngineUpdate != null;
			if (flag)
			{
				Utility.EngineUpdate();
			}
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x000690E7 File Offset: 0x000672E7
		[RequiredByNativeCode]
		internal static void RaiseFlushPendingResources()
		{
			Action flushPendingResources = Utility.FlushPendingResources;
			if (flushPendingResources != null)
			{
				flushPendingResources();
			}
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x000690FB File Offset: 0x000672FB
		[RequiredByNativeCode]
		internal static void RaiseRegisterIntermediateRenderers(Camera camera)
		{
			Action<Camera> registerIntermediateRenderers = Utility.RegisterIntermediateRenderers;
			if (registerIntermediateRenderers != null)
			{
				registerIntermediateRenderers(camera);
			}
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00069110 File Offset: 0x00067310
		[RequiredByNativeCode]
		internal static void RaiseRenderNodeAdd(IntPtr userData)
		{
			Action<IntPtr> renderNodeAdd = Utility.RenderNodeAdd;
			if (renderNodeAdd != null)
			{
				renderNodeAdd(userData);
			}
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00069125 File Offset: 0x00067325
		[RequiredByNativeCode]
		internal static void RaiseRenderNodeExecute(IntPtr userData)
		{
			Action<IntPtr> renderNodeExecute = Utility.RenderNodeExecute;
			if (renderNodeExecute != null)
			{
				renderNodeExecute(userData);
			}
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x0006913A File Offset: 0x0006733A
		[RequiredByNativeCode]
		internal static void RaiseRenderNodeCleanup(IntPtr userData)
		{
			Action<IntPtr> renderNodeCleanup = Utility.RenderNodeCleanup;
			if (renderNodeCleanup != null)
			{
				renderNodeCleanup(userData);
			}
		}

		// Token: 0x060018E6 RID: 6374
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr AllocateBuffer(int elementCount, int elementStride, bool vertexBuffer);

		// Token: 0x060018E7 RID: 6375
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void FreeBuffer(IntPtr buffer);

		// Token: 0x060018E8 RID: 6376
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void UpdateBufferRanges(IntPtr buffer, IntPtr ranges, int rangeCount, int writeRangeStart, int writeRangeEnd);

		// Token: 0x060018E9 RID: 6377
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetVectorArray(MaterialPropertyBlock props, int name, IntPtr vector4s, int count);

		// Token: 0x060018EA RID: 6378
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr GetVertexDeclaration(VertexAttributeDescriptor[] vertexAttributes);

		// Token: 0x060018EB RID: 6379 RVA: 0x00069150 File Offset: 0x00067350
		public static void RegisterIntermediateRenderer(Camera camera, Material material, Matrix4x4 transform, Bounds aabb, int renderLayer, int shadowCasting, bool receiveShadows, int sameDistanceSortPriority, ulong sceneCullingMask, int rendererCallbackFlags, IntPtr userData, int userDataSize)
		{
			Utility.RegisterIntermediateRenderer_Injected(camera, material, ref transform, ref aabb, renderLayer, shadowCasting, receiveShadows, sameDistanceSortPriority, sceneCullingMask, rendererCallbackFlags, userData, userDataSize);
		}

		// Token: 0x060018EC RID: 6380
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void DrawRanges(IntPtr ib, IntPtr* vertexStreams, int streamCount, IntPtr ranges, int rangeCount, IntPtr vertexDecl);

		// Token: 0x060018ED RID: 6381
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetPropertyBlock(MaterialPropertyBlock props);

		// Token: 0x060018EE RID: 6382 RVA: 0x00069178 File Offset: 0x00067378
		[ThreadSafe]
		public static void SetScissorRect(RectInt scissorRect)
		{
			Utility.SetScissorRect_Injected(ref scissorRect);
		}

		// Token: 0x060018EF RID: 6383
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void DisableScissor();

		// Token: 0x060018F0 RID: 6384 RVA: 0x00069181 File Offset: 0x00067381
		[ThreadSafe]
		public static IntPtr CreateStencilState(StencilState stencilState)
		{
			return Utility.CreateStencilState_Injected(ref stencilState);
		}

		// Token: 0x060018F1 RID: 6385
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetStencilState(IntPtr stencilState, int stencilRef);

		// Token: 0x060018F2 RID: 6386
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool HasMappedBufferRange();

		// Token: 0x060018F3 RID: 6387
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern uint InsertCPUFence();

		// Token: 0x060018F4 RID: 6388
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool CPUFencePassed(uint fence);

		// Token: 0x060018F5 RID: 6389
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void WaitForCPUFencePassed(uint fence);

		// Token: 0x060018F6 RID: 6390
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SyncRenderThread();

		// Token: 0x060018F7 RID: 6391 RVA: 0x0006918C File Offset: 0x0006738C
		[ThreadSafe]
		public static RectInt GetActiveViewport()
		{
			RectInt rectInt;
			Utility.GetActiveViewport_Injected(out rectInt);
			return rectInt;
		}

		// Token: 0x060018F8 RID: 6392
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void ProfileDrawChainBegin();

		// Token: 0x060018F9 RID: 6393
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void ProfileDrawChainEnd();

		// Token: 0x060018FA RID: 6394
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void NotifyOfUIREvents(bool subscribe);

		// Token: 0x060018FB RID: 6395 RVA: 0x000691A4 File Offset: 0x000673A4
		[ThreadSafe]
		public static Matrix4x4 GetUnityProjectionMatrix()
		{
			Matrix4x4 matrix4x;
			Utility.GetUnityProjectionMatrix_Injected(out matrix4x);
			return matrix4x;
		}

		// Token: 0x060018FD RID: 6397
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void RegisterIntermediateRenderer_Injected(Camera camera, Material material, ref Matrix4x4 transform, ref Bounds aabb, int renderLayer, int shadowCasting, bool receiveShadows, int sameDistanceSortPriority, ulong sceneCullingMask, int rendererCallbackFlags, IntPtr userData, int userDataSize);

		// Token: 0x060018FE RID: 6398
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetScissorRect_Injected(ref RectInt scissorRect);

		// Token: 0x060018FF RID: 6399
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr CreateStencilState_Injected(ref StencilState stencilState);

		// Token: 0x06001900 RID: 6400
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetActiveViewport_Injected(out RectInt ret);

		// Token: 0x06001901 RID: 6401
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetUnityProjectionMatrix_Injected(out Matrix4x4 ret);

		// Token: 0x04000C9D RID: 3229
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<IntPtr> RenderNodeAdd;

		// Token: 0x04000C9F RID: 3231
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<IntPtr> RenderNodeCleanup;

		// Token: 0x04000CA0 RID: 3232
		private static ProfilerMarker s_MarkerRaiseEngineUpdate = new ProfilerMarker("UIR.RaiseEngineUpdate");

		// Token: 0x020003A2 RID: 930
		internal enum GPUBufferType
		{
			// Token: 0x04000CA2 RID: 3234
			Vertex,
			// Token: 0x04000CA3 RID: 3235
			Index
		}

		// Token: 0x020003A3 RID: 931
		public class GPUBuffer<T> : IDisposable where T : struct
		{
			// Token: 0x06001902 RID: 6402 RVA: 0x000691CA File Offset: 0x000673CA
			public GPUBuffer(int elementCount, Utility.GPUBufferType type)
			{
				this.elemCount = elementCount;
				this.elemStride = UnsafeUtility.SizeOf<T>();
				this.buffer = Utility.AllocateBuffer(elementCount, this.elemStride, type == Utility.GPUBufferType.Vertex);
			}

			// Token: 0x06001903 RID: 6403 RVA: 0x000691FC File Offset: 0x000673FC
			public void Dispose()
			{
				Utility.FreeBuffer(this.buffer);
			}

			// Token: 0x06001904 RID: 6404 RVA: 0x0006920B File Offset: 0x0006740B
			public void UpdateRanges(NativeSlice<GfxUpdateBufferRange> ranges, int rangesMin, int rangesMax)
			{
				Utility.UpdateBufferRanges(this.buffer, new IntPtr(ranges.GetUnsafePtr<GfxUpdateBufferRange>()), ranges.Length, rangesMin, rangesMax);
			}

			// Token: 0x170005CE RID: 1486
			// (get) Token: 0x06001905 RID: 6405 RVA: 0x00069230 File Offset: 0x00067430
			public int ElementStride
			{
				get
				{
					return this.elemStride;
				}
			}

			// Token: 0x170005CF RID: 1487
			// (get) Token: 0x06001906 RID: 6406 RVA: 0x00069248 File Offset: 0x00067448
			internal IntPtr BufferPointer
			{
				get
				{
					return this.buffer;
				}
			}

			// Token: 0x04000CA4 RID: 3236
			private IntPtr buffer;

			// Token: 0x04000CA5 RID: 3237
			private int elemCount;

			// Token: 0x04000CA6 RID: 3238
			private int elemStride;
		}
	}
}
