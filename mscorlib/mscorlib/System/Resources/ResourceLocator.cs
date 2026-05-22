using System;

namespace System.Resources
{
	// Token: 0x020005CC RID: 1484
	internal struct ResourceLocator
	{
		// Token: 0x06002C75 RID: 11381 RVA: 0x000ADAD2 File Offset: 0x000ABCD2
		internal ResourceLocator(int dataPos, object value)
		{
			this._dataPos = dataPos;
			this._value = value;
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06002C76 RID: 11382 RVA: 0x000ADAE2 File Offset: 0x000ABCE2
		internal int DataPosition
		{
			get
			{
				return this._dataPos;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06002C77 RID: 11383 RVA: 0x000ADAEA File Offset: 0x000ABCEA
		// (set) Token: 0x06002C78 RID: 11384 RVA: 0x000ADAF2 File Offset: 0x000ABCF2
		internal object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000ADAFB File Offset: 0x000ABCFB
		internal static bool CanCache(ResourceTypeCode value)
		{
			return value <= ResourceTypeCode.TimeSpan;
		}

		// Token: 0x0400173D RID: 5949
		internal object _value;

		// Token: 0x0400173E RID: 5950
		internal int _dataPos;
	}
}
