using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200013B RID: 315
	[Serializable]
	internal sealed class OrdinalIgnoreCaseComparer : OrdinalComparer, ISerializable
	{
		// Token: 0x06000ABD RID: 2749 RVA: 0x0003163E File Offset: 0x0002F83E
		public OrdinalIgnoreCaseComparer()
			: base(true)
		{
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00031647 File Offset: 0x0002F847
		public override int Compare(string x, string y)
		{
			return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00031651 File Offset: 0x0002F851
		public override bool Equals(string x, string y)
		{
			return string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0003165B File Offset: 0x0002F85B
		public override int GetHashCode(string obj)
		{
			if (obj == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.obj);
			}
			return CompareInfo.GetIgnoreCaseHash(obj);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0003166C File Offset: 0x0002F86C
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(OrdinalComparer));
			info.AddValue("_ignoreCase", true);
		}
	}
}
