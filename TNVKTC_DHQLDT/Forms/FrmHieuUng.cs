using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000024 RID: 36
	public partial class FrmHieuUng : Form
	{
		// Token: 0x06000274 RID: 628 RVA: 0x00002563 File Offset: 0x00000763
		public FrmHieuUng()
		{
			this.InitializeComponent();
			this.dgr_HieuUng.CellContentClick += this.dgr_HieuUng_CellContentClick;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0003C568 File Offset: 0x0003A768
		private void dgr_HieuUng_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
			char[] separator = new char[]
			{
				'.'
			};
			string[] array = text.Split(separator);
			if (array.Length >= 2)
			{
				text = "";
				for (int i = 0; i < array.Length - 1; i++)
				{
					if (text == "")
					{
						text = array[i];
					}
					else
					{
						text = text + "." + array[i];
					}
				}
			}
			string text2 = string.Concat(new string[]
			{
				 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
				"\\",
				text,
				"\\",
				 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
				".hu"
			});
			text2 = text2.Replace("\\\\", "\\");
			if (this.dgr_HieuUng.Columns[e.ColumnIndex].Name.Trim() == "Len")
			{
				if (e.RowIndex != 0)
				{
					ThongTinHieuUng3D value = this.ArrHieuUng[e.RowIndex] as ThongTinHieuUng3D;
					this.ArrHieuUng[e.RowIndex] = this.ArrHieuUng[e.RowIndex - 1];
					((ThongTinHieuUng3D)this.ArrHieuUng[e.RowIndex]).Id = e.RowIndex - 1;
					this.ArrHieuUng[e.RowIndex - 1] = value;
					((ThongTinHieuUng3D)this.ArrHieuUng[e.RowIndex - 1]).Id = e.RowIndex;
					TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
					taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
					this.LoadHieuUng();
				}
			}
			else if (this.dgr_HieuUng.Columns[e.ColumnIndex].Name.Trim() == "Xuong")
			{
				if (e.RowIndex != this.ArrHieuUng.Count - 1)
				{
					ThongTinHieuUng3D value = this.ArrHieuUng[e.RowIndex] as ThongTinHieuUng3D;
					this.ArrHieuUng[e.RowIndex] = this.ArrHieuUng[e.RowIndex + 1];
					((ThongTinHieuUng3D)this.ArrHieuUng[e.RowIndex]).Id = e.RowIndex + 1;
					this.ArrHieuUng[e.RowIndex + 1] = value;
					((ThongTinHieuUng3D)this.ArrHieuUng[e.RowIndex + 1]).Id = e.RowIndex;
					TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
					taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
					this.LoadHieuUng();
				}
			}
			else if (this.dgr_HieuUng.Columns[e.ColumnIndex].Name.Trim() == "Huy")
			{
				if (e.RowIndex >= 0 && e.RowIndex < this.ArrHieuUng.Count)
				{
					this.ArrHieuUng.RemoveAt(e.RowIndex);
					for (int i = e.RowIndex; i < this.ArrHieuUng.Count; i++)
					{
						((ThongTinHieuUng3D)this.ArrHieuUng[i]).Id = i;
					}
					TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
					taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
					this.LoadHieuUng();
				}
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0003C96C File Offset: 0x0003AB6C
		private void mnu_BayDenViTriHienTai_Click(object sender, EventArgs e)
		{
			if (this.ArrHieuUng == null)
			{
				this.ArrHieuUng = new ArrayList();
			}
			ThongTinHieuUng3D thongTinHieuUng3D = new ThongTinHieuUng3D(DefineObject.dlgConvert.sgworld);
			thongTinHieuUng3D.Id = this.ArrHieuUng.Count;
			thongTinHieuUng3D.Canh = "Cảnh " + (this.ArrHieuUng.Count + 1).ToString();
			thongTinHieuUng3D.TenHieuUng = "Bay đến vị trí";
			thongTinHieuUng3D.KieuHieuUng = 0;
			thongTinHieuUng3D.postition = DefineObject.dlgConvert.GetPosittion();
			this.ArrHieuUng.Add(thongTinHieuUng3D);
			this.dgr_HieuUng.Rows.Add(new object[]
			{
				thongTinHieuUng3D.Id.ToString(),
				thongTinHieuUng3D.Canh,
				thongTinHieuUng3D.TenHieuUng,
				this.ChuyenTuSoSangKieuHieuUng(thongTinHieuUng3D.KieuHieuUng),
				"Di chuyển Lên trên",
				"Di chuyển xuống dưới",
				"Hủy"
			});
			TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
			string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
			char[] separator = new char[]
			{
				'.'
			};
			string[] array = text.Split(separator);
			if (array.Length >= 2)
			{
				text = "";
				for (int i = 0; i < array.Length - 1; i++)
				{
					if (text == "")
					{
						text = array[i];
					}
					else
					{
						text = text + "." + array[i];
					}
				}
			}
			string text2 = string.Concat(new string[]
			{
				 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
				"\\",
				text,
				"\\",
				 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
				".hu"
			});
			text2 = text2.Replace("\\\\", "\\");
			taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0003CB90 File Offset: 0x0003AD90
		public void TaoHieuUngNhapNhay(ArrayList arrIdElement)
		{
			try
			{
				if (this.ArrHieuUng == null)
				{
					this.ArrHieuUng = new ArrayList();
				}
				ThongTinHieuUng3D thongTinHieuUng3D = new ThongTinHieuUng3D(DefineObject.dlgConvert.sgworld);
				thongTinHieuUng3D.Id = this.ArrHieuUng.Count;
				thongTinHieuUng3D.Canh = "Cảnh " + (this.ArrHieuUng.Count + 1).ToString();
				thongTinHieuUng3D.TenHieuUng = "Nhấp nháy đối tượng";
				thongTinHieuUng3D.KieuHieuUng = 2;
				thongTinHieuUng3D.postition = DefineObject.dlgConvert.GetPosittion();
				thongTinHieuUng3D.IdElement = arrIdElement;
				this.ArrHieuUng.Add(thongTinHieuUng3D);
				this.dgr_HieuUng.Rows.Add(new object[]
				{
					thongTinHieuUng3D.Id.ToString(),
					thongTinHieuUng3D.Canh,
					thongTinHieuUng3D.TenHieuUng,
					this.ChuyenTuSoSangKieuHieuUng(thongTinHieuUng3D.KieuHieuUng),
					"Di chuyển Lên trên",
					"Di chuyển xuống dưới",
					"Hủy"
				});
				TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".hu"
				});
				text2 = text2.Replace("\\\\", "\\");
				taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0003CDE4 File Offset: 0x0003AFE4
		public void TaoHieuUngAnDoiTuong(ArrayList arrIdElement)
		{
			try
			{
				if (this.ArrHieuUng == null)
				{
					this.ArrHieuUng = new ArrayList();
				}
				ThongTinHieuUng3D thongTinHieuUng3D = new ThongTinHieuUng3D(DefineObject.dlgConvert.sgworld);
				thongTinHieuUng3D.Id = this.ArrHieuUng.Count;
				thongTinHieuUng3D.Canh = "Cảnh " + (this.ArrHieuUng.Count + 1).ToString();
				thongTinHieuUng3D.TenHieuUng = "Ẩn đối tượng";
				thongTinHieuUng3D.KieuHieuUng = 4;
				thongTinHieuUng3D.postition = DefineObject.dlgConvert.GetPosittion();
				thongTinHieuUng3D.IdElement = arrIdElement;
				this.ArrHieuUng.Add(thongTinHieuUng3D);
				this.dgr_HieuUng.Rows.Add(new object[]
				{
					thongTinHieuUng3D.Id.ToString(),
					thongTinHieuUng3D.Canh,
					thongTinHieuUng3D.TenHieuUng,
					this.ChuyenTuSoSangKieuHieuUng(thongTinHieuUng3D.KieuHieuUng),
					"Di chuyển Lên trên",
					"Di chuyển xuống dưới",
					"Hủy"
				});
				TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".hu"
				});
				text2 = text2.Replace("\\\\", "\\");
				taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0003D038 File Offset: 0x0003B238
		public void TaoHieuUngHienDoiTuong(ArrayList arrIdElement)
		{
			try
			{
				if (this.ArrHieuUng == null)
				{
					this.ArrHieuUng = new ArrayList();
				}
				ThongTinHieuUng3D thongTinHieuUng3D = new ThongTinHieuUng3D(DefineObject.dlgConvert.sgworld);
				thongTinHieuUng3D.Id = this.ArrHieuUng.Count;
				thongTinHieuUng3D.Canh = "Cảnh " + (this.ArrHieuUng.Count + 1).ToString();
				thongTinHieuUng3D.TenHieuUng = "Hiện đối tượng";
				thongTinHieuUng3D.KieuHieuUng = 5;
				thongTinHieuUng3D.postition = DefineObject.dlgConvert.GetPosittion();
				thongTinHieuUng3D.IdElement = arrIdElement;
				this.ArrHieuUng.Add(thongTinHieuUng3D);
				this.dgr_HieuUng.Rows.Add(new object[]
				{
					thongTinHieuUng3D.Id.ToString(),
					thongTinHieuUng3D.Canh,
					thongTinHieuUng3D.TenHieuUng,
					this.ChuyenTuSoSangKieuHieuUng(thongTinHieuUng3D.KieuHieuUng),
					"Di chuyển Lên trên",
					"Di chuyển xuống dưới",
					"Hủy"
				});
				TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".hu"
				});
				text2 = text2.Replace("\\\\", "\\");
				taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000259F File Offset: 0x0000079F
		private void FrmHieuUng_Load(object sender, EventArgs e)
		{
			this.LoadHieuUng();
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0003D28C File Offset: 0x0003B48C
		private string ChuyenTuSoSangKieuHieuUng(int kieuhieuung)
		{
			string result;
			try
			{
				switch (kieuhieuung)
				{
				case 0:
					result = "Bay đến vị trí này";
					break;
				case 1:
					result = "Xoay vòng quanh điểm";
					break;
				case 2:
					result = "Nhấp nháy đối tượng";
					break;
				case 3:
					result = "Đối tượng di chuyển";
					break;
				case 4:
					result = "Ẩn đối tượng";
					break;
				case 5:
					result = "Hiện đối tượng";
					break;
				default:
					result = "";
					break;
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0003D314 File Offset: 0x0003B514
		private void LoadHieuUng()
		{
			try
			{
				this.dgr_HieuUng.Rows.Clear();
				if (this.ArrHieuUng != null && this.ArrHieuUng.Count > 0)
				{
					for (int i = 0; i < this.ArrHieuUng.Count; i++)
					{
						this.dgr_HieuUng.Rows.Add(new object[]
						{
							((ThongTinHieuUng3D)this.ArrHieuUng[i]).Id.ToString(),
							((ThongTinHieuUng3D)this.ArrHieuUng[i]).Canh,
							((ThongTinHieuUng3D)this.ArrHieuUng[i]).TenHieuUng,
							this.ChuyenTuSoSangKieuHieuUng(((ThongTinHieuUng3D)this.ArrHieuUng[i]).KieuHieuUng),
							"Di chuyển Lên trên",
							"Di chuyển xuống dưới",
							"Hủy"
						});
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0003D438 File Offset: 0x0003B638
		private void mnu_LuHieuUng_Click(object sender, EventArgs e)
		{
			try
			{
				TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
				string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
				char[] separator = new char[]
				{
					'.'
				};
				string[] array = text.Split(separator);
				if (array.Length >= 2)
				{
					text = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						if (text == "")
						{
							text = array[i];
						}
						else
						{
							text = text + "." + array[i];
						}
					}
				}
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".hu"
				});
				text2 = text2.Replace("\\\\", "\\");
				if (taoHieuUng.WriteInfo(text2, this.ArrHieuUng))
				{
					MessageBox.Show("Ghi thông tin hiệu ứng thành công");
				}
				else
				{
					MessageBox.Show("Ghi thông tin hiệu ứng không thành công", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ghi thông tin hiệu ứng không thành công: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0003D5C4 File Offset: 0x0003B7C4
		private void mnu_QuayQuanhMotViTri_Click(object sender, EventArgs e)
		{
			if (this.ArrHieuUng == null)
			{
				this.ArrHieuUng = new ArrayList();
			}
			ThongTinHieuUng3D thongTinHieuUng3D = new ThongTinHieuUng3D(DefineObject.dlgConvert.sgworld);
			thongTinHieuUng3D.Id = this.ArrHieuUng.Count;
			thongTinHieuUng3D.Canh = "Cảnh " + (this.ArrHieuUng.Count + 1).ToString();
			thongTinHieuUng3D.TenHieuUng = "Quay quanh điểm";
			thongTinHieuUng3D.KieuHieuUng = 1;
			thongTinHieuUng3D.postition = DefineObject.dlgConvert.GetPosittion();
			ChuyenNhanhSang3D chuyenNhanhSang3D = new ChuyenNhanhSang3D();
			chuyenNhanhSang3D.CreateObject3D_TaoHieuUng(thongTinHieuUng3D.postition);
			DefineObject.dlgConvert.SaveFile();
			this.ArrHieuUng.Add(thongTinHieuUng3D);
			this.dgr_HieuUng.Rows.Add(new object[]
			{
				thongTinHieuUng3D.Id.ToString(),
				thongTinHieuUng3D.Canh,
				thongTinHieuUng3D.TenHieuUng,
				this.ChuyenTuSoSangKieuHieuUng(thongTinHieuUng3D.KieuHieuUng),
				"Di chuyển Lên trên",
				"Di chuyển xuống dưới",
				"Hủy"
			});
			TaoHieuUng taoHieuUng = new TaoHieuUng(DefineObject.dlgConvert.sgworld);
			string text =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name;
			char[] separator = new char[]
			{
				'.'
			};
			string[] array = text.Split(separator);
			if (array.Length >= 2)
			{
				text = "";
				for (int i = 0; i < array.Length - 1; i++)
				{
					if (text == "")
					{
						text = array[i];
					}
					else
					{
						text = text + "." + array[i];
					}
				}
			}
			string text2 = string.Concat(new string[]
			{
				 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
				"\\",
				text,
				"\\",
				 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
				".hu"
			});
			text2 = text2.Replace("\\\\", "\\");
			taoHieuUng.WriteInfo(text2, this.ArrHieuUng);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0003D808 File Offset: 0x0003BA08
		private void nhấpNháyĐốiTượngToolStripMenuItem_Click(object sender, EventArgs e)
		{
			FrmDSDoiTuongAn frmDSDoiTuongAn = new FrmDSDoiTuongAn();
			frmDSDoiTuongAn.TopMost = true;
			DefineObject.dlgDSDoiTuongAn = frmDSDoiTuongAn;
			frmDSDoiTuongAn.state = 3;
			frmDSDoiTuongAn.Show(this);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00002069 File Offset: 0x00000269
		private void dgr_HieuUng_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0003D83C File Offset: 0x0003BA3C
		private void ẩnĐốiTượngToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				FrmDSDoiTuongAn frmDSDoiTuongAn = new FrmDSDoiTuongAn();
				frmDSDoiTuongAn.TopMost = true;
				DefineObject.dlgDSDoiTuongAn = frmDSDoiTuongAn;
				frmDSDoiTuongAn.state = 1;
				frmDSDoiTuongAn.Show(this);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0003D888 File Offset: 0x0003BA88
		private void hiệnĐốiTượngToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				FrmDSDoiTuongAn frmDSDoiTuongAn = new FrmDSDoiTuongAn();
				frmDSDoiTuongAn.TopMost = true;
				DefineObject.dlgDSDoiTuongAn = frmDSDoiTuongAn;
				frmDSDoiTuongAn.state = 2;
				frmDSDoiTuongAn.Show(this);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x04000259 RID: 601
		public ArrayList ArrHieuUng = new ArrayList();
	}
}
