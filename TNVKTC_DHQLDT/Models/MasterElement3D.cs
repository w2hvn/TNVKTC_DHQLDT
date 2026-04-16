using System;
using System.Collections;
using System.Text;
using System.Xml;
using Bentley.Interop.MicroStationDGN;
using ElementInfomation;
using NumberBusiness;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000027 RID: 39
	public class MasterElement3D
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0003E424 File Offset: 0x0003C624
		// (set) Token: 0x0600029B RID: 667 RVA: 0x00002603 File Offset: 0x00000803
		public long Id { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0003E43C File Offset: 0x0003C63C
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000260C File Offset: 0x0000080C
		public BoundObject Bound { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0003E454 File Offset: 0x0003C654
		// (set) Token: 0x0600029F RID: 671 RVA: 0x00002615 File Offset: 0x00000815
		public BoundObject BoundAllElems { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0003E46C File Offset: 0x0003C66C
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000261E File Offset: 0x0000081E
		public Point3d Origin { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0003E484 File Offset: 0x0003C684
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00002627 File Offset: 0x00000827
		public ArrayList SlaverElement { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0003E49C File Offset: 0x0003C69C
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x00002630 File Offset: 0x00000830
		public int Object3D { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0003E4B4 File Offset: 0x0003C6B4
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x00002639 File Offset: 0x00000839
		public string FileImage { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0003E4CC File Offset: 0x0003C6CC
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x00002642 File Offset: 0x00000842
		public string PhienHieuDonVi { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0003E4E4 File Offset: 0x0003C6E4
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000264B File Offset: 0x0000084B
		public int Sort { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0003E4FC File Offset: 0x0003C6FC
		// (set) Token: 0x060002AD RID: 685 RVA: 0x00002654 File Offset: 0x00000854
		public string ElementType { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0003E514 File Offset: 0x0003C714
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000265D File Offset: 0x0000085D
		public string ThuMuc { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0003E52C File Offset: 0x0003C72C
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x00002666 File Offset: 0x00000866
		public string TenDoiTuong { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0003E544 File Offset: 0x0003C744
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000266F File Offset: 0x0000086F
		public int Color { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0003E55C File Offset: 0x0003C75C
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00002678 File Offset: 0x00000878
		public string LineStyle { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0003E574 File Offset: 0x0003C774
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x00002681 File Offset: 0x00000881
		public double LineWeight { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0003E58C File Offset: 0x0003C78C
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000268A File Offset: 0x0000088A
		public string CellName { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0003E5A4 File Offset: 0x0003C7A4
		// (set) Token: 0x060002BB RID: 699 RVA: 0x00002693 File Offset: 0x00000893
		public int SlaverColor { get; set; }

		// Token: 0x060002BC RID: 700 RVA: 0x0000269C File Offset: 0x0000089C
		public MasterElement3D()
		{
			this.Object3D = 0;
			this.SlaverElement = new ArrayList();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000269C File Offset: 0x0000089C
		public MasterElement3D(long _IdMasterElement)
		{
			this.Object3D = 0;
			this.SlaverElement = new ArrayList();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0003E5BC File Offset: 0x0003C7BC
		public string ExportToXML()
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("MasterElement3D");
					xmlWriter.WriteElementString("Id", this.Id.ToString());
					xmlWriter.WriteRaw("<Bound>" + this.GetXMLStringBoundElement() + "</Bound>");
					xmlWriter.WriteRaw("<BoundAllElems>" + this.GetXMLStringBoundAllElements() + "</BoundAllElems>");
					xmlWriter.WriteRaw("<Origin>" + this.GetXMLStringOrigin() + "</Origin>");
					xmlWriter.WriteRaw("<SlaverElement>" + this.GetXMLStringSlaverElement() + "</SlaverElement>");
					xmlWriter.WriteElementString("Object3D", this.Object3D.ToString());
					xmlWriter.WriteElementString("FileImage", this.FileImage);
					xmlWriter.WriteElementString("PhienHieuDonVi", this.PhienHieuDonVi);
					xmlWriter.WriteElementString("Sort", this.Sort.ToString());
					xmlWriter.WriteElementString("ElementType", this.ElementType);
					if (this.ThuMuc != null)
					{
						xmlWriter.WriteElementString("ThuMuc", this.ThuMuc);
					}
					else
					{
						xmlWriter.WriteElementString("ThuMuc", "");
					}
					if (this.TenDoiTuong != null)
					{
						xmlWriter.WriteElementString("TenDoiTuong", this.TenDoiTuong);
					}
					else
					{
						xmlWriter.WriteElementString("TenDoiTuong", "");
					}
					xmlWriter.WriteElementString("Color", this.Color.ToString());
					xmlWriter.WriteElementString("LineStyle", this.LineStyle);
					xmlWriter.WriteElementString("LineWeight", this.LineWeight.ToString());
					if (this.CellName != null)
					{
						xmlWriter.WriteElementString("CellName", this.CellName);
					}
					else
					{
						xmlWriter.WriteElementString("CellName", "");
					}
					xmlWriter.WriteElementString("SlaverColor", this.SlaverColor.ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndDocument();
				}
				string text = stringBuilder.ToString();
				text = text.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
				text = text.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "");
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0003E874 File Offset: 0x0003CA74
		public bool XMLToObject(string xml)
		{
			bool result;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string name = xmlNode.Name;
					switch (name)
					{
					case "Id":
						this.Id = Convert.ToInt64(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "Bound":
						this.Bound = new BoundObject();
						this.XMLStringToBoundElement(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "BoundAllElems":
						this.BoundAllElems = new BoundObject();
						this.XMLStringToBoundAllElements(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "Origin":
						this.Origin = default(Point3d);
						this.XMLStringToOrigin(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "SlaverElement":
						this.SlaverElement = new ArrayList();
						this.XMLStringToSlaverElement(xmlNode.InnerXml.Replace("\r\n", ""));
						break;
					case "Object3D":
						this.Object3D = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "FileImage":
						this.FileImage = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "PhienHieuDonVi":
						this.PhienHieuDonVi = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "Sort":
						this.Sort = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "ElementType":
						this.ElementType = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "ThuMuc":
						this.ThuMuc = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "TenDoiTuong":
						this.TenDoiTuong = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "Color":
						this.Color = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "LineStyle":
						this.LineStyle = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "LineWeight":
						this.LineWeight = ConvertNumber.ConvertToDouble(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					case "CellName":
						this.CellName = xmlNode.InnerText.Replace("\r\n", "");
						break;
					case "SlaverColor":
						this.SlaverColor = Convert.ToInt32(xmlNode.InnerText.Replace("\r\n", ""));
						break;
					}
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0003ED10 File Offset: 0x0003CF10
		public string GetXMLStringBoundElement()
		{
			string result;
			try
			{
				result = this.Bound.ExportToXMLString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0003ED4C File Offset: 0x0003CF4C
		public void XMLStringToBoundElement(string xml)
		{
			try
			{
				this.Bound = new BoundObject();
				this.Bound.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0003ED90 File Offset: 0x0003CF90
		public string GetXMLStringBoundAllElements()
		{
			string result;
			try
			{
				result = this.BoundAllElems.ExportToXMLString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0003EDCC File Offset: 0x0003CFCC
		public void XMLStringToBoundAllElements(string xml)
		{
			try
			{
				this.BoundAllElems = new BoundObject();
				this.BoundAllElems.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0003EE10 File Offset: 0x0003D010
		public string GetXMLStringOrigin()
		{
			string result;
			try
			{
				Point3dObject point3dObject = new Point3dObject(this.Origin);
				result = point3dObject.ExportToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0003EE50 File Offset: 0x0003D050
		public void XMLStringToOrigin(string xml)
		{
			try
			{
				Point3dObject point3dObject = new Point3dObject();
				point3dObject.ToPoint3dObject(xml);
				this.Origin = new Point3d
				{
					X = point3dObject.X,
					Y = point3dObject.Y,
					Z = point3dObject.Z
				};
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0003EEC0 File Offset: 0x0003D0C0
		public string GetXMLStringSlaverElement()
		{
			string result;
			try
			{
				if (this.SlaverElement == null || this.SlaverElement.Count <= 0)
				{
					result = "";
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
					{
						xmlWriter.WriteStartDocument();
						xmlWriter.WriteStartElement("SlaverElements");
						for (int i = 0; i < this.SlaverElement.Count; i++)
						{
							xmlWriter.WriteStartElement("SlaverElement");
							SlaverElement3D slaverElement3D = (SlaverElement3D)this.SlaverElement[i];
							xmlWriter.WriteRaw(slaverElement3D.ExportToXLM());
							xmlWriter.WriteEndElement();
						}
						xmlWriter.WriteEndElement();
						xmlWriter.WriteEndDocument();
					}
					string text = stringBuilder.ToString();
					text = text.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
					text = text.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "");
					result = text;
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0003EFF0 File Offset: 0x0003D1F0
		public bool XMLStringToSlaverElement(string xml)
		{
			bool result;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
				this.SlaverElement = new ArrayList();
				foreach (object obj in childNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					SlaverElement3D slaverElement3D = new SlaverElement3D();
					slaverElement3D.XMLToObject(xmlNode.InnerXml.Replace("\r\n", ""));
					this.SlaverElement.Add(slaverElement3D);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}
	}
}
