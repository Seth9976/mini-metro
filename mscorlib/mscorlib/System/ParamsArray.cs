using System;

namespace System
{
	// Token: 0x02000127 RID: 295
	internal readonly struct ParamsArray
	{
		// Token: 0x060009E6 RID: 2534 RVA: 0x0002E041 File Offset: 0x0002C241
		public ParamsArray(object arg0)
		{
			this._arg0 = arg0;
			this._arg1 = null;
			this._arg2 = null;
			this._args = ParamsArray.s_oneArgArray;
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0002E063 File Offset: 0x0002C263
		public ParamsArray(object arg0, object arg1)
		{
			this._arg0 = arg0;
			this._arg1 = arg1;
			this._arg2 = null;
			this._args = ParamsArray.s_twoArgArray;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0002E085 File Offset: 0x0002C285
		public ParamsArray(object arg0, object arg1, object arg2)
		{
			this._arg0 = arg0;
			this._arg1 = arg1;
			this._arg2 = arg2;
			this._args = ParamsArray.s_threeArgArray;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0002E0A8 File Offset: 0x0002C2A8
		public ParamsArray(object[] args)
		{
			int num = args.Length;
			this._arg0 = ((num > 0) ? args[0] : null);
			this._arg1 = ((num > 1) ? args[1] : null);
			this._arg2 = ((num > 2) ? args[2] : null);
			this._args = args;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x0002E0F0 File Offset: 0x0002C2F0
		public int Length
		{
			get
			{
				return this._args.Length;
			}
		}

		// Token: 0x170000B6 RID: 182
		public object this[int index]
		{
			get
			{
				if (index != 0)
				{
					return this.GetAtSlow(index);
				}
				return this._arg0;
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0002E10D File Offset: 0x0002C30D
		private object GetAtSlow(int index)
		{
			if (index == 1)
			{
				return this._arg1;
			}
			if (index == 2)
			{
				return this._arg2;
			}
			return this._args[index];
		}

		// Token: 0x04000466 RID: 1126
		private static readonly object[] s_oneArgArray = new object[1];

		// Token: 0x04000467 RID: 1127
		private static readonly object[] s_twoArgArray = new object[2];

		// Token: 0x04000468 RID: 1128
		private static readonly object[] s_threeArgArray = new object[3];

		// Token: 0x04000469 RID: 1129
		private readonly object _arg0;

		// Token: 0x0400046A RID: 1130
		private readonly object _arg1;

		// Token: 0x0400046B RID: 1131
		private readonly object _arg2;

		// Token: 0x0400046C RID: 1132
		private readonly object[] _args;
	}
}
