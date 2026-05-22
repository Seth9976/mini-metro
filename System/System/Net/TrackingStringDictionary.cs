using System;
using System.Collections.Specialized;

namespace System.Net
{
	// Token: 0x020003FB RID: 1019
	internal sealed class TrackingStringDictionary : StringDictionary
	{
		// Token: 0x06001A41 RID: 6721 RVA: 0x00069D14 File Offset: 0x00067F14
		internal TrackingStringDictionary()
			: this(false)
		{
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x00069D1D File Offset: 0x00067F1D
		internal TrackingStringDictionary(bool isReadOnly)
		{
			this._isReadOnly = isReadOnly;
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x00069D2C File Offset: 0x00067F2C
		// (set) Token: 0x06001A44 RID: 6724 RVA: 0x00069D34 File Offset: 0x00067F34
		internal bool IsChanged
		{
			get
			{
				return this._isChanged;
			}
			set
			{
				this._isChanged = value;
			}
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x00069D3D File Offset: 0x00067F3D
		public override void Add(string key, string value)
		{
			if (this._isReadOnly)
			{
				throw new InvalidOperationException("The collection is read-only.");
			}
			base.Add(key, value);
			this._isChanged = true;
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x00069D61 File Offset: 0x00067F61
		public override void Clear()
		{
			if (this._isReadOnly)
			{
				throw new InvalidOperationException("The collection is read-only.");
			}
			base.Clear();
			this._isChanged = true;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00069D83 File Offset: 0x00067F83
		public override void Remove(string key)
		{
			if (this._isReadOnly)
			{
				throw new InvalidOperationException("The collection is read-only.");
			}
			base.Remove(key);
			this._isChanged = true;
		}

		// Token: 0x17000578 RID: 1400
		public override string this[string key]
		{
			get
			{
				return base[key];
			}
			set
			{
				if (this._isReadOnly)
				{
					throw new InvalidOperationException("The collection is read-only.");
				}
				base[key] = value;
				this._isChanged = true;
			}
		}

		// Token: 0x04000F2F RID: 3887
		private readonly bool _isReadOnly;

		// Token: 0x04000F30 RID: 3888
		private bool _isChanged;
	}
}
