using System;
using System.Collections;
using Bentley.Interop.MicroStationDGN;
using CoordinateTransform;
using ElementInfomation;
using Objects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x0200002E RID: 46
	public class InfomationObject3DSkyLine
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0003FDF0 File Offset: 0x0003DFF0
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00002798 File Offset: 0x00000998
		public long IdMasterElement { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0003FE08 File Offset: 0x0003E008
		// (set) Token: 0x06000304 RID: 772 RVA: 0x000027A1 File Offset: 0x000009A1
		public string IdObject { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0003FE20 File Offset: 0x0003E020
		// (set) Token: 0x06000306 RID: 774 RVA: 0x000027AA File Offset: 0x000009AA
		public BoundObject boundelement { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0003FE38 File Offset: 0x0003E038
		// (set) Token: 0x06000308 RID: 776 RVA: 0x000027B3 File Offset: 0x000009B3
		public BoundObject boundobject { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0003FE50 File Offset: 0x0003E050
		// (set) Token: 0x0600030A RID: 778 RVA: 0x000027BC File Offset: 0x000009BC
		public Point3d Origin { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0003FE68 File Offset: 0x0003E068
		// (set) Token: 0x0600030C RID: 780 RVA: 0x000027C5 File Offset: 0x000009C5
		public ArrayList IdSlaverElement { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0003FE80 File Offset: 0x0003E080
		// (set) Token: 0x0600030E RID: 782 RVA: 0x000027CE File Offset: 0x000009CE
		public int Object3D { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0003FE98 File Offset: 0x0003E098
		// (set) Token: 0x06000310 RID: 784 RVA: 0x000027D7 File Offset: 0x000009D7
		public string FileImage { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0003FEB0 File Offset: 0x0003E0B0
		// (set) Token: 0x06000312 RID: 786 RVA: 0x000027E0 File Offset: 0x000009E0
		public string PhienHieuDonVi { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0003FEC8 File Offset: 0x0003E0C8
		// (set) Token: 0x06000314 RID: 788 RVA: 0x000027E9 File Offset: 0x000009E9
		public int Sort { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0003FEE0 File Offset: 0x0003E0E0
		// (set) Token: 0x06000316 RID: 790 RVA: 0x000027F2 File Offset: 0x000009F2
		public string ElementType { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0003FEF8 File Offset: 0x0003E0F8
		// (set) Token: 0x06000318 RID: 792 RVA: 0x000027FB File Offset: 0x000009FB
		public string ThuMuc { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0003FF10 File Offset: 0x0003E110
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00002804 File Offset: 0x00000A04
		public string TenDoiTuong { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0003FF28 File Offset: 0x0003E128
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0000280D File Offset: 0x00000A0D
		public int MauSac { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0003FF40 File Offset: 0x0003E140
		// (set) Token: 0x0600031E RID: 798 RVA: 0x00002816 File Offset: 0x00000A16
		public string LineStyle { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0003FF58 File Offset: 0x0003E158
		// (set) Token: 0x06000320 RID: 800 RVA: 0x0000281F File Offset: 0x00000A1F
		public double LineWeight { get; set; }

		// Token: 0x06000321 RID: 801 RVA: 0x00002828 File Offset: 0x00000A28
		public InfomationObject3DSkyLine()
		{
			this.Object3D = 0;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0003FF70 File Offset: 0x0003E170
		public BoundObject ChuyenVungBaoCuaMicroSangSky(BoundObject boundelem, double kinhtuyen, int zone, double LechTrungBinhX, double LechTrungBinhY)
		{
			BoundObject result;
			try
			{
				CoordinateTransform.CoordinateTransform coordinateTransform = new CoordinateTransform.CoordinateTransform();
				Point3d[] array = new Point3d[4];
				array[0].X = boundelem.Left;
				array[0].Y = boundelem.Top;
				array[0].Z = 0.0;
				array[1].X = boundelem.Right;
				array[1].Y = boundelem.Top;
				array[1].Z = 0.0;
				array[2].X = boundelem.Right;
				array[2].Y = boundelem.Buttom;
				array[2].Z = 0.0;
				array[3].X = boundelem.Left;
				array[3].Y = boundelem.Buttom;
				array[3].Z = 0.0;
				Point3d[] array2 = new Point3d[4];
				coordinateTransform.XYZVN2000Arr_to_BLHWGS84Arr(array, ref array2, kinhtuyen, zone);
				result = new BoundObject(array2[0].X - LechTrungBinhX, array2[0].Y - LechTrungBinhY, array2[2].X - LechTrungBinhX, array2[2].Y - LechTrungBinhY);
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000400EC File Offset: 0x0003E2EC
		public bool ChuyenTuMasterElementSangSkyLine(MasterElement3D master, double kinhtuyen, int zone, double LechTrungBinhX, double LechTrungBinhY)
		{
			bool result;
			try
			{
				this.IdMasterElement = master.Id;
				this.boundelement = master.BoundAllElems;
				this.boundobject = this.ChuyenVungBaoCuaMicroSangSky(master.BoundAllElems, kinhtuyen, zone, LechTrungBinhX, LechTrungBinhY);
				this.Origin = master.Origin;
				this.IdSlaverElement = new ArrayList();
				for (int i = 0; i < master.SlaverElement.Count; i++)
				{
					this.IdSlaverElement.Add(((SlaverElement3D)master.SlaverElement[i]).Id);
				}
				this.Object3D = master.Object3D;
				this.FileImage = master.FileImage;
				this.PhienHieuDonVi = master.PhienHieuDonVi;
				this.Sort = master.Sort;
				this.ElementType = master.ElementType;
				this.ThuMuc = master.ThuMuc;
				this.TenDoiTuong = master.TenDoiTuong;
				this.MauSac = master.Color;
				this.LineStyle = master.LineStyle;
				this.LineWeight = master.LineWeight;
				result = true;
			}
			catch
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00040234 File Offset: 0x0003E434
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

		// Token: 0x06000325 RID: 805 RVA: 0x00040270 File Offset: 0x0003E470
		public void XMLStringToBoundElement(string xml)
		{
			try
			{
				this.boundelement = new BoundObject();
				this.boundelement.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000402B4 File Offset: 0x0003E4B4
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

		// Token: 0x06000327 RID: 807 RVA: 0x000402F0 File Offset: 0x0003E4F0
		public void XMLStringToBoundObject(string xml)
		{
			try
			{
				this.boundobject = new BoundObject();
				this.boundobject.XMLStringToBoundObject(xml);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00040334 File Offset: 0x0003E534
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

		// Token: 0x06000329 RID: 809 RVA: 0x00040374 File Offset: 0x0003E574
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

		// Token: 0x0600032A RID: 810 RVA: 0x000403E4 File Offset: 0x0003E5E4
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

		// Token: 0x0600032B RID: 811 RVA: 0x000403E4 File Offset: 0x0003E5E4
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
