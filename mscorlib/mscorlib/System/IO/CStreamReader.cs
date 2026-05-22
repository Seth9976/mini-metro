using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.IO
{
	// Token: 0x020007BB RID: 1979
	internal class CStreamReader : StreamReader
	{
		// Token: 0x060040A4 RID: 16548 RVA: 0x000F5718 File Offset: 0x000F3918
		public CStreamReader(Stream stream, Encoding encoding)
			: base(stream, encoding)
		{
			this.driver = (TermInfoDriver)ConsoleDriver.driver;
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x000F5734 File Offset: 0x000F3934
		public override int Peek()
		{
			try
			{
				return base.Peek();
			}
			catch (IOException)
			{
			}
			return -1;
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x000F5760 File Offset: 0x000F3960
		public override int Read()
		{
			try
			{
				return (int)Console.ReadKey().KeyChar;
			}
			catch (IOException)
			{
			}
			return -1;
		}

		// Token: 0x060040A7 RID: 16551 RVA: 0x000F5794 File Offset: 0x000F3994
		public override int Read([In] [Out] char[] dest, int index, int count)
		{
			if (dest == null)
			{
				throw new ArgumentNullException("dest");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", "< 0");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "< 0");
			}
			if (index > dest.Length - count)
			{
				throw new ArgumentException("index + count > dest.Length");
			}
			try
			{
				return this.driver.Read(dest, index, count);
			}
			catch (IOException)
			{
			}
			return 0;
		}

		// Token: 0x060040A8 RID: 16552 RVA: 0x000F5814 File Offset: 0x000F3A14
		public override string ReadLine()
		{
			try
			{
				return this.driver.ReadLine();
			}
			catch (IOException)
			{
			}
			return null;
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x000F5848 File Offset: 0x000F3A48
		public override string ReadToEnd()
		{
			try
			{
				return this.driver.ReadToEnd();
			}
			catch (IOException)
			{
			}
			return null;
		}

		// Token: 0x040021B8 RID: 8632
		private TermInfoDriver driver;
	}
}
