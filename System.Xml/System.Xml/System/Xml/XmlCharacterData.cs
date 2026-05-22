using System;

namespace System.Xml
{
	/// <summary>Provides text manipulation methods that are used by several classes.</summary>
	// Token: 0x0200008A RID: 138
	public abstract class XmlCharacterData : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlCharacterData" /> class.</summary>
		/// <param name="data">String that contains character data to be added to document.</param>
		/// <param name="doc">
		///   <see cref="T:System.Xml.XmlDocument" /> to contain character data.</param>
		// Token: 0x06000815 RID: 2069 RVA: 0x00026239 File Offset: 0x00024439
		protected internal XmlCharacterData(string data, XmlDocument doc)
			: base(doc)
		{
			this.data = data;
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The value of the node.</returns>
		/// <exception cref="T:System.ArgumentException">Node is read-only. </exception>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x00026249 File Offset: 0x00024449
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x00026251 File Offset: 0x00024451
		public override string Value
		{
			get
			{
				return this.Data;
			}
			set
			{
				this.Data = value;
			}
		}

		/// <summary>Gets or sets the concatenated values of the node and all the children of the node.</summary>
		/// <returns>The concatenated values of the node and all the children of the node.</returns>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0002625A File Offset: 0x0002445A
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x00026262 File Offset: 0x00024462
		public override string InnerText
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = value;
			}
		}

		/// <summary>Contains the data of the node.</summary>
		/// <returns>The data of the node.</returns>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0002626B File Offset: 0x0002446B
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x00026284 File Offset: 0x00024484
		public virtual string Data
		{
			get
			{
				if (this.data != null)
				{
					return this.data;
				}
				return string.Empty;
			}
			set
			{
				XmlNode parentNode = this.ParentNode;
				XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this.data, value, XmlNodeChangedAction.Change);
				if (eventArgs != null)
				{
					this.BeforeEvent(eventArgs);
				}
				this.data = value;
				if (eventArgs != null)
				{
					this.AfterEvent(eventArgs);
				}
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x000262C8 File Offset: 0x000244C8
		internal bool CheckOnData(string data)
		{
			return XmlCharType.Instance.IsOnlyWhitespace(data);
		}

		// Token: 0x040003A5 RID: 933
		private string data;
	}
}
