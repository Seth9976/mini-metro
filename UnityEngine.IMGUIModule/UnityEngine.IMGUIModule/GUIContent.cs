using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000B RID: 11
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeHeader("Modules/IMGUI/GUIContent.h")]
	[Serializable]
	[StructLayout(0)]
	public class GUIContent
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003C90 File Offset: 0x00001E90
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003CA8 File Offset: 0x00001EA8
		public string text
		{
			get
			{
				return this.m_Text;
			}
			set
			{
				bool flag = value == this.m_Text;
				if (!flag)
				{
					this.m_Text = value;
					Action onTextChanged = this.OnTextChanged;
					if (onTextChanged != null)
					{
						onTextChanged();
					}
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00003CE1 File Offset: 0x00001EE1
		public Texture image
		{
			set
			{
				this.m_Image = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003CEC File Offset: 0x00001EEC
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003D04 File Offset: 0x00001F04
		public string tooltip
		{
			get
			{
				return this.m_Tooltip;
			}
			set
			{
				this.m_Tooltip = value;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003D0E File Offset: 0x00001F0E
		public GUIContent()
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003D2E File Offset: 0x00001F2E
		public GUIContent(string text)
			: this(text, null, string.Empty)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003D3F File Offset: 0x00001F3F
		public GUIContent(string text, Texture image, string tooltip)
		{
			this.text = text;
			this.image = image;
			this.tooltip = tooltip;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003D78 File Offset: 0x00001F78
		internal static GUIContent Temp(string t)
		{
			GUIContent.s_Text.m_Text = t;
			GUIContent.s_Text.m_Tooltip = string.Empty;
			return GUIContent.s_Text;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003DAC File Offset: 0x00001FAC
		internal static void ClearStaticCache()
		{
			GUIContent.s_Text.m_Text = null;
			GUIContent.s_Text.m_Tooltip = string.Empty;
			GUIContent.s_Image.m_Image = null;
			GUIContent.s_Image.m_Tooltip = string.Empty;
			GUIContent.s_TextImage.m_Text = null;
			GUIContent.s_TextImage.m_Image = null;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003E04 File Offset: 0x00002004
		public override string ToString()
		{
			string text;
			if ((text = this.text) == null)
			{
				text = this.tooltip ?? base.ToString();
			}
			return text;
		}

		// Token: 0x04000049 RID: 73
		[SerializeField]
		private string m_Text = string.Empty;

		// Token: 0x0400004A RID: 74
		[SerializeField]
		private Texture m_Image;

		// Token: 0x0400004B RID: 75
		[SerializeField]
		private string m_Tooltip = string.Empty;

		// Token: 0x0400004C RID: 76
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action OnTextChanged;

		// Token: 0x0400004D RID: 77
		private static readonly GUIContent s_Text = new GUIContent();

		// Token: 0x0400004E RID: 78
		private static readonly GUIContent s_Image = new GUIContent();

		// Token: 0x0400004F RID: 79
		private static readonly GUIContent s_TextImage = new GUIContent();

		// Token: 0x04000050 RID: 80
		public static GUIContent none = new GUIContent("");
	}
}
