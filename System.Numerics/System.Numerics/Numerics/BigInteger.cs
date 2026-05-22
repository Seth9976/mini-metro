using System;
using System.Globalization;

namespace System.Numerics
{
	/// <summary>Represents an arbitrarily large signed integer.</summary>
	// Token: 0x02000002 RID: 2
	[Serializable]
	public readonly struct BigInteger : IFormattable, IComparable, IComparable<BigInteger>, IEquatable<BigInteger>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure using a 32-bit signed integer value.</summary>
		/// <param name="value">A 32-bit signed integer.</param>
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public BigInteger(int value)
		{
			if (value == -2147483648)
			{
				this = BigInteger.s_bnMinInt;
				return;
			}
			this._sign = value;
			this._bits = null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure using a 64-bit signed integer value.</summary>
		/// <param name="value">A 64-bit signed integer.</param>
		// Token: 0x06000002 RID: 2 RVA: 0x00002074 File Offset: 0x00000274
		public BigInteger(long value)
		{
			if (-2147483648L < value && value <= 2147483647L)
			{
				this._sign = (int)value;
				this._bits = null;
				return;
			}
			if (value == -2147483648L)
			{
				this = BigInteger.s_bnMinInt;
				return;
			}
			ulong num;
			if (value < 0L)
			{
				num = (ulong)(-(ulong)value);
				this._sign = -1;
			}
			else
			{
				num = (ulong)value;
				this._sign = 1;
			}
			if (num <= (ulong)(-1))
			{
				this._bits = new uint[1];
				this._bits[0] = (uint)num;
				return;
			}
			this._bits = new uint[2];
			this._bits[0] = (uint)num;
			this._bits[1] = (uint)(num >> 32);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure using the values in a byte array.</summary>
		/// <param name="value">An array of byte values in little-endian order.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is null.</exception>
		// Token: 0x06000003 RID: 3 RVA: 0x00002114 File Offset: 0x00000314
		[CLSCompliant(false)]
		public BigInteger(byte[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this = new BigInteger(new ReadOnlySpan<byte>(value), false, false);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002134 File Offset: 0x00000334
		public unsafe BigInteger(ReadOnlySpan<byte> value, bool isUnsigned = false, bool isBigEndian = false)
		{
			int num = value.Length;
			bool flag;
			if (num > 0)
			{
				byte b = (isBigEndian ? (*value[0]) : (*value[num - 1]));
				flag = (b & 128) != 0 && !isUnsigned;
				if (b == 0)
				{
					if (isBigEndian)
					{
						int num2 = 1;
						while (num2 < num && *value[num2] == 0)
						{
							num2++;
						}
						value = value.Slice(num2);
						num = value.Length;
					}
					else
					{
						num -= 2;
						while (num >= 0 && *value[num] == 0)
						{
							num--;
						}
						num++;
					}
				}
			}
			else
			{
				flag = false;
			}
			if (num == 0)
			{
				this._sign = 0;
				this._bits = null;
				return;
			}
			if (num <= 4)
			{
				this._sign = (flag ? (-1) : 0);
				if (isBigEndian)
				{
					for (int i = 0; i < num; i++)
					{
						this._sign = (this._sign << 8) | (int)(*value[i]);
					}
				}
				else
				{
					for (int j = num - 1; j >= 0; j--)
					{
						this._sign = (this._sign << 8) | (int)(*value[j]);
					}
				}
				this._bits = null;
				if (this._sign < 0 && !flag)
				{
					this._bits = new uint[] { (uint)this._sign };
					this._sign = 1;
				}
				if (this._sign == -2147483648)
				{
					this = BigInteger.s_bnMinInt;
					return;
				}
			}
			else
			{
				int num3 = num % 4;
				int num4 = num / 4 + ((num3 == 0) ? 0 : 1);
				uint[] array = new uint[num4];
				int num5 = num - 1;
				int l;
				if (isBigEndian)
				{
					int k = num - 4;
					for (l = 0; l < num4 - ((num3 == 0) ? 0 : 1); l++)
					{
						for (int m = 0; m < 4; m++)
						{
							byte b2 = *value[k];
							array[l] = (array[l] << 8) | (uint)b2;
							k++;
						}
						k -= 8;
					}
				}
				else
				{
					int k = 3;
					for (l = 0; l < num4 - ((num3 == 0) ? 0 : 1); l++)
					{
						for (int n = 0; n < 4; n++)
						{
							byte b3 = *value[k];
							array[l] = (array[l] << 8) | (uint)b3;
							k--;
						}
						k += 8;
					}
				}
				if (num3 != 0)
				{
					if (flag)
					{
						array[num4 - 1] = uint.MaxValue;
					}
					if (isBigEndian)
					{
						for (int k = 0; k < num3; k++)
						{
							byte b4 = *value[k];
							array[l] = (array[l] << 8) | (uint)b4;
						}
					}
					else
					{
						for (int k = num5; k >= num - num3; k--)
						{
							byte b5 = *value[k];
							array[l] = (array[l] << 8) | (uint)b5;
						}
					}
				}
				if (flag)
				{
					NumericsHelpers.DangerousMakeTwosComplement(array);
					int num6 = array.Length - 1;
					while (num6 >= 0 && array[num6] == 0U)
					{
						num6--;
					}
					num6++;
					if (num6 == 1)
					{
						uint num7 = array[0];
						if (num7 == 1U)
						{
							this = BigInteger.s_bnMinusOneInt;
							return;
						}
						if (num7 == 2147483648U)
						{
							this = BigInteger.s_bnMinInt;
							return;
						}
						if (array[0] > 0U)
						{
							this._sign = (int)(uint.MaxValue * array[0]);
							this._bits = null;
							return;
						}
					}
					if (num6 != array.Length)
					{
						this._sign = -1;
						this._bits = new uint[num6];
						Array.Copy(array, 0, this._bits, 0, num6);
						return;
					}
					this._sign = -1;
					this._bits = array;
					return;
				}
				else
				{
					this._sign = 1;
					this._bits = array;
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002496 File Offset: 0x00000696
		internal BigInteger(int n, uint[] rgu)
		{
			this._sign = n;
			this._bits = rgu;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000024A8 File Offset: 0x000006A8
		internal BigInteger(uint[] value, bool negative)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num = value.Length;
			while (num > 0 && value[num - 1] == 0U)
			{
				num--;
			}
			if (num == 0)
			{
				this = BigInteger.s_bnZeroInt;
				return;
			}
			if (num == 1 && value[0] < 2147483648U)
			{
				this._sign = (int)(negative ? (-(int)value[0]) : value[0]);
				this._bits = null;
				if (this._sign == -2147483648)
				{
					this = BigInteger.s_bnMinInt;
					return;
				}
			}
			else
			{
				this._sign = (negative ? (-1) : 1);
				this._bits = new uint[num];
				Array.Copy(value, 0, this._bits, 0, num);
			}
		}

		/// <summary>Gets a value that represents the number negative one (-1).</summary>
		/// <returns>An integer whose value is negative one (-1).</returns>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000254F File Offset: 0x0000074F
		public static BigInteger MinusOne
		{
			get
			{
				return BigInteger.s_bnMinusOneInt;
			}
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.Numerics.BigInteger" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000008 RID: 8 RVA: 0x00002558 File Offset: 0x00000758
		public override int GetHashCode()
		{
			if (this._bits == null)
			{
				return this._sign;
			}
			int num = this._sign;
			int num2 = this._bits.Length;
			while (--num2 >= 0)
			{
				num = NumericsHelpers.CombineHash(num, (int)this._bits[num2]);
			}
			return num;
		}

		/// <summary>Returns a value that indicates whether the current instance and a specified object have the same value.</summary>
		/// <returns>true if the <paramref name="obj" /> parameter is a <see cref="T:System.Numerics.BigInteger" /> object or a type capable of implicit conversion to a <see cref="T:System.Numerics.BigInteger" /> value, and its value is equal to the value of the current <see cref="T:System.Numerics.BigInteger" /> object; otherwise, false.</returns>
		/// <param name="obj">The object to compare. </param>
		// Token: 0x06000009 RID: 9 RVA: 0x0000259E File Offset: 0x0000079E
		public override bool Equals(object obj)
		{
			return obj is BigInteger && this.Equals((BigInteger)obj);
		}

		/// <summary>Returns a value that indicates whether the current instance and a specified <see cref="T:System.Numerics.BigInteger" /> object have the same value.</summary>
		/// <returns>true if this <see cref="T:System.Numerics.BigInteger" /> object and <paramref name="other" /> have the same value; otherwise, false.</returns>
		/// <param name="other">The object to compare.</param>
		// Token: 0x0600000A RID: 10 RVA: 0x000025B8 File Offset: 0x000007B8
		public bool Equals(BigInteger other)
		{
			if (this._sign != other._sign)
			{
				return false;
			}
			if (this._bits == other._bits)
			{
				return true;
			}
			if (this._bits == null || other._bits == null)
			{
				return false;
			}
			int num = this._bits.Length;
			return num == other._bits.Length && BigInteger.GetDiffLength(this._bits, other._bits, num) == 0;
		}

		/// <summary>Compares this instance to a second <see cref="T:System.Numerics.BigInteger" /> and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified object.</summary>
		/// <returns>A signed integer value that indicates the relationship of this instance to <paramref name="other" />, as shown in the following table.Return valueDescriptionLess than zeroThe current instance is less than <paramref name="other" />.ZeroThe current instance equals <paramref name="other" />.Greater than zeroThe current instance is greater than <paramref name="other" />.</returns>
		/// <param name="other">The object to compare.</param>
		// Token: 0x0600000B RID: 11 RVA: 0x00002624 File Offset: 0x00000824
		public int CompareTo(BigInteger other)
		{
			if ((this._sign ^ other._sign) < 0)
			{
				if (this._sign >= 0)
				{
					return 1;
				}
				return -1;
			}
			else if (this._bits == null)
			{
				if (other._bits != null)
				{
					return -other._sign;
				}
				if (this._sign < other._sign)
				{
					return -1;
				}
				if (this._sign <= other._sign)
				{
					return 0;
				}
				return 1;
			}
			else
			{
				int num;
				int num2;
				if (other._bits == null || (num = this._bits.Length) > (num2 = other._bits.Length))
				{
					return this._sign;
				}
				if (num < num2)
				{
					return -this._sign;
				}
				int diffLength = BigInteger.GetDiffLength(this._bits, other._bits, num);
				if (diffLength == 0)
				{
					return 0;
				}
				if (this._bits[diffLength - 1] >= other._bits[diffLength - 1])
				{
					return this._sign;
				}
				return -this._sign;
			}
		}

		/// <summary>Compares this instance to a specified object and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified object.</summary>
		/// <returns>A signed integer that indicates the relationship of the current instance to the <paramref name="obj" /> parameter, as shown in the following table.Return valueDescriptionLess than zeroThe current instance is less than <paramref name="obj" />.ZeroThe current instance equals <paramref name="obj" />.Greater than zeroThe current instance is greater than <paramref name="obj" />, or the <paramref name="obj" /> parameter is null. </returns>
		/// <param name="obj">The object to compare.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="obj" /> is not a <see cref="T:System.Numerics.BigInteger" />. </exception>
		// Token: 0x0600000C RID: 12 RVA: 0x000026F5 File Offset: 0x000008F5
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is BigInteger))
			{
				throw new ArgumentException("The parameter must be a BigInteger.", "obj");
			}
			return this.CompareTo((BigInteger)obj);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002720 File Offset: 0x00000920
		public bool TryWriteBytes(Span<byte> destination, out int bytesWritten, bool isUnsigned = false, bool isBigEndian = false)
		{
			bytesWritten = 0;
			if (this.TryGetBytes(BigInteger.GetBytesMode.Span, destination, isUnsigned, isBigEndian, ref bytesWritten) == null)
			{
				bytesWritten = 0;
				return false;
			}
			return true;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002739 File Offset: 0x00000939
		internal bool TryWriteOrCountBytes(Span<byte> destination, out int bytesWritten, bool isUnsigned = false, bool isBigEndian = false)
		{
			bytesWritten = 0;
			return this.TryGetBytes(BigInteger.GetBytesMode.Span, destination, isUnsigned, isBigEndian, ref bytesWritten) != null;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002750 File Offset: 0x00000950
		private unsafe byte[] TryGetBytes(BigInteger.GetBytesMode mode, Span<byte> destination, bool isUnsigned, bool isBigEndian, ref int bytesWritten)
		{
			int sign = this._sign;
			if (sign == 0)
			{
				if (mode == BigInteger.GetBytesMode.AllocateArray)
				{
					return new byte[1];
				}
				if (mode == BigInteger.GetBytesMode.Count)
				{
					bytesWritten = 1;
					return null;
				}
				bytesWritten = 1;
				if (destination.Length != 0)
				{
					*destination[0] = 0;
					return BigInteger.s_success;
				}
				return null;
			}
			else
			{
				if (isUnsigned && sign < 0)
				{
					throw new OverflowException("Negative values do not have an unsigned representation.");
				}
				int num = 0;
				uint[] bits = this._bits;
				byte b;
				uint num2;
				if (bits == null)
				{
					b = ((sign < 0) ? byte.MaxValue : 0);
					num2 = (uint)sign;
				}
				else if (sign == -1)
				{
					b = byte.MaxValue;
					while (bits[num] == 0U)
					{
						num++;
					}
					num2 = ~bits[bits.Length - 1];
					if (bits.Length - 1 == num)
					{
						num2 += 1U;
					}
				}
				else
				{
					b = 0;
					num2 = bits[bits.Length - 1];
				}
				byte b2;
				int num3;
				if ((b2 = (byte)(num2 >> 24)) != b)
				{
					num3 = 3;
				}
				else if ((b2 = (byte)(num2 >> 16)) != b)
				{
					num3 = 2;
				}
				else if ((b2 = (byte)(num2 >> 8)) != b)
				{
					num3 = 1;
				}
				else
				{
					b2 = (byte)num2;
					num3 = 0;
				}
				bool flag = (b2 & 128) != (b & 128) && !isUnsigned;
				int num4 = num3 + 1 + (flag ? 1 : 0);
				if (bits != null)
				{
					num4 = checked(4 * (bits.Length - 1) + num4);
				}
				byte[] array;
				if (mode != BigInteger.GetBytesMode.AllocateArray)
				{
					if (mode == BigInteger.GetBytesMode.Count)
					{
						bytesWritten = num4;
						return null;
					}
					bytesWritten = num4;
					if (destination.Length < num4)
					{
						return null;
					}
					array = BigInteger.s_success;
				}
				else
				{
					destination = (array = new byte[num4]);
				}
				int num5 = (isBigEndian ? (num4 - 1) : 0);
				int num6 = (isBigEndian ? (-1) : 1);
				if (bits != null)
				{
					for (int i = 0; i < bits.Length - 1; i++)
					{
						uint num7 = bits[i];
						if (sign == -1)
						{
							num7 = ~num7;
							if (i <= num)
							{
								num7 += 1U;
							}
						}
						*destination[num5] = (byte)num7;
						num5 += num6;
						*destination[num5] = (byte)(num7 >> 8);
						num5 += num6;
						*destination[num5] = (byte)(num7 >> 16);
						num5 += num6;
						*destination[num5] = (byte)(num7 >> 24);
						num5 += num6;
					}
				}
				*destination[num5] = (byte)num2;
				if (num3 != 0)
				{
					num5 += num6;
					*destination[num5] = (byte)(num2 >> 8);
					if (num3 != 1)
					{
						num5 += num6;
						*destination[num5] = (byte)(num2 >> 16);
						if (num3 != 2)
						{
							num5 += num6;
							*destination[num5] = (byte)(num2 >> 24);
						}
					}
				}
				if (flag)
				{
					num5 += num6;
					*destination[num5] = b;
				}
				return array;
			}
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.Numerics.BigInteger" /> object to its equivalent string representation.</summary>
		/// <returns>The string representation of the current <see cref="T:System.Numerics.BigInteger" /> value.</returns>
		// Token: 0x06000010 RID: 16 RVA: 0x000029D2 File Offset: 0x00000BD2
		public override string ToString()
		{
			return BigNumber.FormatBigInteger(this, null, NumberFormatInfo.CurrentInfo);
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.Numerics.BigInteger" /> object to its equivalent string representation by using the specified format and culture-specific format information.</summary>
		/// <returns>The string representation of the current <see cref="T:System.Numerics.BigInteger" /> value as specified by the <paramref name="format" /> and <paramref name="provider" /> parameters.</returns>
		/// <param name="format">A standard or custom numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is not a valid format string.</exception>
		// Token: 0x06000011 RID: 17 RVA: 0x000029E5 File Offset: 0x00000BE5
		public string ToString(string format, IFormatProvider provider)
		{
			return BigNumber.FormatBigInteger(this, format, NumberFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000029FC File Offset: 0x00000BFC
		private static BigInteger Add(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign)
		{
			bool flag = leftBits == null;
			bool flag2 = rightBits == null;
			if (flag && flag2)
			{
				return (long)leftSign + (long)rightSign;
			}
			if (flag)
			{
				return new BigInteger(BigIntegerCalculator.Add(rightBits, NumericsHelpers.Abs(leftSign)), leftSign < 0);
			}
			if (flag2)
			{
				return new BigInteger(BigIntegerCalculator.Add(leftBits, NumericsHelpers.Abs(rightSign)), leftSign < 0);
			}
			if (leftBits.Length < rightBits.Length)
			{
				return new BigInteger(BigIntegerCalculator.Add(rightBits, leftBits), leftSign < 0);
			}
			return new BigInteger(BigIntegerCalculator.Add(leftBits, rightBits), leftSign < 0);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002A80 File Offset: 0x00000C80
		private static BigInteger Subtract(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign)
		{
			bool flag = leftBits == null;
			bool flag2 = rightBits == null;
			if (flag && flag2)
			{
				return (long)leftSign - (long)rightSign;
			}
			if (flag)
			{
				return new BigInteger(BigIntegerCalculator.Subtract(rightBits, NumericsHelpers.Abs(leftSign)), leftSign >= 0);
			}
			if (flag2)
			{
				return new BigInteger(BigIntegerCalculator.Subtract(leftBits, NumericsHelpers.Abs(rightSign)), leftSign < 0);
			}
			if (BigIntegerCalculator.Compare(leftBits, rightBits) < 0)
			{
				return new BigInteger(BigIntegerCalculator.Subtract(rightBits, leftBits), leftSign >= 0);
			}
			return new BigInteger(BigIntegerCalculator.Subtract(leftBits, rightBits), leftSign < 0);
		}

		/// <summary>Defines an implicit conversion of an unsigned byte to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		// Token: 0x06000014 RID: 20 RVA: 0x00002B0A File Offset: 0x00000D0A
		public static implicit operator BigInteger(byte value)
		{
			return new BigInteger((int)value);
		}

		/// <summary>Defines an implicit conversion of a signed 32-bit integer to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		// Token: 0x06000015 RID: 21 RVA: 0x00002B0A File Offset: 0x00000D0A
		public static implicit operator BigInteger(int value)
		{
			return new BigInteger(value);
		}

		/// <summary>Defines an implicit conversion of a signed 64-bit integer to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		// Token: 0x06000016 RID: 22 RVA: 0x00002B12 File Offset: 0x00000D12
		public static implicit operator BigInteger(long value)
		{
			return new BigInteger(value);
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a 32-bit signed integer value.</summary>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <param name="value">The value to convert to a 32-bit signed integer. </param>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Int32.MinValue" />.-or-<paramref name="value" /> is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000017 RID: 23 RVA: 0x00002B1C File Offset: 0x00000D1C
		public static explicit operator int(BigInteger value)
		{
			if (value._bits == null)
			{
				return value._sign;
			}
			if (value._bits.Length > 1)
			{
				throw new OverflowException("Value was either too large or too small for an Int32.");
			}
			if (value._sign > 0)
			{
				return checked((int)value._bits[0]);
			}
			if (value._bits[0] > 2147483648U)
			{
				throw new OverflowException("Value was either too large or too small for an Int32.");
			}
			return (int)(-(int)value._bits[0]);
		}

		/// <summary>Shifts a <see cref="T:System.Numerics.BigInteger" /> value a specified number of bits to the left.</summary>
		/// <returns>A value that has been shifted to the left by the specified number of bits.</returns>
		/// <param name="value">The value whose bits are to be shifted.</param>
		/// <param name="shift">The number of bits to shift <paramref name="value" /> to the left.</param>
		// Token: 0x06000018 RID: 24 RVA: 0x00002B84 File Offset: 0x00000D84
		public static BigInteger operator <<(BigInteger value, int shift)
		{
			if (shift == 0)
			{
				return value;
			}
			if (shift == -2147483648)
			{
				return value >> int.MaxValue >> 1;
			}
			if (shift < 0)
			{
				return value >> -shift;
			}
			int num = shift / 32;
			int num2 = shift - num * 32;
			uint[] array;
			int num3;
			bool partsForBitManipulation = BigInteger.GetPartsForBitManipulation(ref value, out array, out num3);
			uint[] array2 = new uint[num3 + num + 1];
			if (num2 == 0)
			{
				for (int i = 0; i < num3; i++)
				{
					array2[i + num] = array[i];
				}
			}
			else
			{
				int num4 = 32 - num2;
				uint num5 = 0U;
				int j;
				for (j = 0; j < num3; j++)
				{
					uint num6 = array[j];
					array2[j + num] = (num6 << num2) | num5;
					num5 = num6 >> num4;
				}
				array2[j + num] = num5;
			}
			return new BigInteger(array2, partsForBitManipulation);
		}

		/// <summary>Shifts a <see cref="T:System.Numerics.BigInteger" /> value a specified number of bits to the right.</summary>
		/// <returns>A value that has been shifted to the right by the specified number of bits.</returns>
		/// <param name="value">The value whose bits are to be shifted.</param>
		/// <param name="shift">The number of bits to shift <paramref name="value" /> to the right.</param>
		// Token: 0x06000019 RID: 25 RVA: 0x00002C50 File Offset: 0x00000E50
		public static BigInteger operator >>(BigInteger value, int shift)
		{
			if (shift == 0)
			{
				return value;
			}
			if (shift == -2147483648)
			{
				return value << int.MaxValue << 1;
			}
			if (shift < 0)
			{
				return value << -shift;
			}
			int num = shift / 32;
			int num2 = shift - num * 32;
			uint[] array;
			int num3;
			bool partsForBitManipulation = BigInteger.GetPartsForBitManipulation(ref value, out array, out num3);
			if (partsForBitManipulation)
			{
				if (shift >= 32 * num3)
				{
					return BigInteger.MinusOne;
				}
				uint[] array2 = new uint[num3];
				Array.Copy(array, 0, array2, 0, num3);
				array = array2;
				NumericsHelpers.DangerousMakeTwosComplement(array);
			}
			int num4 = num3 - num;
			if (num4 < 0)
			{
				num4 = 0;
			}
			uint[] array3 = new uint[num4];
			if (num2 == 0)
			{
				for (int i = num3 - 1; i >= num; i--)
				{
					array3[i - num] = array[i];
				}
			}
			else
			{
				int num5 = 32 - num2;
				uint num6 = 0U;
				for (int j = num3 - 1; j >= num; j--)
				{
					uint num7 = array[j];
					if (partsForBitManipulation && j == num3 - 1)
					{
						array3[j - num] = (num7 >> num2) | (uint.MaxValue << num5);
					}
					else
					{
						array3[j - num] = (num7 >> num2) | num6;
					}
					num6 = num7 << num5;
				}
			}
			if (partsForBitManipulation)
			{
				NumericsHelpers.DangerousMakeTwosComplement(array3);
			}
			return new BigInteger(array3, partsForBitManipulation);
		}

		/// <summary>Adds the values of two specified <see cref="T:System.Numerics.BigInteger" /> objects.</summary>
		/// <returns>The sum of <paramref name="left" /> and <paramref name="right" />.</returns>
		/// <param name="left">The first value to add.</param>
		/// <param name="right">The second value to add.</param>
		// Token: 0x0600001A RID: 26 RVA: 0x00002D7C File Offset: 0x00000F7C
		public static BigInteger operator +(BigInteger left, BigInteger right)
		{
			if (left._sign < 0 != right._sign < 0)
			{
				return BigInteger.Subtract(left._bits, left._sign, right._bits, -1 * right._sign);
			}
			return BigInteger.Add(left._bits, left._sign, right._bits, right._sign);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002DDC File Offset: 0x00000FDC
		private static bool GetPartsForBitManipulation(ref BigInteger x, out uint[] xd, out int xl)
		{
			if (x._bits == null)
			{
				if (x._sign < 0)
				{
					xd = new uint[] { (uint)(-(uint)x._sign) };
				}
				else
				{
					xd = new uint[] { (uint)x._sign };
				}
			}
			else
			{
				xd = x._bits;
			}
			xl = ((x._bits == null) ? 1 : x._bits.Length);
			return x._sign < 0;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002E48 File Offset: 0x00001048
		internal static int GetDiffLength(uint[] rgu1, uint[] rgu2, int cu)
		{
			int num = cu;
			while (--num >= 0)
			{
				if (rgu1[num] != rgu2[num])
				{
					return num + 1;
				}
			}
			return 0;
		}

		// Token: 0x04000001 RID: 1
		internal readonly int _sign;

		// Token: 0x04000002 RID: 2
		internal readonly uint[] _bits;

		// Token: 0x04000003 RID: 3
		private static readonly BigInteger s_bnMinInt = new BigInteger(-1, new uint[] { 2147483648U });

		// Token: 0x04000004 RID: 4
		private static readonly BigInteger s_bnOneInt = new BigInteger(1);

		// Token: 0x04000005 RID: 5
		private static readonly BigInteger s_bnZeroInt = new BigInteger(0);

		// Token: 0x04000006 RID: 6
		private static readonly BigInteger s_bnMinusOneInt = new BigInteger(-1);

		// Token: 0x04000007 RID: 7
		private static readonly byte[] s_success = Array.Empty<byte>();

		// Token: 0x02000003 RID: 3
		private enum GetBytesMode
		{
			// Token: 0x04000009 RID: 9
			AllocateArray,
			// Token: 0x0400000A RID: 10
			Count,
			// Token: 0x0400000B RID: 11
			Span
		}
	}
}
