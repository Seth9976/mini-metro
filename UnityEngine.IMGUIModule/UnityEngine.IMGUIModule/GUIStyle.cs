using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000017 RID: 23
	[RequiredByNativeCode]
	[NativeHeader("IMGUIScriptingClasses.h")]
	[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
	[Serializable]
	[StructLayout(0)]
	public sealed class GUIStyle
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D4 RID: 212
		// (set) Token: 0x060000D5 RID: 213
		[NativeProperty("Name", false, TargetType.Function)]
		internal extern string rawName
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D6 RID: 214
		[NativeProperty("m_FixedWidth", false, TargetType.Field)]
		public extern float fixedWidth
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000D7 RID: 215
		[NativeProperty("m_FixedHeight", false, TargetType.Field)]
		public extern float fixedHeight
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000D8 RID: 216
		[NativeProperty("m_StretchWidth", false, TargetType.Field)]
		public extern bool stretchWidth
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000D9 RID: 217
		// (set) Token: 0x060000DA RID: 218
		[NativeProperty("m_StretchHeight", false, TargetType.Field)]
		public extern bool stretchHeight
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060000DB RID: 219
		[FreeFunction(Name = "GUIStyle_Bindings::Internal_Create", IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Internal_Create(GUIStyle self);

		// Token: 0x060000DC RID: 220
		[FreeFunction(Name = "GUIStyle_Bindings::Internal_Destroy", IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_Destroy(IntPtr self);

		// Token: 0x060000DD RID: 221
		[FreeFunction(Name = "GUIStyle_Bindings::GetStyleStatePtr", IsThreadSafe = true, HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern IntPtr GetStyleStatePtr(int idx);

		// Token: 0x060000DE RID: 222
		[FreeFunction(Name = "GUIStyle_Bindings::GetRectOffsetPtr", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern IntPtr GetRectOffsetPtr(int idx);

		// Token: 0x060000DF RID: 223 RVA: 0x000054A4 File Offset: 0x000036A4
		[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw", HasExplicitThis = true)]
		private void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			this.Internal_Draw_Injected(ref screenRect, content, isHover, isActive, on, hasKeyboardFocus);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000054B6 File Offset: 0x000036B6
		[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw2", HasExplicitThis = true)]
		private void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on)
		{
			this.Internal_Draw2_Injected(ref position, content, controlID, on);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000054C4 File Offset: 0x000036C4
		[FreeFunction(Name = "GUIStyle_Bindings::SetMouseTooltip")]
		internal static void SetMouseTooltip(string tooltip, Rect screenRect)
		{
			GUIStyle.SetMouseTooltip_Injected(tooltip, ref screenRect);
		}

		// Token: 0x060000E2 RID: 226
		[FreeFunction(Name = "GUIStyle_Bindings::IsTooltipActive")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsTooltipActive(string tooltip);

		// Token: 0x060000E3 RID: 227
		[FreeFunction(Name = "GUIStyle::SetDefaultFont")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void SetDefaultFont(Font font);

		// Token: 0x060000E4 RID: 228 RVA: 0x000054CE File Offset: 0x000036CE
		public GUIStyle()
		{
			this.m_Ptr = GUIStyle.Internal_Create(this);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000054E4 File Offset: 0x000036E4
		protected override void Finalize()
		{
			try
			{
				bool flag = this.m_Ptr != IntPtr.Zero;
				if (flag)
				{
					GUIStyle.Internal_Destroy(this.m_Ptr);
					this.m_Ptr = IntPtr.Zero;
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000553C File Offset: 0x0000373C
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00005567 File Offset: 0x00003767
		public string name
		{
			get
			{
				string text;
				if ((text = this.m_Name) == null)
				{
					text = (this.m_Name = this.rawName);
				}
				return text;
			}
			set
			{
				this.m_Name = value;
				this.rawName = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000557C File Offset: 0x0000377C
		public GUIStyleState normal
		{
			get
			{
				GUIStyleState guistyleState;
				if ((guistyleState = this.m_Normal) == null)
				{
					guistyleState = (this.m_Normal = GUIStyleState.GetGUIStyleState(this, this.GetStyleStatePtr(0)));
				}
				return guistyleState;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000055B0 File Offset: 0x000037B0
		public RectOffset margin
		{
			get
			{
				RectOffset rectOffset;
				if ((rectOffset = this.m_Margin) == null)
				{
					rectOffset = (this.m_Margin = new RectOffset(this, this.GetRectOffsetPtr(1)));
				}
				return rectOffset;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000055E4 File Offset: 0x000037E4
		public RectOffset padding
		{
			get
			{
				RectOffset rectOffset;
				if ((rectOffset = this.m_Padding) == null)
				{
					rectOffset = (this.m_Padding = new RectOffset(this, this.GetRectOffsetPtr(2)));
				}
				return rectOffset;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005616 File Offset: 0x00003816
		public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			this.Draw(position, content, -1, isHover, isActive, on, hasKeyboardFocus);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000562A File Offset: 0x0000382A
		public void Draw(Rect position, GUIContent content, int controlID, bool on, bool hover)
		{
			this.Draw(position, content, controlID, hover, GUIUtility.hotControl == controlID, on, GUIUtility.HasKeyFocus(controlID));
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000564C File Offset: 0x0000384C
		private void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			bool flag = controlId == -1;
			if (flag)
			{
				this.Internal_Draw(position, content, isHover, isActive, on, hasKeyboardFocus);
			}
			else
			{
				this.Internal_Draw2(position, content, controlId, on);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00005683 File Offset: 0x00003883
		public static GUIStyle none
		{
			get
			{
				GUIStyle guistyle;
				if ((guistyle = GUIStyle.s_None) == null)
				{
					guistyle = (GUIStyle.s_None = new GUIStyle());
				}
				return guistyle;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000569C File Offset: 0x0000389C
		public override string ToString()
		{
			return UnityString.Format("GUIStyle '{0}'", new object[] { this.name });
		}

		// Token: 0x060000F1 RID: 241
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Internal_Draw_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus);

		// Token: 0x060000F2 RID: 242
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Internal_Draw2_Injected(ref Rect position, GUIContent content, int controlID, bool on);

		// Token: 0x060000F3 RID: 243
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetMouseTooltip_Injected(string tooltip, ref Rect screenRect);

		// Token: 0x04000097 RID: 151
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x04000098 RID: 152
		[NonSerialized]
		private GUIStyleState m_Normal;

		// Token: 0x04000099 RID: 153
		[NonSerialized]
		private GUIStyleState m_Hover;

		// Token: 0x0400009A RID: 154
		[NonSerialized]
		private GUIStyleState m_Active;

		// Token: 0x0400009B RID: 155
		[NonSerialized]
		private GUIStyleState m_Focused;

		// Token: 0x0400009C RID: 156
		[NonSerialized]
		private GUIStyleState m_OnNormal;

		// Token: 0x0400009D RID: 157
		[NonSerialized]
		private GUIStyleState m_OnHover;

		// Token: 0x0400009E RID: 158
		[NonSerialized]
		private GUIStyleState m_OnActive;

		// Token: 0x0400009F RID: 159
		[NonSerialized]
		private GUIStyleState m_OnFocused;

		// Token: 0x040000A0 RID: 160
		[NonSerialized]
		private RectOffset m_Border;

		// Token: 0x040000A1 RID: 161
		[NonSerialized]
		private RectOffset m_Padding;

		// Token: 0x040000A2 RID: 162
		[NonSerialized]
		private RectOffset m_Margin;

		// Token: 0x040000A3 RID: 163
		[NonSerialized]
		private RectOffset m_Overflow;

		// Token: 0x040000A4 RID: 164
		[NonSerialized]
		private string m_Name;

		// Token: 0x040000A5 RID: 165
		internal static bool showKeyboardFocus = true;

		// Token: 0x040000A6 RID: 166
		private static GUIStyle s_None;
	}
}
