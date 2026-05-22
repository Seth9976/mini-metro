using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200018D RID: 397
	internal sealed class RegexNode
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x0002BD5C File Offset: 0x00029F5C
		public RegexNode(int type, RegexOptions options)
		{
			this.NType = type;
			this.Options = options;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0002BD72 File Offset: 0x00029F72
		public RegexNode(int type, RegexOptions options, char ch)
		{
			this.NType = type;
			this.Options = options;
			this.Ch = ch;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0002BD8F File Offset: 0x00029F8F
		public RegexNode(int type, RegexOptions options, string str)
		{
			this.NType = type;
			this.Options = options;
			this.Str = str;
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0002BDAC File Offset: 0x00029FAC
		public RegexNode(int type, RegexOptions options, int m)
		{
			this.NType = type;
			this.Options = options;
			this.M = m;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0002BDC9 File Offset: 0x00029FC9
		public RegexNode(int type, RegexOptions options, int m, int n)
		{
			this.NType = type;
			this.Options = options;
			this.M = m;
			this.N = n;
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0002BDEE File Offset: 0x00029FEE
		public bool UseOptionR()
		{
			return (this.Options & RegexOptions.RightToLeft) > RegexOptions.None;
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0002BDFC File Offset: 0x00029FFC
		public RegexNode ReverseLeft()
		{
			if (this.UseOptionR() && this.NType == 25 && this.Children != null)
			{
				this.Children.Reverse(0, this.Children.Count);
			}
			return this;
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0002BE30 File Offset: 0x0002A030
		private void MakeRep(int type, int min, int max)
		{
			this.NType += type - 9;
			this.M = min;
			this.N = max;
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0002BE54 File Offset: 0x0002A054
		private RegexNode Reduce()
		{
			int num = this.Type();
			RegexNode regexNode;
			if (num != 5 && num != 11)
			{
				switch (num)
				{
				case 24:
					return this.ReduceAlternation();
				case 25:
					return this.ReduceConcatenation();
				case 26:
				case 27:
					return this.ReduceRep();
				case 29:
					return this.ReduceGroup();
				}
				regexNode = this;
			}
			else
			{
				regexNode = this.ReduceSet();
			}
			return regexNode;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002BEC4 File Offset: 0x0002A0C4
		private RegexNode StripEnation(int emptyType)
		{
			int num = this.ChildCount();
			if (num == 0)
			{
				return new RegexNode(emptyType, this.Options);
			}
			if (num != 1)
			{
				return this;
			}
			return this.Child(0);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0002BEF8 File Offset: 0x0002A0F8
		private RegexNode ReduceGroup()
		{
			RegexNode regexNode = this;
			while (regexNode.Type() == 29)
			{
				regexNode = regexNode.Child(0);
			}
			return regexNode;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0002BF1C File Offset: 0x0002A11C
		private RegexNode ReduceRep()
		{
			RegexNode regexNode = this;
			int num = this.Type();
			int num2 = this.M;
			int num3 = this.N;
			while (regexNode.ChildCount() != 0)
			{
				RegexNode regexNode2 = regexNode.Child(0);
				if (regexNode2.Type() != num)
				{
					int num4 = regexNode2.Type();
					if ((num4 < 3 || num4 > 5 || num != 26) && (num4 < 6 || num4 > 8 || num != 27))
					{
						break;
					}
				}
				if ((regexNode.M == 0 && regexNode2.M > 1) || regexNode2.N < regexNode2.M * 2)
				{
					break;
				}
				regexNode = regexNode2;
				if (regexNode.M > 0)
				{
					num2 = (regexNode.M = ((2147483646 / regexNode.M < num2) ? int.MaxValue : (regexNode.M * num2)));
				}
				if (regexNode.N > 0)
				{
					num3 = (regexNode.N = ((2147483646 / regexNode.N < num3) ? int.MaxValue : (regexNode.N * num3)));
				}
			}
			if (num2 != 2147483647)
			{
				return regexNode;
			}
			return new RegexNode(22, this.Options);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0002C030 File Offset: 0x0002A230
		private RegexNode ReduceSet()
		{
			if (RegexCharClass.IsEmpty(this.Str))
			{
				this.NType = 22;
				this.Str = null;
			}
			else if (RegexCharClass.IsSingleton(this.Str))
			{
				this.Ch = RegexCharClass.SingletonChar(this.Str);
				this.Str = null;
				this.NType += -2;
			}
			else if (RegexCharClass.IsSingletonInverse(this.Str))
			{
				this.Ch = RegexCharClass.SingletonChar(this.Str);
				this.Str = null;
				this.NType += -1;
			}
			return this;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0002C0C8 File Offset: 0x0002A2C8
		private RegexNode ReduceAlternation()
		{
			if (this.Children == null)
			{
				return new RegexNode(22, this.Options);
			}
			bool flag = false;
			bool flag2 = false;
			RegexOptions regexOptions = RegexOptions.None;
			int i = 0;
			int num = 0;
			while (i < this.Children.Count)
			{
				RegexNode regexNode = this.Children[i];
				if (num < i)
				{
					this.Children[num] = regexNode;
				}
				if (regexNode.NType == 24)
				{
					for (int j = 0; j < regexNode.Children.Count; j++)
					{
						regexNode.Children[j].Next = this;
					}
					this.Children.InsertRange(i + 1, regexNode.Children);
					num--;
				}
				else if (regexNode.NType == 11 || regexNode.NType == 9)
				{
					RegexOptions regexOptions2 = regexNode.Options & (RegexOptions.IgnoreCase | RegexOptions.RightToLeft);
					if (regexNode.NType == 11)
					{
						if (!flag || regexOptions != regexOptions2 || flag2 || !RegexCharClass.IsMergeable(regexNode.Str))
						{
							flag = true;
							flag2 = !RegexCharClass.IsMergeable(regexNode.Str);
							regexOptions = regexOptions2;
							goto IL_01D0;
						}
					}
					else if (!flag || regexOptions != regexOptions2 || flag2)
					{
						flag = true;
						flag2 = false;
						regexOptions = regexOptions2;
						goto IL_01D0;
					}
					num--;
					RegexNode regexNode2 = this.Children[num];
					RegexCharClass regexCharClass;
					if (regexNode2.NType == 9)
					{
						regexCharClass = new RegexCharClass();
						regexCharClass.AddChar(regexNode2.Ch);
					}
					else
					{
						regexCharClass = RegexCharClass.Parse(regexNode2.Str);
					}
					if (regexNode.NType == 9)
					{
						regexCharClass.AddChar(regexNode.Ch);
					}
					else
					{
						RegexCharClass regexCharClass2 = RegexCharClass.Parse(regexNode.Str);
						regexCharClass.AddCharClass(regexCharClass2);
					}
					regexNode2.NType = 11;
					regexNode2.Str = regexCharClass.ToStringClass();
				}
				else if (regexNode.NType == 22)
				{
					num--;
				}
				else
				{
					flag = false;
					flag2 = false;
				}
				IL_01D0:
				i++;
				num++;
			}
			if (num < i)
			{
				this.Children.RemoveRange(num, i - num);
			}
			return this.StripEnation(22);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0002C2E4 File Offset: 0x0002A4E4
		private RegexNode ReduceConcatenation()
		{
			if (this.Children == null)
			{
				return new RegexNode(23, this.Options);
			}
			bool flag = false;
			RegexOptions regexOptions = RegexOptions.None;
			int i = 0;
			int num = 0;
			while (i < this.Children.Count)
			{
				RegexNode regexNode = this.Children[i];
				if (num < i)
				{
					this.Children[num] = regexNode;
				}
				if (regexNode.NType == 25 && (regexNode.Options & RegexOptions.RightToLeft) == (this.Options & RegexOptions.RightToLeft))
				{
					for (int j = 0; j < regexNode.Children.Count; j++)
					{
						regexNode.Children[j].Next = this;
					}
					this.Children.InsertRange(i + 1, regexNode.Children);
					num--;
				}
				else if (regexNode.NType == 12 || regexNode.NType == 9)
				{
					RegexOptions regexOptions2 = regexNode.Options & (RegexOptions.IgnoreCase | RegexOptions.RightToLeft);
					if (!flag || regexOptions != regexOptions2)
					{
						flag = true;
						regexOptions = regexOptions2;
					}
					else
					{
						RegexNode regexNode2 = this.Children[--num];
						if (regexNode2.NType == 9)
						{
							regexNode2.NType = 12;
							regexNode2.Str = Convert.ToString(regexNode2.Ch, CultureInfo.InvariantCulture);
						}
						if ((regexOptions2 & RegexOptions.RightToLeft) == RegexOptions.None)
						{
							if (regexNode.NType == 9)
							{
								RegexNode regexNode3 = regexNode2;
								regexNode3.Str += regexNode.Ch.ToString();
							}
							else
							{
								RegexNode regexNode4 = regexNode2;
								regexNode4.Str += regexNode.Str;
							}
						}
						else if (regexNode.NType == 9)
						{
							regexNode2.Str = regexNode.Ch.ToString() + regexNode2.Str;
						}
						else
						{
							regexNode2.Str = regexNode.Str + regexNode2.Str;
						}
					}
				}
				else if (regexNode.NType == 23)
				{
					num--;
				}
				else
				{
					flag = false;
				}
				i++;
				num++;
			}
			if (num < i)
			{
				this.Children.RemoveRange(num, i - num);
			}
			return this.StripEnation(23);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0002C4FC File Offset: 0x0002A6FC
		public RegexNode MakeQuantifier(bool lazy, int min, int max)
		{
			if (min == 0 && max == 0)
			{
				return new RegexNode(23, this.Options);
			}
			if (min == 1 && max == 1)
			{
				return this;
			}
			int ntype = this.NType;
			if (ntype - 9 <= 2)
			{
				this.MakeRep(lazy ? 6 : 3, min, max);
				return this;
			}
			RegexNode regexNode = new RegexNode(lazy ? 27 : 26, this.Options, min, max);
			regexNode.AddChild(this);
			return regexNode;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0002C564 File Offset: 0x0002A764
		public void AddChild(RegexNode newChild)
		{
			if (this.Children == null)
			{
				this.Children = new List<RegexNode>(4);
			}
			RegexNode regexNode = newChild.Reduce();
			this.Children.Add(regexNode);
			regexNode.Next = this;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0002C59F File Offset: 0x0002A79F
		public RegexNode Child(int i)
		{
			return this.Children[i];
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0002C5AD File Offset: 0x0002A7AD
		public int ChildCount()
		{
			if (this.Children != null)
			{
				return this.Children.Count;
			}
			return 0;
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0002C5C4 File Offset: 0x0002A7C4
		public int Type()
		{
			return this.NType;
		}

		// Token: 0x040006CC RID: 1740
		public int NType;

		// Token: 0x040006CD RID: 1741
		public List<RegexNode> Children;

		// Token: 0x040006CE RID: 1742
		public string Str;

		// Token: 0x040006CF RID: 1743
		public char Ch;

		// Token: 0x040006D0 RID: 1744
		public int M;

		// Token: 0x040006D1 RID: 1745
		public int N;

		// Token: 0x040006D2 RID: 1746
		public readonly RegexOptions Options;

		// Token: 0x040006D3 RID: 1747
		public RegexNode Next;
	}
}
