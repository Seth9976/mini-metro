using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000016 RID: 22
	[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
	[Serializable]
	[StructLayout(0)]
	public sealed class GUIStyleState
	{
		// Token: 0x17000042 RID: 66
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005403 File Offset: 0x00003603
		[NativeProperty("textColor", false, TargetType.Field)]
		public Color textColor
		{
			set
			{
				this.set_textColor_Injected(ref value);
			}
		}

		// Token: 0x060000CD RID: 205
		[FreeFunction(Name = "GUIStyleState_Bindings::Init", IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Init();

		// Token: 0x060000CE RID: 206
		[FreeFunction(Name = "GUIStyleState_Bindings::Cleanup", IsThreadSafe = true, HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Cleanup();

		// Token: 0x060000CF RID: 207 RVA: 0x0000540D File Offset: 0x0000360D
		public GUIStyleState()
		{
			this.m_Ptr = GUIStyleState.Init();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005422 File Offset: 0x00003622
		private GUIStyleState(GUIStyle sourceStyle, IntPtr source)
		{
			this.m_SourceStyle = sourceStyle;
			this.m_Ptr = source;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000543C File Offset: 0x0000363C
		internal static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, IntPtr source)
		{
			return new GUIStyleState(sourceStyle, source);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005458 File Offset: 0x00003658
		protected override void Finalize()
		{
			try
			{
				bool flag = this.m_SourceStyle == null;
				if (flag)
				{
					this.Cleanup();
					this.m_Ptr = IntPtr.Zero;
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x060000D3 RID: 211
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_textColor_Injected(ref Color value);

		// Token: 0x04000095 RID: 149
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x04000096 RID: 150
		private readonly GUIStyle m_SourceStyle;
	}
}
