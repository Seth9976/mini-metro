using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000185 RID: 389
	internal sealed class RegexCode
	{
		// Token: 0x06000856 RID: 2134 RVA: 0x00026060 File Offset: 0x00024260
		public RegexCode(int[] codes, List<string> stringlist, int trackcount, Hashtable caps, int capsize, RegexBoyerMoore bmPrefix, RegexPrefix? fcPrefix, int anchors, bool rightToLeft)
		{
			this.Codes = codes;
			this.Strings = stringlist.ToArray();
			this.TrackCount = trackcount;
			this.Caps = caps;
			this.CapSize = capsize;
			this.BMPrefix = bmPrefix;
			this.FCPrefix = fcPrefix;
			this.Anchors = anchors;
			this.RightToLeft = rightToLeft;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x000260C0 File Offset: 0x000242C0
		public static bool OpcodeBacktracks(int Op)
		{
			Op &= 63;
			switch (Op)
			{
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 38:
				return true;
			}
			return false;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00026170 File Offset: 0x00024370
		public static int OpcodeSize(int opcode)
		{
			opcode &= 63;
			switch (opcode)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 28:
			case 29:
			case 32:
				return 3;
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 37:
			case 38:
			case 39:
				return 2;
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 30:
			case 31:
			case 33:
			case 34:
			case 35:
			case 36:
			case 40:
			case 41:
			case 42:
				return 1;
			default:
				throw new ArgumentException(SR.Format("Unexpected opcode in regular expression generation: {0}.", opcode.ToString(CultureInfo.CurrentCulture)));
			}
		}

		// Token: 0x04000645 RID: 1605
		public const int Onerep = 0;

		// Token: 0x04000646 RID: 1606
		public const int Notonerep = 1;

		// Token: 0x04000647 RID: 1607
		public const int Setrep = 2;

		// Token: 0x04000648 RID: 1608
		public const int Oneloop = 3;

		// Token: 0x04000649 RID: 1609
		public const int Notoneloop = 4;

		// Token: 0x0400064A RID: 1610
		public const int Setloop = 5;

		// Token: 0x0400064B RID: 1611
		public const int Onelazy = 6;

		// Token: 0x0400064C RID: 1612
		public const int Notonelazy = 7;

		// Token: 0x0400064D RID: 1613
		public const int Setlazy = 8;

		// Token: 0x0400064E RID: 1614
		public const int One = 9;

		// Token: 0x0400064F RID: 1615
		public const int Notone = 10;

		// Token: 0x04000650 RID: 1616
		public const int Set = 11;

		// Token: 0x04000651 RID: 1617
		public const int Multi = 12;

		// Token: 0x04000652 RID: 1618
		public const int Ref = 13;

		// Token: 0x04000653 RID: 1619
		public const int Bol = 14;

		// Token: 0x04000654 RID: 1620
		public const int Eol = 15;

		// Token: 0x04000655 RID: 1621
		public const int Boundary = 16;

		// Token: 0x04000656 RID: 1622
		public const int Nonboundary = 17;

		// Token: 0x04000657 RID: 1623
		public const int Beginning = 18;

		// Token: 0x04000658 RID: 1624
		public const int Start = 19;

		// Token: 0x04000659 RID: 1625
		public const int EndZ = 20;

		// Token: 0x0400065A RID: 1626
		public const int End = 21;

		// Token: 0x0400065B RID: 1627
		public const int Nothing = 22;

		// Token: 0x0400065C RID: 1628
		public const int Lazybranch = 23;

		// Token: 0x0400065D RID: 1629
		public const int Branchmark = 24;

		// Token: 0x0400065E RID: 1630
		public const int Lazybranchmark = 25;

		// Token: 0x0400065F RID: 1631
		public const int Nullcount = 26;

		// Token: 0x04000660 RID: 1632
		public const int Setcount = 27;

		// Token: 0x04000661 RID: 1633
		public const int Branchcount = 28;

		// Token: 0x04000662 RID: 1634
		public const int Lazybranchcount = 29;

		// Token: 0x04000663 RID: 1635
		public const int Nullmark = 30;

		// Token: 0x04000664 RID: 1636
		public const int Setmark = 31;

		// Token: 0x04000665 RID: 1637
		public const int Capturemark = 32;

		// Token: 0x04000666 RID: 1638
		public const int Getmark = 33;

		// Token: 0x04000667 RID: 1639
		public const int Setjump = 34;

		// Token: 0x04000668 RID: 1640
		public const int Backjump = 35;

		// Token: 0x04000669 RID: 1641
		public const int Forejump = 36;

		// Token: 0x0400066A RID: 1642
		public const int Testref = 37;

		// Token: 0x0400066B RID: 1643
		public const int Goto = 38;

		// Token: 0x0400066C RID: 1644
		public const int Prune = 39;

		// Token: 0x0400066D RID: 1645
		public const int Stop = 40;

		// Token: 0x0400066E RID: 1646
		public const int ECMABoundary = 41;

		// Token: 0x0400066F RID: 1647
		public const int NonECMABoundary = 42;

		// Token: 0x04000670 RID: 1648
		public const int Mask = 63;

		// Token: 0x04000671 RID: 1649
		public const int Rtl = 64;

		// Token: 0x04000672 RID: 1650
		public const int Back = 128;

		// Token: 0x04000673 RID: 1651
		public const int Back2 = 256;

		// Token: 0x04000674 RID: 1652
		public const int Ci = 512;

		// Token: 0x04000675 RID: 1653
		public readonly int[] Codes;

		// Token: 0x04000676 RID: 1654
		public readonly string[] Strings;

		// Token: 0x04000677 RID: 1655
		public readonly int TrackCount;

		// Token: 0x04000678 RID: 1656
		public readonly Hashtable Caps;

		// Token: 0x04000679 RID: 1657
		public readonly int CapSize;

		// Token: 0x0400067A RID: 1658
		public readonly RegexPrefix? FCPrefix;

		// Token: 0x0400067B RID: 1659
		public readonly RegexBoyerMoore BMPrefix;

		// Token: 0x0400067C RID: 1660
		public readonly int Anchors;

		// Token: 0x0400067D RID: 1661
		public readonly bool RightToLeft;
	}
}
