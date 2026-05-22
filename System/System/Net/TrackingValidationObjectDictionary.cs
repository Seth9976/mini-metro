using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace System.Net
{
	// Token: 0x020003FC RID: 1020
	internal sealed class TrackingValidationObjectDictionary : StringDictionary
	{
		// Token: 0x06001A4A RID: 6730 RVA: 0x00069DD3 File Offset: 0x00067FD3
		internal TrackingValidationObjectDictionary(Dictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue> validators)
		{
			this.IsChanged = false;
			this._validators = validators;
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00069DEC File Offset: 0x00067FEC
		private void PersistValue(string key, string value, bool addValue)
		{
			key = key.ToLowerInvariant();
			if (!string.IsNullOrEmpty(value))
			{
				TrackingValidationObjectDictionary.ValidateAndParseValue validateAndParseValue;
				if (this._validators != null && this._validators.TryGetValue(key, out validateAndParseValue))
				{
					object obj = validateAndParseValue(value);
					if (this._internalObjects == null)
					{
						this._internalObjects = new Dictionary<string, object>();
					}
					if (addValue)
					{
						this._internalObjects.Add(key, obj);
						base.Add(key, obj.ToString());
					}
					else
					{
						this._internalObjects[key] = obj;
						base[key] = obj.ToString();
					}
				}
				else if (addValue)
				{
					base.Add(key, value);
				}
				else
				{
					base[key] = value;
				}
				this.IsChanged = true;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x00069E96 File Offset: 0x00068096
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x00069E9E File Offset: 0x0006809E
		internal bool IsChanged { get; set; }

		// Token: 0x06001A4E RID: 6734 RVA: 0x00069EA8 File Offset: 0x000680A8
		internal object InternalGet(string key)
		{
			object obj;
			if (this._internalObjects != null && this._internalObjects.TryGetValue(key, out obj))
			{
				return obj;
			}
			return base[key];
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00069ED6 File Offset: 0x000680D6
		internal void InternalSet(string key, object value)
		{
			if (this._internalObjects == null)
			{
				this._internalObjects = new Dictionary<string, object>();
			}
			this._internalObjects[key] = value;
			base[key] = value.ToString();
			this.IsChanged = true;
		}

		// Token: 0x1700057A RID: 1402
		public override string this[string key]
		{
			get
			{
				return base[key];
			}
			set
			{
				this.PersistValue(key, value, false);
			}
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00069F17 File Offset: 0x00068117
		public override void Add(string key, string value)
		{
			this.PersistValue(key, value, true);
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00069F22 File Offset: 0x00068122
		public override void Clear()
		{
			if (this._internalObjects != null)
			{
				this._internalObjects.Clear();
			}
			base.Clear();
			this.IsChanged = true;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x00069F44 File Offset: 0x00068144
		public override void Remove(string key)
		{
			if (this._internalObjects != null)
			{
				this._internalObjects.Remove(key);
			}
			base.Remove(key);
			this.IsChanged = true;
		}

		// Token: 0x04000F31 RID: 3889
		private readonly Dictionary<string, TrackingValidationObjectDictionary.ValidateAndParseValue> _validators;

		// Token: 0x04000F32 RID: 3890
		private Dictionary<string, object> _internalObjects;

		// Token: 0x020003FD RID: 1021
		// (Invoke) Token: 0x06001A56 RID: 6742
		internal delegate object ValidateAndParseValue(object valueToValidate);
	}
}
