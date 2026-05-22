using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002FC RID: 764
	internal struct StyleVariable
	{
		// Token: 0x0600156D RID: 5485 RVA: 0x0005C0F1 File Offset: 0x0005A2F1
		public StyleVariable(string name, StyleSheet sheet, StyleValueHandle[] handles)
		{
			this.name = name;
			this.sheet = sheet;
			this.handles = handles;
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0005C10C File Offset: 0x0005A30C
		public override int GetHashCode()
		{
			int num = this.name.GetHashCode();
			num = (num * 397) ^ this.sheet.GetHashCode();
			return (num * 397) ^ this.handles.GetHashCode();
		}

		// Token: 0x04000AB8 RID: 2744
		public readonly string name;

		// Token: 0x04000AB9 RID: 2745
		public readonly StyleSheet sheet;

		// Token: 0x04000ABA RID: 2746
		public readonly StyleValueHandle[] handles;
	}
}
