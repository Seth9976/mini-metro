using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002F7 RID: 759
	internal static class StyleValueFunctionExtension
	{
		// Token: 0x06001569 RID: 5481 RVA: 0x0005BFF0 File Offset: 0x0005A1F0
		public static string ToUssString(this StyleValueFunction svf)
		{
			string text;
			switch (svf)
			{
			case StyleValueFunction.Var:
				text = "var";
				break;
			case StyleValueFunction.Env:
				text = "env";
				break;
			case StyleValueFunction.LinearGradient:
				text = "linear-gradient";
				break;
			default:
				throw new ArgumentOutOfRangeException("svf", svf, "Unknown StyleValueFunction");
			}
			return text;
		}
	}
}
