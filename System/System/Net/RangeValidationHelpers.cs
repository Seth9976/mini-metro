using System;

namespace System.Net
{
	// Token: 0x020003ED RID: 1005
	internal static class RangeValidationHelpers
	{
		// Token: 0x060019F2 RID: 6642 RVA: 0x00068A0C File Offset: 0x00066C0C
		public static bool ValidateRange(int actual, int fromAllowed, int toAllowed)
		{
			return actual >= fromAllowed && actual <= toAllowed;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00068A1C File Offset: 0x00066C1C
		public static void ValidateSegment(ArraySegment<byte> segment)
		{
			if (segment.Array == null)
			{
				throw new ArgumentNullException("segment");
			}
			if (segment.Offset < 0 || segment.Count < 0 || segment.Count > segment.Array.Length - segment.Offset)
			{
				throw new ArgumentOutOfRangeException("segment");
			}
		}
	}
}
