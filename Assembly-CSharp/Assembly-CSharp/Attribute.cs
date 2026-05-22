using System;
using Metro;

// Token: 0x020000B8 RID: 184
public class Attribute
{
	// Token: 0x060005C3 RID: 1475 RVA: 0x00016DBC File Offset: 0x00014FBC
	public bool GetBool(AudioLoadout loadout = null)
	{
		if (this.type == global::Attribute.ValueType.BOOLEAN)
		{
			return (bool)this.val;
		}
		if (this.type == global::Attribute.ValueType.STRING && loadout != null)
		{
			global::Attribute constant = loadout.GetConstant(this.GetString(null));
			if (constant != null)
			{
				return constant.GetBool(null);
			}
		}
		Debug.Log("GetFloat() failed for attribute {0}.", new object[] { this });
		Debug.Assert(false);
		return false;
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x00016E20 File Offset: 0x00015020
	public int GetInt(AudioLoadout loadout = null)
	{
		if (this.type == global::Attribute.ValueType.INTEGER)
		{
			return (int)this.val;
		}
		if (this.type == global::Attribute.ValueType.STRING && loadout != null)
		{
			global::Attribute constant = loadout.GetConstant(this.GetString(null));
			if (constant != null)
			{
				return constant.GetInt(null);
			}
		}
		Debug.Log("GetInt() failed for attribute {0}.", new object[] { this });
		Debug.Assert(false);
		return 0;
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00016E84 File Offset: 0x00015084
	public int[] GetIntArray(AudioLoadout loadout = null)
	{
		if (this.type == global::Attribute.ValueType.INTEGER_ARRAY)
		{
			return this.val as int[];
		}
		if (this.type == global::Attribute.ValueType.INTEGER)
		{
			return new int[] { this.GetInt(null) };
		}
		if (this.type == global::Attribute.ValueType.STRING && loadout != null)
		{
			global::Attribute constant = loadout.GetConstant(this.GetString(null));
			if (constant != null)
			{
				return constant.GetIntArray(null);
			}
		}
		Debug.Assert(false);
		Debug.Log("GetIntArray() failed for attribute {0}.", new object[] { this });
		return null;
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x00016F00 File Offset: 0x00015100
	public float GetFloat(AudioLoadout loadout = null)
	{
		if (this.type == global::Attribute.ValueType.FLOAT)
		{
			return (float)this.val;
		}
		if (this.type == global::Attribute.ValueType.INTEGER)
		{
			return (float)this.GetInt(null);
		}
		if (this.type == global::Attribute.ValueType.STRING && loadout != null)
		{
			global::Attribute constant = loadout.GetConstant(this.GetString(null));
			if (constant != null)
			{
				return constant.GetFloat(null);
			}
		}
		Debug.Log("GetFloat() failed for attribute {0}.", new object[] { this });
		Debug.Assert(false);
		return 0f;
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x00016F78 File Offset: 0x00015178
	public float[] GetFloatArray(AudioLoadout loadout = null)
	{
		if (this.type == global::Attribute.ValueType.FLOAT_ARRAY)
		{
			return this.val as float[];
		}
		if (this.type == global::Attribute.ValueType.FLOAT)
		{
			return new float[] { this.GetFloat(null) };
		}
		if (this.type == global::Attribute.ValueType.INTEGER_ARRAY)
		{
			int[] array = this.val as int[];
			float[] array2 = new float[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = (float)array[i];
			}
			return array2;
		}
		if (this.type == global::Attribute.ValueType.INTEGER)
		{
			return new float[] { (float)this.GetInt(null) };
		}
		if (this.type == global::Attribute.ValueType.STRING && loadout != null)
		{
			global::Attribute constant = loadout.GetConstant(this.GetString(null));
			if (constant != null)
			{
				return constant.GetFloatArray(null);
			}
		}
		Debug.Assert(false);
		Debug.Log("GetFloatArray() failed for attribute {0}.", new object[] { this });
		return null;
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00017044 File Offset: 0x00015244
	public string GetString(AudioLoadout loadout = null)
	{
		if (this.type == global::Attribute.ValueType.STRING)
		{
			if (loadout != null)
			{
				global::Attribute constant = loadout.GetConstant(this.GetString(null));
				if (constant != null)
				{
					return constant.GetString(null);
				}
			}
			return this.val as string;
		}
		Debug.Log("GetString() failed for attribute {0}.", new object[] { this });
		Debug.Assert(false);
		return null;
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x000170A0 File Offset: 0x000152A0
	public string[] GetStringArray(AudioLoadout loadout = null)
	{
		if (this.type == global::Attribute.ValueType.STRING_ARRAY)
		{
			return this.val as string[];
		}
		if (this.type == global::Attribute.ValueType.STRING)
		{
			if (loadout != null)
			{
				global::Attribute constant = loadout.GetConstant(this.GetString(null));
				if (constant != null)
				{
					return constant.GetStringArray(null);
				}
			}
			return new string[] { this.GetString(null) };
		}
		Debug.Log("GetFloat() failed for attribute {0}.", new object[] { this });
		Debug.Assert(false);
		return null;
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00017113 File Offset: 0x00015313
	public override string ToString()
	{
		return string.Format("[Attribute Type={0}, Value={1}]", this.type, this.val);
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x00017130 File Offset: 0x00015330
	public static global::Attribute FromJSON(object jsonAttribute)
	{
		if (jsonAttribute == null)
		{
			return null;
		}
		global::Attribute attribute = new global::Attribute();
		if (jsonAttribute is bool)
		{
			attribute.type = global::Attribute.ValueType.BOOLEAN;
			attribute.val = (bool)jsonAttribute;
		}
		else if (jsonAttribute is long)
		{
			attribute.type = global::Attribute.ValueType.INTEGER;
			attribute.val = Convert.ToInt32((long)jsonAttribute);
		}
		else if (jsonAttribute is string)
		{
			attribute.type = global::Attribute.ValueType.STRING;
			attribute.val = string.Copy(jsonAttribute as string);
		}
		else
		{
			if (!(jsonAttribute is JSON.Array))
			{
				try
				{
					attribute.type = global::Attribute.ValueType.FLOAT;
					attribute.val = Convert.ToSingle(jsonAttribute);
				}
				catch
				{
					return null;
				}
				return attribute;
			}
			JSON.Array array = jsonAttribute as JSON.Array;
			if (array.Count <= 0)
			{
				return null;
			}
			if (array[0] is string)
			{
				attribute.type = global::Attribute.ValueType.STRING_ARRAY;
				string[] array2 = new string[array.Count];
				for (int i = 0; i < array.Count; i++)
				{
					array2[i] = array.GetString(i);
				}
				attribute.val = array2;
			}
			else
			{
				attribute.type = global::Attribute.ValueType.INTEGER_ARRAY;
				for (int j = 0; j < array.Count; j++)
				{
					if (!(array[j] is long))
					{
						attribute.type = global::Attribute.ValueType.FLOAT_ARRAY;
						break;
					}
				}
				if (attribute.type == global::Attribute.ValueType.INTEGER_ARRAY)
				{
					int[] array3 = new int[array.Count];
					for (int k = 0; k < array.Count; k++)
					{
						array3[k] = array.GetInt(k);
					}
					attribute.val = array3;
				}
				else
				{
					float[] array4 = new float[array.Count];
					for (int l = 0; l < array.Count; l++)
					{
						array4[l] = array.GetFloat(l);
					}
					attribute.val = array4;
				}
			}
		}
		return attribute;
	}

	// Token: 0x04000321 RID: 801
	private global::Attribute.ValueType type;

	// Token: 0x04000322 RID: 802
	private object val;

	// Token: 0x020000B9 RID: 185
	private enum ValueType
	{
		// Token: 0x04000324 RID: 804
		BOOLEAN,
		// Token: 0x04000325 RID: 805
		INTEGER,
		// Token: 0x04000326 RID: 806
		INTEGER_ARRAY,
		// Token: 0x04000327 RID: 807
		FLOAT,
		// Token: 0x04000328 RID: 808
		FLOAT_ARRAY,
		// Token: 0x04000329 RID: 809
		STRING,
		// Token: 0x0400032A RID: 810
		STRING_ARRAY
	}
}
