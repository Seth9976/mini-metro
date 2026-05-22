using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Token: 0x0200009D RID: 157
public static class Json
{
	// Token: 0x060004A0 RID: 1184 RVA: 0x00014300 File Offset: 0x00012500
	public static object Deserialize(string json)
	{
		if (json == null)
		{
			return null;
		}
		return Json.Parser.Parse(json);
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x0001430D File Offset: 0x0001250D
	public static string Serialize(object obj)
	{
		return Json.Serializer.Serialize(obj);
	}

	// Token: 0x0200009E RID: 158
	private sealed class Parser : IDisposable
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x00014315 File Offset: 0x00012515
		private Parser(string jsonString)
		{
			this.json = new StringReader(jsonString);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001432C File Offset: 0x0001252C
		public static object Parse(string jsonString)
		{
			object obj;
			using (Json.Parser parser = new Json.Parser(jsonString))
			{
				obj = parser.ParseValue();
			}
			return obj;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00014364 File Offset: 0x00012564
		public void Dispose()
		{
			this.json.Dispose();
			this.json = null;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00014378 File Offset: 0x00012578
		private Dictionary<string, object> ParseObject()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			this.json.Read();
			for (;;)
			{
				Json.Parser.TOKEN nextToken = this.NextToken;
				if (nextToken == Json.Parser.TOKEN.NONE)
				{
					break;
				}
				if (nextToken == Json.Parser.TOKEN.CURLY_CLOSE)
				{
					return dictionary;
				}
				if (nextToken != Json.Parser.TOKEN.COMMA)
				{
					string text = this.ParseString();
					if (text == null)
					{
						goto Block_4;
					}
					if (this.NextToken != Json.Parser.TOKEN.COLON)
					{
						goto Block_5;
					}
					this.json.Read();
					dictionary[text] = this.ParseValue();
				}
			}
			return null;
			Block_4:
			return null;
			Block_5:
			return null;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000143E0 File Offset: 0x000125E0
		private List<object> ParseArray()
		{
			List<object> list = new List<object>();
			this.json.Read();
			bool flag = true;
			while (flag)
			{
				Json.Parser.TOKEN nextToken = this.NextToken;
				if (nextToken == Json.Parser.TOKEN.NONE)
				{
					return null;
				}
				if (nextToken != Json.Parser.TOKEN.SQUARED_CLOSE)
				{
					if (nextToken != Json.Parser.TOKEN.COMMA)
					{
						object obj = this.ParseByToken(nextToken);
						list.Add(obj);
					}
				}
				else
				{
					flag = false;
				}
			}
			return list;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00014430 File Offset: 0x00012630
		private object ParseValue()
		{
			Json.Parser.TOKEN nextToken = this.NextToken;
			return this.ParseByToken(nextToken);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001444C File Offset: 0x0001264C
		private object ParseByToken(Json.Parser.TOKEN token)
		{
			switch (token)
			{
			case Json.Parser.TOKEN.CURLY_OPEN:
				return this.ParseObject();
			case Json.Parser.TOKEN.SQUARED_OPEN:
				return this.ParseArray();
			case Json.Parser.TOKEN.STRING:
				return this.ParseString();
			case Json.Parser.TOKEN.NUMBER:
				return this.ParseNumber();
			case Json.Parser.TOKEN.TRUE:
				return true;
			case Json.Parser.TOKEN.FALSE:
				return false;
			case Json.Parser.TOKEN.NULL:
				return null;
			}
			return null;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000144BC File Offset: 0x000126BC
		private string ParseString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.json.Read();
			bool flag = true;
			while (flag)
			{
				if (this.json.Peek() == -1)
				{
					break;
				}
				char c = this.NextChar;
				if (c != '"')
				{
					if (c != '\\')
					{
						stringBuilder.Append(c);
					}
					else if (this.json.Peek() == -1)
					{
						flag = false;
					}
					else
					{
						c = this.NextChar;
						if (c <= '\\')
						{
							if (c == '"' || c == '/' || c == '\\')
							{
								stringBuilder.Append(c);
							}
						}
						else if (c <= 'f')
						{
							if (c != 'b')
							{
								if (c == 'f')
								{
									stringBuilder.Append('\f');
								}
							}
							else
							{
								stringBuilder.Append('\b');
							}
						}
						else if (c != 'n')
						{
							switch (c)
							{
							case 'r':
								stringBuilder.Append('\r');
								break;
							case 't':
								stringBuilder.Append('\t');
								break;
							case 'u':
							{
								StringBuilder stringBuilder2 = new StringBuilder();
								for (int i = 0; i < 4; i++)
								{
									stringBuilder2.Append(this.NextChar);
								}
								stringBuilder.Append((char)Convert.ToInt32(stringBuilder2.ToString(), 16));
								break;
							}
							}
						}
						else
						{
							stringBuilder.Append('\n');
						}
					}
				}
				else
				{
					flag = false;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00014610 File Offset: 0x00012810
		private object ParseNumber()
		{
			string nextWord = this.NextWord;
			if (nextWord.IndexOf('.') == -1)
			{
				long num;
				long.TryParse(nextWord, NumberStyles.Any, CultureInfo.InvariantCulture, out num);
				return num;
			}
			double num2;
			double.TryParse(nextWord, NumberStyles.Any, CultureInfo.InvariantCulture, out num2);
			return num2;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00014662 File Offset: 0x00012862
		private void EatWhitespace()
		{
			while (" \t\n\r".IndexOf(this.PeekChar) != -1)
			{
				this.json.Read();
				if (this.json.Peek() == -1)
				{
					break;
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00014693 File Offset: 0x00012893
		private char PeekChar
		{
			get
			{
				return Convert.ToChar(this.json.Peek());
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x000146A5 File Offset: 0x000128A5
		private char NextChar
		{
			get
			{
				return Convert.ToChar(this.json.Read());
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x000146B8 File Offset: 0x000128B8
		private string NextWord
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				while (" \t\n\r{}[],:\"".IndexOf(this.PeekChar) == -1)
				{
					stringBuilder.Append(this.NextChar);
					if (this.json.Peek() == -1)
					{
						break;
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00014704 File Offset: 0x00012904
		private Json.Parser.TOKEN NextToken
		{
			get
			{
				this.EatWhitespace();
				if (this.json.Peek() == -1)
				{
					return Json.Parser.TOKEN.NONE;
				}
				char peekChar = this.PeekChar;
				if (peekChar <= '[')
				{
					switch (peekChar)
					{
					case '"':
						return Json.Parser.TOKEN.STRING;
					case '#':
					case '$':
					case '%':
					case '&':
					case '\'':
					case '(':
					case ')':
					case '*':
					case '+':
					case '.':
					case '/':
						break;
					case ',':
						this.json.Read();
						return Json.Parser.TOKEN.COMMA;
					case '-':
					case '0':
					case '1':
					case '2':
					case '3':
					case '4':
					case '5':
					case '6':
					case '7':
					case '8':
					case '9':
						return Json.Parser.TOKEN.NUMBER;
					case ':':
						return Json.Parser.TOKEN.COLON;
					default:
						if (peekChar == '[')
						{
							return Json.Parser.TOKEN.SQUARED_OPEN;
						}
						break;
					}
				}
				else
				{
					if (peekChar == ']')
					{
						this.json.Read();
						return Json.Parser.TOKEN.SQUARED_CLOSE;
					}
					if (peekChar == '{')
					{
						return Json.Parser.TOKEN.CURLY_OPEN;
					}
					if (peekChar == '}')
					{
						this.json.Read();
						return Json.Parser.TOKEN.CURLY_CLOSE;
					}
				}
				string nextWord = this.NextWord;
				if (nextWord == "false")
				{
					return Json.Parser.TOKEN.FALSE;
				}
				if (nextWord == "true")
				{
					return Json.Parser.TOKEN.TRUE;
				}
				if (!(nextWord == "null"))
				{
					return Json.Parser.TOKEN.NONE;
				}
				return Json.Parser.TOKEN.NULL;
			}
		}

		// Token: 0x0400029B RID: 667
		private const string WHITE_SPACE = " \t\n\r";

		// Token: 0x0400029C RID: 668
		private const string WORD_BREAK = " \t\n\r{}[],:\"";

		// Token: 0x0400029D RID: 669
		private StringReader json;

		// Token: 0x0200009F RID: 159
		private enum TOKEN
		{
			// Token: 0x0400029F RID: 671
			NONE,
			// Token: 0x040002A0 RID: 672
			CURLY_OPEN,
			// Token: 0x040002A1 RID: 673
			CURLY_CLOSE,
			// Token: 0x040002A2 RID: 674
			SQUARED_OPEN,
			// Token: 0x040002A3 RID: 675
			SQUARED_CLOSE,
			// Token: 0x040002A4 RID: 676
			COLON,
			// Token: 0x040002A5 RID: 677
			COMMA,
			// Token: 0x040002A6 RID: 678
			STRING,
			// Token: 0x040002A7 RID: 679
			NUMBER,
			// Token: 0x040002A8 RID: 680
			TRUE,
			// Token: 0x040002A9 RID: 681
			FALSE,
			// Token: 0x040002AA RID: 682
			NULL
		}
	}

	// Token: 0x020000A0 RID: 160
	private sealed class Serializer
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x00014826 File Offset: 0x00012A26
		private Serializer()
		{
			this.builder = new StringBuilder();
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00014839 File Offset: 0x00012A39
		public static string Serialize(object obj)
		{
			Json.Serializer serializer = new Json.Serializer();
			serializer.SerializeValue(obj);
			return serializer.builder.ToString();
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00014854 File Offset: 0x00012A54
		private void SerializeValue(object value)
		{
			if (value == null)
			{
				this.builder.Append("null");
				return;
			}
			string text;
			if ((text = value as string) != null)
			{
				this.SerializeString(text);
				return;
			}
			if (value is bool)
			{
				this.builder.Append(value.ToString().ToLower());
				return;
			}
			IList list;
			if ((list = value as IList) != null)
			{
				this.SerializeArray(list);
				return;
			}
			IDictionary dictionary;
			if ((dictionary = value as IDictionary) != null)
			{
				this.SerializeObject(dictionary);
				return;
			}
			if (value is char)
			{
				this.SerializeString(value.ToString());
				return;
			}
			this.SerializeOther(value);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000148E8 File Offset: 0x00012AE8
		private void SerializeObject(IDictionary obj)
		{
			bool flag = true;
			this.builder.Append('{');
			foreach (object obj2 in obj.Keys)
			{
				if (!flag)
				{
					this.builder.Append(',');
				}
				this.SerializeString(obj2.ToString());
				this.builder.Append(':');
				this.SerializeValue(obj[obj2]);
				flag = false;
			}
			this.builder.Append('}');
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00014990 File Offset: 0x00012B90
		private void SerializeArray(IList anArray)
		{
			this.builder.Append('[');
			bool flag = true;
			foreach (object obj in anArray)
			{
				if (!flag)
				{
					this.builder.Append(',');
				}
				this.SerializeValue(obj);
				flag = false;
			}
			this.builder.Append(']');
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00014A10 File Offset: 0x00012C10
		private void SerializeString(string str)
		{
			this.builder.Append('"');
			char[] array = str.ToCharArray();
			int i = 0;
			while (i < array.Length)
			{
				char c = array[i];
				switch (c)
				{
				case '\b':
					this.builder.Append("\\b");
					break;
				case '\t':
					this.builder.Append("\\t");
					break;
				case '\n':
					this.builder.Append("\\n");
					break;
				case '\v':
					goto IL_00DD;
				case '\f':
					this.builder.Append("\\f");
					break;
				case '\r':
					this.builder.Append("\\r");
					break;
				default:
					if (c != '"')
					{
						if (c != '\\')
						{
							goto IL_00DD;
						}
						this.builder.Append("\\\\");
					}
					else
					{
						this.builder.Append("\\\"");
					}
					break;
				}
				IL_0123:
				i++;
				continue;
				IL_00DD:
				int num = Convert.ToInt32(c);
				if (num >= 32 && num <= 126)
				{
					this.builder.Append(c);
					goto IL_0123;
				}
				this.builder.Append("\\u" + Convert.ToString(num, 16).PadLeft(4, '0'));
				goto IL_0123;
			}
			this.builder.Append('"');
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00014B5C File Offset: 0x00012D5C
		private void SerializeOther(object value)
		{
			if (value is float || value is int || value is uint || value is long || value is double || value is sbyte || value is byte || value is short || value is ushort || value is ulong || value is decimal)
			{
				this.builder.Append(value.ToString());
				return;
			}
			this.SerializeString(value.ToString());
		}

		// Token: 0x040002AB RID: 683
		private StringBuilder builder;
	}
}
