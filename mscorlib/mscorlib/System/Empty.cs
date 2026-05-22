using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200018C RID: 396
	[Serializable]
	internal sealed class Empty : ISerializable
	{
		// Token: 0x06000E67 RID: 3687 RVA: 0x00003C4D File Offset: 0x00001E4D
		private Empty()
		{
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0001C52F File Offset: 0x0001A72F
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0003D81F File Offset: 0x0003BA1F
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			UnitySerializationHolder.GetUnitySerializationInfo(info, 1, null, null);
		}

		// Token: 0x040005FE RID: 1534
		public static readonly Empty Value = new Empty();
	}
}
