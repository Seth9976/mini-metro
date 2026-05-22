using System;
using System.Reflection;
using UnityEngine;

// Token: 0x020000A2 RID: 162
[Serializable]
public abstract class AGATFilter : ScriptableObject
{
	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x060004BA RID: 1210 RVA: 0x00014C02 File Offset: 0x00012E02
	public int SlotIndex
	{
		get
		{
			return this._slotIndex;
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060004BB RID: 1211 RVA: 0x00014C0A File Offset: 0x00012E0A
	// (set) Token: 0x060004BC RID: 1212 RVA: 0x00014C12 File Offset: 0x00012E12
	public bool Bypass
	{
		get
		{
			return this._bypass;
		}
		set
		{
			if (value == this._bypass)
			{
				return;
			}
			if (!value)
			{
				this.ResetFilter();
			}
			this._bypass = value;
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060004BD RID: 1213
	public abstract Type ControlInterfaceType { get; }

	// Token: 0x060004BE RID: 1214 RVA: 0x00014C2E File Offset: 0x00012E2E
	public virtual void InitFilter(int slotIndex)
	{
		this._slotIndex = slotIndex;
	}

	// Token: 0x060004BF RID: 1215
	public abstract void ResetFilter();

	// Token: 0x060004C0 RID: 1216
	public abstract bool ProcessChunk(float[] data, int fromIndex, int length, bool emptyData);

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060004C1 RID: 1217
	public abstract int NbOfFilterableChannels { get; }

	// Token: 0x060004C2 RID: 1218 RVA: 0x00014C38 File Offset: 0x00012E38
	public AGATFilter.FilterProperty[] GetFilterProperties()
	{
		PropertyInfo[] properties = this.ControlInterfaceType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
		AGATFilter.FilterProperty[] array = new AGATFilter.FilterProperty[properties.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new AGATFilter.FilterProperty(properties[i], this);
		}
		return array;
	}

	// Token: 0x040002AC RID: 684
	[SerializeField]
	private int _slotIndex = -1;

	// Token: 0x040002AD RID: 685
	[SerializeField]
	protected bool _bypass;

	// Token: 0x020000A3 RID: 163
	public class FilterProperty
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00014C86 File Offset: 0x00012E86
		public float CurrentValue
		{
			get
			{
				return this._currentValue;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00014C8E File Offset: 0x00012E8E
		public string LabelString
		{
			get
			{
				return this._labelString;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00014C96 File Offset: 0x00012E96
		public FloatPropertyRange Range
		{
			get
			{
				return this._range;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00014C9E File Offset: 0x00012E9E
		public bool IsGroupToggle
		{
			get
			{
				return this._isGroupToggle;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00014CA6 File Offset: 0x00012EA6
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00014CAE File Offset: 0x00012EAE
		public bool GroupToggleState { get; set; }

		// Token: 0x060004CA RID: 1226 RVA: 0x00014CB8 File Offset: 0x00012EB8
		public void SetValue(float val)
		{
			if (val != this._currentValue)
			{
				this._currentValue = val;
				this._info.SetValue(this._filter, val, null);
				this._labelString = this._info.Name + ": " + this._currentValue.ToString("0.00");
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00014D18 File Offset: 0x00012F18
		public void SetToggleValue(bool val)
		{
			if (val == this.GroupToggleState)
			{
				return;
			}
			this._info.SetValue(this._filter, val, null);
			this.GroupToggleState = val;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00014D44 File Offset: 0x00012F44
		public FilterProperty(PropertyInfo info, AGATFilter filterInstance)
		{
			this._info = info;
			object[] array = info.GetCustomAttributes(typeof(FloatPropertyRange), true);
			if (array.Length == 0)
			{
				array = info.GetCustomAttributes(typeof(ToggleGroupProperty), true);
				if (array.Length == 1)
				{
					this._isGroupToggle = true;
				}
			}
			else
			{
				this._range = (FloatPropertyRange)array[0];
			}
			object value = info.GetValue(filterInstance, null);
			if (value is float)
			{
				this._currentValue = (float)value;
				this._labelString = this._info.Name + ": " + this._currentValue.ToString("0.00");
			}
			else if (value is double)
			{
				this._currentValue = (float)((double)value);
				this._labelString = this._info.Name + ": " + this._currentValue.ToString("0.00");
			}
			else if (value is bool)
			{
				this.GroupToggleState = (bool)value;
				this._labelString = this._info.Name;
			}
			this._filter = filterInstance;
		}

		// Token: 0x040002AF RID: 687
		private PropertyInfo _info;

		// Token: 0x040002B0 RID: 688
		private FloatPropertyRange _range;

		// Token: 0x040002B1 RID: 689
		private float _currentValue;

		// Token: 0x040002B2 RID: 690
		private string _labelString;

		// Token: 0x040002B3 RID: 691
		private bool _isGroupToggle;

		// Token: 0x040002B4 RID: 692
		private AGATFilter _filter;
	}
}
