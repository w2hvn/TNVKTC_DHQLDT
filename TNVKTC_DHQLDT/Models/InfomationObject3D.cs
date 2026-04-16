using System;
using System.Collections;
using Bentley.Interop.MicroStationDGN;
using ElementInfomation;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200002A RID: 42
	public class InfomationObject3D
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0003F14C File Offset: 0x0003D34C
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x000026D5 File Offset: 0x000008D5
		public long IdMasterElement { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0003F164 File Offset: 0x0003D364
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x000026DE File Offset: 0x000008DE
		public string IdObject { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0003F17C File Offset: 0x0003D37C
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x000026E7 File Offset: 0x000008E7
		public BoundObject boundelement { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0003F194 File Offset: 0x0003D394
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x000026F0 File Offset: 0x000008F0
		public BoundObject boundobject { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0003F1AC File Offset: 0x0003D3AC
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x000026F9 File Offset: 0x000008F9
		public Point3d Origin { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0003F1C4 File Offset: 0x0003D3C4
		// (set) Token: 0x060002DA RID: 730 RVA: 0x00002702 File Offset: 0x00000902
		public ArrayList IdSlaverElement { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0003F1DC File Offset: 0x0003D3DC
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000270B File Offset: 0x0000090B
		public bool Object3D { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0003F1F4 File Offset: 0x0003D3F4
		// (set) Token: 0x060002DE RID: 734 RVA: 0x00002714 File Offset: 0x00000914
		public string FileImage { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0003F20C File Offset: 0x0003D40C
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000271D File Offset: 0x0000091D
		public string PhienHieuDonVi { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0003F224 File Offset: 0x0003D424
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x00002726 File Offset: 0x00000926
		public int Sort { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0003F23C File Offset: 0x0003D43C
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000272F File Offset: 0x0000092F
		public string ElementType { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0003F254 File Offset: 0x0003D454
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x00002738 File Offset: 0x00000938
		public string ThuMuc { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0003F26C File Offset: 0x0003D46C
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00002741 File Offset: 0x00000941
		public string TenDoiTuong { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0003F284 File Offset: 0x0003D484
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0000274A File Offset: 0x0000094A
		public int MauSac { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0003F29C File Offset: 0x0003D49C
		// (set) Token: 0x060002EC RID: 748 RVA: 0x00002753 File Offset: 0x00000953
		public string LineStyle { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0003F2B4 File Offset: 0x0003D4B4
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000275C File Offset: 0x0000095C
		public double LineWeight { get; set; }

		// Token: 0x060002EF RID: 751 RVA: 0x00002765 File Offset: 0x00000965
		public InfomationObject3D()
		{
			this.Object3D = false;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0003F2CC File Offset: 0x0003D4CC
		public string GetXMLStringBoundElement()
		{
			string result;
			try
			{
				result = this.boundelement.ExportToXMLString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0003F308 File Offset: 0x0003D508
		public void XMLStringToBoundElement(string xml)
		{
			try
			{
				this.boundelement = new BoundObject();
				this.boundelement.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0003F34C File Offset: 0x0003D54C
		public string GetXMLStringBoundObject()
		{
			string result;
			try
			{
				result = this.boundobject.ExportToXMLString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0003F388 File Offset: 0x0003D588
		public void XMLStringToBoundObject(string xml)
		{
			try
			{
				this.boundobject = new BoundObject();
				this.boundobject.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0003F3CC File Offset: 0x0003D5CC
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

		// Token: 0x060002F5 RID: 757 RVA: 0x0003F40C File Offset: 0x0003D60C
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

		// Token: 0x060002F6 RID: 758 RVA: 0x0003F47C File Offset: 0x0003D67C
		public string GetXMLStringSlaverElement()
		{
			string result;
			try
			{
				if (this.IdSlaverElement == null || this.IdSlaverElement.Count <= 0)
				{
					result = "";
				}
				else
				{
					string str = "<SlaverElements>";
					for (int i = 0; i < this.IdSlaverElement.Count; i++)
					{
						str = str + "<SlaverElement>" + this.IdSlaverElement[i].ToString() + "</SlaverElement>";
					}
					result = str + "</SlaverElements>";
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0003F47C File Offset: 0x0003D67C
		public string XMLStringToSlaverElement(string xml)
		{
			string result;
			try
			{
				if (this.IdSlaverElement == null || this.IdSlaverElement.Count <= 0)
				{
					result = "";
				}
				else
				{
					string str = "<SlaverElements>";
					for (int i = 0; i < this.IdSlaverElement.Count; i++)
					{
						str = str + "<SlaverElement>" + this.IdSlaverElement[i].ToString() + "</SlaverElement>";
					}
					result = str + "</SlaverElements>";
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}
	}
}
