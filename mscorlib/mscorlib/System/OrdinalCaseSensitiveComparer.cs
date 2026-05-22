using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	internal sealed class OrdinalCaseSensitiveComparer : OrdinalComparer, ISerializable
	{
		// Token: 0x06000AB8 RID: 2744 RVA: 0x000315F4 File Offset: 0x0002F7F4
		public OrdinalCaseSensitiveComparer()
			: base(false)
		{
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x000315FD File Offset: 0x0002F7FD
		public override int Compare(string x, string y)
		{
			return string.CompareOrdinal(x, y);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00031606 File Offset: 0x0002F806
		public override bool Equals(string x, string y)
		{
			return string.Equals(x, y);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0003160F File Offset: 0x0002F80F
		public override int GetHashCode(string obj)
		{
			if (obj == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.obj);
			}
			return obj.GetHashCode();
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00031620 File Offset: 0x0002F820
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(OrdinalComparer));
			info.AddValue("_ignoreCase", false);
		}
	}
}
