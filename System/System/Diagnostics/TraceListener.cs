using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	/// <summary>Provides the abstract base class for the listeners who monitor trace and debug output.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001AC RID: 428
	public abstract class TraceListener : MarshalByRefObject, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.TraceListener" /> class using the specified name as the listener.</summary>
		/// <param name="name">The name of the <see cref="T:System.Diagnostics.TraceListener" />. </param>
		// Token: 0x06000A08 RID: 2568 RVA: 0x00031900 File Offset: 0x0002FB00
		protected TraceListener(string name)
		{
			this.listenerName = name;
		}

		/// <summary>Gets the custom trace listener attributes defined in the application configuration file.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringDictionary" /> containing the custom attributes for the trace listener.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0003191D File Offset: 0x0002FB1D
		public StringDictionary Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new StringDictionary();
				}
				return this.attributes;
			}
		}

		/// <summary>Gets or sets a name for this <see cref="T:System.Diagnostics.TraceListener" />.</summary>
		/// <returns>A name for this <see cref="T:System.Diagnostics.TraceListener" />. The default is an empty string ("").</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00031938 File Offset: 0x0002FB38
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x0003194E File Offset: 0x0002FB4E
		public virtual string Name
		{
			get
			{
				if (this.listenerName != null)
				{
					return this.listenerName;
				}
				return "";
			}
			set
			{
				this.listenerName = value;
			}
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Diagnostics.TraceListener" />.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06000A0C RID: 2572 RVA: 0x00031957 File Offset: 0x0002FB57
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Diagnostics.TraceListener" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources. </param>
		// Token: 0x06000A0D RID: 2573 RVA: 0x0000306C File Offset: 0x0000126C
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Gets or sets the indent level.</summary>
		/// <returns>The indent level. The default is zero.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001D5 RID: 469
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x00031966 File Offset: 0x0002FB66
		public int IndentLevel
		{
			set
			{
				this.indentLevel = ((value < 0) ? 0 : value);
			}
		}

		/// <summary>Gets or sets the number of spaces in an indent.</summary>
		/// <returns>The number of spaces in an indent. The default is four spaces.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Set operation failed because the value is less than zero.</exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001D6 RID: 470
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x00031976 File Offset: 0x0002FB76
		public int IndentSize
		{
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("IndentSize", value, SR.GetString("The IndentSize property must be non-negative."));
				}
				this.indentSize = value;
			}
		}

		/// <summary>Gets and sets the trace filter for the trace listener.</summary>
		/// <returns>An object derived from the <see cref="T:System.Diagnostics.TraceFilter" /> base class.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001D7 RID: 471
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0003199E File Offset: 0x0002FB9E
		[ComVisible(false)]
		public TraceFilter Filter
		{
			set
			{
				this.filter = value;
			}
		}

		/// <summary>Gets or sets the trace output options.</summary>
		/// <returns>A bitwise combination of the enumeration values. The default is <see cref="F:System.Diagnostics.TraceOptions.None" />. </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Set operation failed because the value is invalid.</exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170001D8 RID: 472
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x000319A7 File Offset: 0x0002FBA7
		[ComVisible(false)]
		public TraceOptions TraceOutputOptions
		{
			set
			{
				if (value >> 6 != TraceOptions.None)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.traceOptions = value;
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x000319C0 File Offset: 0x0002FBC0
		internal void SetAttributes(Hashtable attribs)
		{
			TraceUtils.VerifyAttributes(attribs, this.GetSupportedAttributes(), this);
			this.attributes = new StringDictionary();
			this.attributes.ReplaceHashtable(attribs);
		}

		/// <summary>Gets the custom attributes supported by the trace listener.</summary>
		/// <returns>A string array naming the custom attributes supported by the trace listener, or null if there are no custom attributes.</returns>
		// Token: 0x06000A13 RID: 2579 RVA: 0x00002882 File Offset: 0x00000A82
		protected internal virtual string[] GetSupportedAttributes()
		{
			return null;
		}

		// Token: 0x04000768 RID: 1896
		private int indentLevel;

		// Token: 0x04000769 RID: 1897
		private int indentSize = 4;

		// Token: 0x0400076A RID: 1898
		private TraceOptions traceOptions;

		// Token: 0x0400076B RID: 1899
		private bool needIndent = true;

		// Token: 0x0400076C RID: 1900
		private string listenerName;

		// Token: 0x0400076D RID: 1901
		private TraceFilter filter;

		// Token: 0x0400076E RID: 1902
		private StringDictionary attributes;

		// Token: 0x0400076F RID: 1903
		internal string initializeData;
	}
}
