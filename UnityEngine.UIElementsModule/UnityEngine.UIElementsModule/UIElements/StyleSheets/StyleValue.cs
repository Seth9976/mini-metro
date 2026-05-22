using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000411 RID: 1041
	[DebuggerDisplay("id = {id}, keyword = {keyword}, number = {number}, boolean = {boolean}, color = {color}, object = {resource}")]
	[StructLayout(2)]
	internal struct StyleValue
	{
		// Token: 0x04000FB1 RID: 4017
		[FieldOffset(0)]
		public StylePropertyId id;

		// Token: 0x04000FB2 RID: 4018
		[FieldOffset(4)]
		public StyleKeyword keyword;

		// Token: 0x04000FB3 RID: 4019
		[FieldOffset(8)]
		public float number;

		// Token: 0x04000FB4 RID: 4020
		[FieldOffset(8)]
		public Length length;

		// Token: 0x04000FB5 RID: 4021
		[FieldOffset(8)]
		public Color color;

		// Token: 0x04000FB6 RID: 4022
		[FieldOffset(8)]
		public GCHandle resource;

		// Token: 0x04000FB7 RID: 4023
		[FieldOffset(8)]
		public BackgroundPosition position;

		// Token: 0x04000FB8 RID: 4024
		[FieldOffset(8)]
		public BackgroundRepeat repeat;
	}
}
