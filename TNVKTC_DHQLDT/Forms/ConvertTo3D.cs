using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AxTerraExplorerX;
using Bentley.Interop.MicroStationDGN;
using StartBar;
using StaticObjects;
using TerraExplorerX;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000005 RID: 5
	public partial class ConvertTo3D : Form
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00012954 File Offset: 0x00010B54
		public ConvertTo3D()
		{
			this.InitializeComponent();
			this.sgworld = new SGWorld65Class();
			base.FormClosing += this.ConvertTo3D_FormClosing;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000129E0 File Offset: 0x00010BE0
		private void ConvertTo3D_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				if (MessageBox.Show("Bạn có muốn lưu lại bản vẽ này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.Yes)
				{
					this.mnu_SaveFile_Click(sender, e);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00012A30 File Offset: 0x00010C30
		private bool sgworld_OnLButtonDown(int Flags, int X, int Y)
		{
			bool result;
			try
			{
				if (this.ArrHieuUng != null && this.ArrHieuUng.Count > 0 && this.dangtrinhchieu && this.indextrinhchieu < this.ArrHieuUng.Count && this.indextrinhchieu >= 0)
				{
					ThongTinHieuUng3D thongTinHieuUng3D = this.ArrHieuUng[this.indextrinhchieu] as ThongTinHieuUng3D;
					ThongTinHieuUng3D thongTinHieuUng3D2 = null;
					if (this.indextrinhchieu >= 1)
					{
						thongTinHieuUng3D2 = (this.ArrHieuUng[this.indextrinhchieu - 1] as ThongTinHieuUng3D);
					}
					switch (thongTinHieuUng3D.KieuHieuUng)
					{
					case 0:
						if (thongTinHieuUng3D2 != null && thongTinHieuUng3D2.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D.postition, ActionCode.AC_FLYTO);
						break;
					case 1:
						if (thongTinHieuUng3D2 != null && thongTinHieuUng3D2.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D.postition, ActionCode.AC_FLYTO);
						this.t_HieuUngXoay = new Timer();
						this.t_HieuUngXoay.Tick += this.t_HieuUngXoay_Tick;
						this.t_HieuUngXoay.Interval = 3000;
						this.t_HieuUngXoay.Enabled = true;
						this.t_HieuUngXoay.Start();
						break;
					case 2:
						if (thongTinHieuUng3D2 != null && thongTinHieuUng3D2.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.arrobjhideshow = new ArrayList();
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D.postition, ActionCode.AC_FLYTO);
						for (int i = 0; i < thongTinHieuUng3D.IdElement.Count; i++)
						{
							this.arrobjhideshow.Add(this.GetIdObjetFromIdElement(thongTinHieuUng3D.IdElement[i].ToString()));
						}
						this.time_nhapnhay = new Timer();
						this.time_nhapnhay.Tick += this.time_nhapnhay_Tick;
						this.time_nhapnhay.Interval = 600;
						this.time_nhapnhay.Enabled = true;
						this.time_nhapnhay.Start();
						this.hide = true;
						break;
					case 4:
						if (thongTinHieuUng3D2 != null && thongTinHieuUng3D2.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						for (int i = 0; i < thongTinHieuUng3D.IdElement.Count; i++)
						{
							this.AnHienDoiTuong(this.GetIdObjetFromIdElement(thongTinHieuUng3D.IdElement[i].ToString()), false);
						}
						break;
					case 5:
						if (thongTinHieuUng3D2 != null && thongTinHieuUng3D2.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D.postition, ActionCode.AC_FLYTO);
						for (int i = 0; i < thongTinHieuUng3D.IdElement.Count; i++)
						{
							this.AnHienDoiTuong(this.GetIdObjetFromIdElement(thongTinHieuUng3D.IdElement[i].ToString()), true);
						}
						break;
					}
					this.indextrinhchieu++;
				}
				else if (this.ArrHieuUng != null && this.dangtrinhchieu && this.indextrinhchieu >= this.ArrHieuUng.Count)
				{
					MessageBox.Show("Đã hết các hiệu ứng");
					this.dangtrinhchieu = false;
					ThongTinHieuUng3D thongTinHieuUng3D2 = null;
					if (this.indextrinhchieu >= 1)
					{
						thongTinHieuUng3D2 = (this.ArrHieuUng[this.indextrinhchieu - 1] as ThongTinHieuUng3D);
					}
					if (thongTinHieuUng3D2 != null && thongTinHieuUng3D2.KieuHieuUng == 2)
					{
						this.time_nhapnhay.Enabled = false;
						this.time_nhapnhay.Stop();
						if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
						{
							for (int i = 0; i < this.arrobjhideshow.Count; i++)
							{
								this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
							}
						}
						this.hide = true;
					}
				}
				result = false;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00013100 File Offset: 0x00011300
		private void time_nhapnhay_Tick(object sender, EventArgs e)
		{
			try
			{
				if (this.hide)
				{
					if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
					{
						for (int i = 0; i < this.arrobjhideshow.Count; i++)
						{
							this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), false);
						}
					}
					this.hide = false;
				}
				else
				{
					if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
					{
						for (int i = 0; i < this.arrobjhideshow.Count; i++)
						{
							this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
						}
					}
					this.hide = true;
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		} 

		// Token: 0x0600006C RID: 108 RVA: 0x000131F8 File Offset: 0x000113F8
		private void t_HieuUngXoay_Tick(object sender, EventArgs e)
		{
			try
			{
				IPosition65 position = this.sgworld.Navigate.GetPosition(AltitudeTypeCode.ATC_TERRAIN_RELATIVE);
				position.Yaw += 5.0;
				this.sgworld.Navigate.SetPosition(position);
			}
			catch
			{
				this.t_HieuUngXoay.Enabled = false;
				this.t_HieuUngXoay.Stop();
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00013274 File Offset: 0x00011474
		private void ConvertTo3D_Load(object sender, EventArgs e)
		{
			try
			{
				 StaticObjects.DefineObject.handleWait = this;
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
				this.sgworld.OnLoadFinished += new _ISGWorld65Events_OnLoadFinishedEventHandler(this.OnProjectLoadFinished);

				this.sgworld.OnLButtonDown += new _ISGWorld65Events_OnLButtonDownEventHandler(this.sgworld_OnLButtonDown);
				this.sgworld.OnRButtonDown += new _ISGWorld65Events_OnRButtonDownEventHandler(this.sgworld_OnRButtonDown);
				this.sgworld.OnMouseWheel += new _ISGWorld65Events_OnMouseWheelEventHandler(this.sgworld_OnMouseWheel);

				string fileBanDo = this.FileBanDo;
				bool asynchronous = false;
				string empty = string.Empty;
				string empty2 = string.Empty;
				string text2 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".fly"
				});
				text2 = text2.Replace("\\\\", "\\");
				string text3 =  StaticObjects.DefineObject.DirectoryInstall + "\\tempfly.fly";
				text3 = text3.Replace("\\\\", "\\");
				if (!Directory.Exists( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text))
				{
					Directory.CreateDirectory( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path + "\\" + text);
				}
				if (!File.Exists(text2))
				{
					File.Copy(text3, text2, true);
				}
				this.sgworld.Project.Open(text2, asynchronous, empty, empty2);
				this.ChuyenDoi = new ElementMicroStationToObjectSkyLine();
				try
				{
					this.sgworld.Project.set_Settings("DisplaySun", true);
					this.sgworld.Project.set_Settings("RemoveSkylineCopyright", 1);
				}
				catch (Exception ex) { Console.WriteLine(ex.Message); }
				string text4 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".Zone"
				});
				text4 = text4.Replace("\\\\", "\\");
				string text5 =  StaticObjects.DefineObject.DirectoryInstall + "\\LechToaDo.Zone";
				text5 = text5.Replace("\\\\", "\\");
				if (!File.Exists(text4))
				{
					File.Copy(text5, text4, true);
				}
				this.ChuyenDoi.MoFileDoLech(text4);
				this.convert = new ConvertElementTo3DObject();
				this.convert.showdialogwait = true;
				 StaticObjects.DefineObject.Zone = this.ChuyenDoi.zone;
				 StaticObjects.DefineObject.KinhTuyenTruc = this.ChuyenDoi.kinhtuyen;
				 StaticObjects.DefineObject.TrungBinhLechX = this.ChuyenDoi.LechTrungBinhX;
				 StaticObjects.DefineObject.TrungBinhLechY = this.ChuyenDoi.LechTrungBinhY;
				string text6 = string.Concat(new string[]
				{
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Path,
					"\\",
					text,
					"\\",
					 StaticObjects.DefineObject.MicroApp.ActiveDesignFile.Name,
					".hu"
				});
				text6 = text6.Replace("\\\\", "\\");
				this.taohieuung = new TaoHieuUng(this.sgworld);
				this.taohieuung.ReadInfo(text6, ref this.ArrHieuUng);
				this.timer1.Enabled = true;
				this.timer1.Interval = 120000;
				this.timer1.Start();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Đã có sự cố xảy ra: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.DestroyHandle();
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000136FC File Offset: 0x000118FC
		private bool sgworld_OnMouseWheel(int Flags, short zDelta, int X, int Y)
		{
			bool result;
			try
			{
				if (this.ArrHieuUng != null && this.ArrHieuUng.Count > 0 && this.dangtrinhchieu && this.indextrinhchieu < this.ArrHieuUng.Count && this.indextrinhchieu >= 0)
				{
					ThongTinHieuUng3D thongTinHieuUng3D = null;
					ThongTinHieuUng3D thongTinHieuUng3D2;
					if (zDelta == 120)
					{
						thongTinHieuUng3D2 = (this.ArrHieuUng[this.indextrinhchieu] as ThongTinHieuUng3D);
						if (this.indextrinhchieu >= 1)
						{
							thongTinHieuUng3D = (this.ArrHieuUng[this.indextrinhchieu - 1] as ThongTinHieuUng3D);
						}
					}
					else
					{
						thongTinHieuUng3D2 = (this.ArrHieuUng[this.indextrinhchieu] as ThongTinHieuUng3D);
						if (this.indextrinhchieu < this.ArrHieuUng.Count - 1)
						{
							thongTinHieuUng3D = (this.ArrHieuUng[this.indextrinhchieu + 1] as ThongTinHieuUng3D);
						}
					}
					switch (thongTinHieuUng3D2.KieuHieuUng)
					{
					case 0:
						if (thongTinHieuUng3D != null && thongTinHieuUng3D.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D2.postition, ActionCode.AC_FLYTO);
						break;
					case 1:
						if (thongTinHieuUng3D != null && thongTinHieuUng3D.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D2.postition, ActionCode.AC_FLYTO);
						this.t_HieuUngXoay = new Timer();
						this.t_HieuUngXoay.Tick += this.t_HieuUngXoay_Tick;
						this.t_HieuUngXoay.Interval = 3000;
						this.t_HieuUngXoay.Enabled = true;
						this.t_HieuUngXoay.Start();
						break;
					case 2:
						if (thongTinHieuUng3D != null && thongTinHieuUng3D.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.arrobjhideshow = new ArrayList();
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D2.postition, ActionCode.AC_FLYTO);
						for (int i = 0; i < thongTinHieuUng3D2.IdElement.Count; i++)
						{
							this.arrobjhideshow.Add(this.GetIdObjetFromIdElement(thongTinHieuUng3D2.IdElement[i].ToString()));
						}
						this.time_nhapnhay = new Timer();
						this.time_nhapnhay.Tick += this.time_nhapnhay_Tick;
						this.time_nhapnhay.Interval = 600;
						this.time_nhapnhay.Enabled = true;
						this.time_nhapnhay.Start();
						this.hide = true;
						break;
					case 4:
						if (thongTinHieuUng3D != null && thongTinHieuUng3D.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						for (int i = 0; i < thongTinHieuUng3D2.IdElement.Count; i++)
						{
							this.AnHienDoiTuong(this.GetIdObjetFromIdElement(thongTinHieuUng3D2.IdElement[i].ToString()), false);
						}
						break;
					case 5:
						if (thongTinHieuUng3D != null && thongTinHieuUng3D.KieuHieuUng == 2)
						{
							this.time_nhapnhay.Enabled = false;
							this.time_nhapnhay.Stop();
							if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
							{
								for (int i = 0; i < this.arrobjhideshow.Count; i++)
								{
									this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
								}
							}
							this.hide = true;
						}
						this.sgworld.Navigate.FlyTo(thongTinHieuUng3D2.postition, ActionCode.AC_FLYTO);
						for (int i = 0; i < thongTinHieuUng3D2.IdElement.Count; i++)
						{
							this.AnHienDoiTuong(this.GetIdObjetFromIdElement(thongTinHieuUng3D2.IdElement[i].ToString()), true);
						}
						break;
					}
					if (zDelta == 120)
					{
						this.indextrinhchieu++;
					}
					else
					{
						this.indextrinhchieu--;
					}
					result = true;
				}
				else
				{
					if (this.ArrHieuUng != null && this.dangtrinhchieu && this.indextrinhchieu >= this.ArrHieuUng.Count)
					{
						if (this.indextrinhchieu >= 0)
						{
							MessageBox.Show("Đã hết các hiệu ứng");
							this.dangtrinhchieu = false;
							ThongTinHieuUng3D thongTinHieuUng3D = null;
							if (this.indextrinhchieu >= 1)
							{
								thongTinHieuUng3D = (this.ArrHieuUng[this.indextrinhchieu - 1] as ThongTinHieuUng3D);
							}
							if (thongTinHieuUng3D != null && thongTinHieuUng3D.KieuHieuUng == 2)
							{
								this.time_nhapnhay.Enabled = false;
								this.time_nhapnhay.Stop();
								if (this.arrobjhideshow != null && this.arrobjhideshow.Count > 0)
								{
									for (int i = 0; i < this.arrobjhideshow.Count; i++)
									{
										this.AnHienDoiTuong(this.arrobjhideshow[i].ToString(), true);
									}
								}
								this.hide = true;
							}
						}
					}
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002069 File Offset: 0x00000269
		private void HookManager_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00013E64 File Offset: 0x00012064
		private void HookManager_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (string.Format("{0}", e.KeyCode) == "Escape")
				{
					this.menuStrip1.Visible = true;
					this.splitContainer1.Panel1Collapsed = false;
					this.splitContainer1.Panel1.Show();
					this.splitContainer1.IsSplitterFixed = false;
					StartBarBusiness startBarBusiness = new StartBarBusiness();
					this.GoFullscreen(false);
					this.tắtTrìnhChiếuToolStripMenuItem_Click(sender, e);
				}
				else if (string.Format("{0}", e.KeyCode) == "F2" && this.dangtrinhchieu)
				{
					this.indextrinhchieu -= 2;
					this.sgworld_OnLButtonDown(0, 0, 0);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002069 File Offset: 0x00000269
		private void HookManager_KeyUp(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00013F54 File Offset: 0x00012154
		private bool sgworld_OnRButtonDown(int Flags, int X, int Y)
		{
			this.ObjectSelected = null;
			if (Flags == 2)
			{
				this.PostX = X;
				this.PostY = Y;
				IWorldPointInfo65 worldPointInfo = this.sgworld.Window.PixelToWorld(this.PostX, this.PostY, WorldPointType.WPT_ALL);
				if (worldPointInfo.ObjectID == "")
				{
					this.ObjectSelected = null;
					return false;
				}
				this.ObjectSelected = this.sgworld.Creator.GetObject(worldPointInfo.ObjectID);
				if (DefineObject.dlgDSDoiTuongAn != null && DefineObject.dlgDSDoiTuongAn.isShow)
				{
					ITerraExplorerObject65 terraExplorerObject = this.ObjectSelected as ITerraExplorerObject65;
					string id = terraExplorerObject.get_ClientData("IdElement");
					string itemName = this.sgworld.ProjectTree.GetItemName(terraExplorerObject.ID);
					DefineObject.dlgDSDoiTuongAn.InsertObject(id, itemName);
				}
			}
			return false;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002069 File Offset: 0x00000269
		private void OnProjectLoadFinished()
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002069 File Offset: 0x00000269
		private void scanToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002069 File Offset: 0x00000269
		private void điểmChuẩnToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0001404C File Offset: 0x0001224C
		private void mnu_TinhDoLech_Click(object sender, EventArgs e)
		{
			try
			{
				this.ChuyenDoi.TinhDoLechVaLuuFile();
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00014080 File Offset: 0x00012280
		private void mnu_QuetDiemChuan_Click(object sender, EventArgs e)
		{
			try
			{
				this.ChuyenDoi.QuetDiemChuan();
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000140B4 File Offset: 0x000122B4
		private void mnu_MoFileDoLech_Click(object sender, EventArgs e)
		{
			try
			{
				this.ChuyenDoi.MoFileDoLech(this.mnu_QuetDiemChuan, this.mnu_TinhDoLech);
			}
			catch
			{
				MessageBox.Show("Đây không phải là file chứa thông tin về độ lệch của tọa độ", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00014108 File Offset: 0x00012308
		private void mnu_ChuyenDoi_Click(object sender, EventArgs e)
		{
			try
			{
				this.ChuyenDoi.ChuyenDoi(this);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002069 File Offset: 0x00000269
		private void updateToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002069 File Offset: 0x00000269
		private void lưuFileToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00014140 File Offset: 0x00012340
		private void mnu_DatLaiThongTinChuyenDoi_Click(object sender, EventArgs e)
		{
			FrmThongTinChuyenDoi frmThongTinChuyenDoi = new FrmThongTinChuyenDoi();
			frmThongTinChuyenDoi.ShowDialog();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002069 File Offset: 0x00000269
		private void chuyểnThànhĐốiTượng3DToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002069 File Offset: 0x00000269
		private void chuyểnThànhĐốiTượng2DToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0001415C File Offset: 0x0001235C
		public void AnHienDoiTuong(string Id, bool hide)
		{
			try
			{
				this.sgworld.ProjectTree.SetVisibility(Id, hide);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00014198 File Offset: 0x00012398
		private void ẩnĐốiTượngToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ObjectSelected != null)
				{
					ITerraExplorerObject65 terraExplorerObject = this.ObjectSelected as ITerraExplorerObject65;
					this.ElementsHide.Add(terraExplorerObject);
					this.sgworld.ProjectTree.SetVisibility(terraExplorerObject.ID, false);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00014200 File Offset: 0x00012400
		private void hiệnĐốiTượngToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ElementsHide != null && this.ElementsHide.Count > 0)
				{
					for (int i = 0; i < this.ElementsHide.Count; i++)
					{
						ITerraExplorerObject65 terraExplorerObject = this.ElementsHide[i] as ITerraExplorerObject65;
						this.sgworld.ProjectTree.SetVisibility(terraExplorerObject.ID, true);
					}
					this.ElementsHide.Clear();
					this.ElementsHide = new ArrayList();
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000142A8 File Offset: 0x000124A8
		private void mnu_SaveFile_Click(object sender, EventArgs e)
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
				".fly"
			});
			text2 = text2.Replace("\\\\", "\\");
			if (!File.Exists(text2))
			{
				this.sgworld.Command.Execute(1004, 0);
			}
			else
			{
				this.sgworld.Project.Save();
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000142A8 File Offset: 0x000124A8
		public void SaveFile()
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
				".fly"
			});
			text2 = text2.Replace("\\\\", "\\");
			if (!File.Exists(text2))
			{
				this.sgworld.Command.Execute(1004, 0);
			}
			else
			{
				this.sgworld.Project.Save();
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000143DC File Offset: 0x000125DC
		private void mnu_ChuyenDoiTuong2DThanh3D_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ObjectSelected != null)
				{
					ITerraExplorerObject65 terraExplorerObject = this.ObjectSelected as ITerraExplorerObject65;
					string value = terraExplorerObject.get_ClientData("IdElement");
					string objectInfo = terraExplorerObject.get_ClientData("ObjectInfo");
					string itemName = this.sgworld.ProjectTree.GetItemName(terraExplorerObject.ID);
					int num = this.convert.ConvertObjectSkyLine2DToObjectSkyLine3D(Convert.ToInt64(value), objectInfo);
					if (num == 0)
					{
						MessageBox.Show("Chuyển đối tượng từ 2D sang 3D không thành công", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (num == 1)
					{
						this.sgworld.ProjectTree.DeleteItem(terraExplorerObject.ID);
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000144B4 File Offset: 0x000126B4
		private void mnu_ChuyenDoiTuong3DThanh2D_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ObjectSelected != null)
				{
					ITerraExplorerObject65 terraExplorerObject = this.ObjectSelected as ITerraExplorerObject65;
					string value = terraExplorerObject.get_ClientData("IdElement");
					string objectInfo = terraExplorerObject.get_ClientData("ObjectInfo");
					string itemName = this.sgworld.ProjectTree.GetItemName(terraExplorerObject.ID);
					int num = this.convert.ConvertObjectSkyLine3DToObjectSkyLine2D(Convert.ToInt64(value), objectInfo);
					if (num == 0)
					{
						MessageBox.Show("Chuyển đối tượng từ 3D sang 2D không thành công", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (num == 1)
					{
						this.sgworld.ProjectTree.DeleteItem(terraExplorerObject.ID);
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0001458C File Offset: 0x0001278C
		private void GoFullscreen(bool fullscreen)
		{
			if (fullscreen)
			{
				base.WindowState = FormWindowState.Normal;
				base.FormBorderStyle = FormBorderStyle.None;
				base.Bounds = Screen.PrimaryScreen.Bounds;
			}
			else
			{
				base.WindowState = FormWindowState.Maximized;
				base.FormBorderStyle = FormBorderStyle.Sizable;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000145DC File Offset: 0x000127DC
		private void toànMànHìnhToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				this.menuStrip1.Visible = false;
				this.splitContainer1.Panel1Collapsed = true;
				this.splitContainer1.Panel1.Hide();
				this.splitContainer1.IsSplitterFixed = true;
				StartBarBusiness startBarBusiness = new StartBarBusiness();
				this.GoFullscreen(true);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00014668 File Offset: 0x00012868
		private void mnu_TaoTrinhChieu_Click(object sender, EventArgs e)
		{
			try
			{
				FrmHieuUng frmHieuUng = new FrmHieuUng();
				frmHieuUng.ArrHieuUng = this.ArrHieuUng;
				frmHieuUng.TopMost = true;
				frmHieuUng.Show(this);
				DefineObject.dlgHieuUng = frmHieuUng;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000146B8 File Offset: 0x000128B8
		private void thanhĐiềuKhiểnSángTốiToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				this.sgworld.Command.Execute(1065, 4);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000146FC File Offset: 0x000128FC
		public IPosition65 GetPosittion()
		{
			IPosition65 result;
			try
			{
				IPosition65 position = this.sgworld.Navigate.GetPosition(AltitudeTypeCode.ATC_TERRAIN_ABSOLUTE);
				result = position;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0001473C File Offset: 0x0001293C
		private void mnu_TrinhChieu_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ArrHieuUng == null || this.ArrHieuUng.Count <= 0)
				{
					MessageBox.Show("Chưa có nội dung để trình chiếu, hãy tạo trình chiếu", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					this.indextrinhchieu = 0;
					this.dangtrinhchieu = true;
					this.menuStrip1.Visible = false;
					this.splitContainer1.Panel1Collapsed = true;
					this.splitContainer1.Panel1.Hide();
					this.splitContainer1.IsSplitterFixed = true;
					StartBarBusiness startBarBusiness = new StartBarBusiness();
					this.GoFullscreen(true);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000147F0 File Offset: 0x000129F0
		private void PrintRecursive(TreeNode treeNode)
		{
			Debug.WriteLine(treeNode.Text);
			MessageBox.Show(treeNode.Text);
			foreach (object obj in treeNode.Nodes)
			{
				TreeNode treeNode2 = (TreeNode)obj;
				this.PrintRecursive(treeNode2);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00014870 File Offset: 0x00012A70
		private void CallRecursive(TreeView treeView)
		{
			TreeNodeCollection nodes = treeView.Nodes;
			foreach (object obj in nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				this.PrintRecursive(treeNode);
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000148DC File Offset: 0x00012ADC
		public string IdGetNode(string IdElement)
		{
			string result;
			try
			{
				int num = 0;
				int num2 = 0;
				int i = 0;
				while (i < 500)
				{
					if (num2 >= 1000)
					{
						num++;
						i = 0;
						num2 = 0;
					}
					string objectID = num.ToString() + "_" + num2.ToString();
					ITerraExplorerObject65 terraExplorerObject = null;
					try
					{
						terraExplorerObject = this.sgworld.Creator.GetObject(objectID);
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					if (terraExplorerObject != null && terraExplorerObject.ID != "")
					{
						string a = terraExplorerObject.get_ClientData("IdElement");
						string itemName = this.sgworld.ProjectTree.GetItemName(terraExplorerObject.ID);
						if (a == IdElement)
						{
							return terraExplorerObject.ID;
						}
					}
					else
					{
						i++;
					}
					num2++;
				}
				result = "";
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000148DC File Offset: 0x00012ADC
		public string GetIdObjetFromIdElement(string IdElement)
		{
			string result;
			try
			{
				int num = 0;
				int num2 = 0;
				int i = 0;
				while (i < 500)
				{
					if (num2 >= 1000)
					{
						num++;
						i = 0;
						num2 = 0;
					}
					string objectID = num.ToString() + "_" + num2.ToString();
					ITerraExplorerObject65 terraExplorerObject = null;
					try
					{
						terraExplorerObject = this.sgworld.Creator.GetObject(objectID);
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					if (terraExplorerObject != null && terraExplorerObject.ID != "")
					{
						string a = terraExplorerObject.get_ClientData("IdElement");
						string itemName = this.sgworld.ProjectTree.GetItemName(terraExplorerObject.ID);
						if (a == IdElement)
						{
							return terraExplorerObject.ID;
						}
					}
					else
					{
						i++;
					}
					num2++;
				}
				result = "";
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002069 File Offset: 0x00000269
		private void mnu_Open_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00014A08 File Offset: 0x00012C08
		private void mnu_MoTrinhChieu_Click(object sender, EventArgs e)
		{
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "File hiệu ứng 3D|*.hu; *.hu";
				openFileDialog.Title = "Mở file hiệu ứng 3D";
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					TaoHieuUng taoHieuUng = new TaoHieuUng(this.sgworld);
					this.ArrHieuUng = new ArrayList();
					taoHieuUng.ReadInfo(openFileDialog.FileName, ref this.ArrHieuUng);
				}
				else
				{
					MessageBox.Show("Không mở được file bản đồ 3D", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00014AA4 File Offset: 0x00012CA4
		private void tắtTrìnhChiếuToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this.t_HieuUngXoay != null)
			{
				this.t_HieuUngXoay.Enabled = false;
				this.t_HieuUngXoay.Stop();
			}
			if (this.ArrHieuUng != null && this.ArrHieuUng.Count > 0 && this.dangtrinhchieu && this.indextrinhchieu < this.ArrHieuUng.Count && this.indextrinhchieu >= 0)
			{
				ThongTinHieuUng3D thongTinHieuUng3D = this.ArrHieuUng[this.indextrinhchieu - 1] as ThongTinHieuUng3D;
				this.sgworld.Navigate.FlyTo(thongTinHieuUng3D.postition, ActionCode.AC_FLYTO);
			}
			this.dangtrinhchieu = false;
			this.indextrinhchieu = 0;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00014B60 File Offset: 0x00012D60
		private void mnu_ChuyenNhanh_Click(object sender, EventArgs e)
		{
			try
			{
				this.chuyen3d = new ChuyenNhanhSang3D();
				this.chuyen3d.showdialogwait = true;
				if (!this.chuyen3d.ChuyenNhanh(false))
				{
				}
				this.chuyen3d.ShowObjectSlyLine(true);
				this.mnu_SaveFile_Click(sender, e);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00014BC8 File Offset: 0x00012DC8
		private void mnu_ChuyenCacDoiTuongDuocChon_Click(object sender, EventArgs e)
		{
			try
			{
				ElementEnumerator selectedElements =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
				if (selectedElements != null)
				{
					ArrayList arrayList = new ArrayList();
					while (selectedElements.MoveNext())
					{
						Element element = selectedElements.Current;
						arrayList.Add(element.ID);
					}
					ChuyenNhanhSang3D chuyenNhanhSang3D = new ChuyenNhanhSang3D();
					chuyenNhanhSang3D.Object3ds = new ArrayList();
					chuyenNhanhSang3D.CapNhat_CacDoiTuongDaChon(arrayList);
					chuyenNhanhSang3D.ShowObjectSlyLine(false);
					this.mnu_SaveFile_Click(sender, e);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00014C64 File Offset: 0x00012E64
		private void mnu_Update_Click(object sender, EventArgs e)
		{
			try
			{
				this.chuyen3d = new ChuyenNhanhSang3D();
				if (!this.chuyen3d.CapNhat())
				{
					this.chuyen3d.ChuyenNhanh(false);
				}
				this.chuyen3d.ShowObjectSlyLine(true);
				this.mnu_SaveFile_Click(sender, e);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00014CCC File Offset: 0x00012ECC
		private void findObjectsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this.ObjectSelected != null)
			{
				ITerraExplorerObject65 terraExplorerObject = this.ObjectSelected as ITerraExplorerObject65;
				string idElement = terraExplorerObject.get_ClientData("IdElement");
				string itemName = this.sgworld.ProjectTree.GetItemName(terraExplorerObject.ID);
				string idObjetFromIdElement = this.GetIdObjetFromIdElement(idElement);
				MessageBox.Show(idObjetFromIdElement);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00014D2C File Offset: 0x00012F2C
		private void mnu_XoaCacDoiTuongDuocChon_Click(object sender, EventArgs e)
		{
			try
			{
				ElementEnumerator selectedElements =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
				if (selectedElements != null)
				{
					ArrayList arrayList = new ArrayList();
					while (selectedElements.MoveNext())
					{
						Element element = selectedElements.Current;
						arrayList.Add(element.ID);
					}
					if (arrayList.Count > 0)
					{
						int num = 0;
						int num2 = 0;
						int i = 0;
						ArrayList arrayList2 = new ArrayList();
						while (i < 300)
						{
							if (num2 >= 1000)
							{
								num++;
								i = 0;
								num2 = 0;
							}
							string objectID = num.ToString() + "_" + num2.ToString();
							ITerraExplorerObject65 terraExplorerObject = null;
							try
							{
								terraExplorerObject = this.sgworld.Creator.GetObject(objectID);
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
							if (terraExplorerObject != null && terraExplorerObject.ID != "")
							{
								ObjectSkyLineInfo objectSkyLineInfo = new ObjectSkyLineInfo();
								objectSkyLineInfo.Id = terraExplorerObject.ID;
								objectSkyLineInfo.Info = new MasterElement3D();
								string xml = terraExplorerObject.get_ClientData("ObjectInfo");
								if (objectSkyLineInfo.Info.XMLToObject(xml))
								{
									arrayList2.Add(objectSkyLineInfo);
								}
							}
							else
							{
								i++;
							}
							num2++;
						}
						if (arrayList2.Count > 0)
						{
							for (int j = 0; j < arrayList.Count; j++)
							{
								for (int k = 0; k < arrayList2.Count; k++)
								{
									if (arrayList[j].ToString() == ((ObjectSkyLineInfo)arrayList2[k]).Info.Id.ToString())
									{
										this.sgworld.ProjectTree.DeleteItem(((ObjectSkyLineInfo)arrayList2[k]).Id);
										arrayList2.RemoveAt(k);
										break;
									}
									if (((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement != null && ((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement.Count > 0)
									{
										bool flag = false;
										for (int l = 0; l < ((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement.Count; l++)
										{
											if (arrayList[j].ToString() == (((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement[l] as SlaverElement3D).Id.ToString())
											{
												this.sgworld.ProjectTree.DeleteItem(((ObjectSkyLineInfo)arrayList2[k]).Id);
												arrayList2.RemoveAt(k);
												break;
											}
										}
										if (flag)
										{
											break;
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000150C8 File Offset: 0x000132C8
		private void mnu_CapNhatCacDoiTuongDuocChon_Click(object sender, EventArgs e)
		{
			try
			{
				ElementEnumerator selectedElements =  StaticObjects.DefineObject.MicroApp.ActiveModelReference.GetSelectedElements();
				if (selectedElements != null)
				{
					ArrayList arrayList = new ArrayList();
					while (selectedElements.MoveNext())
					{
						Element element = selectedElements.Current;
						arrayList.Add(element.ID);
					}
					if (arrayList.Count > 0)
					{
						int num = 0;
						int num2 = 0;
						int i = 0;
						ArrayList arrayList2 = new ArrayList();
						ArrayList arrayList3 = new ArrayList();
						while (i < 300)
						{
							if (num2 >= 1000)
							{
								num++;
								i = 0;
								num2 = 0;
							}
							string objectID = num.ToString() + "_" + num2.ToString();
							ITerraExplorerObject65 terraExplorerObject = null;
							try
							{
								terraExplorerObject = this.sgworld.Creator.GetObject(objectID);
							}
							catch (Exception ex) { Console.WriteLine(ex.Message); }
							if (terraExplorerObject != null && terraExplorerObject.ID != "")
							{
								ObjectSkyLineInfo objectSkyLineInfo = new ObjectSkyLineInfo();
								objectSkyLineInfo.Id = terraExplorerObject.ID;
								objectSkyLineInfo.Info = new MasterElement3D();
								string xml = terraExplorerObject.get_ClientData("ObjectInfo");
								if (objectSkyLineInfo.Info.XMLToObject(xml))
								{
									arrayList2.Add(objectSkyLineInfo);
								}
							}
							else
							{
								i++;
							}
							num2++;
						}
						if (arrayList2.Count > 0)
						{
							for (int j = 0; j < arrayList.Count; j++)
							{
								int num3 = -1;
								for (int k = 0; k < arrayList2.Count; k++)
								{
									string a = arrayList[j].ToString();
									long id = ((ObjectSkyLineInfo)arrayList2[k]).Info.Id;
									if (a == id.ToString())
									{
										this.sgworld.ProjectTree.DeleteItem(((ObjectSkyLineInfo)arrayList2[k]).Id);
										num3 = k;
										break;
									}
									if (((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement != null && ((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement.Count > 0)
									{
										bool flag = false;
										for (int l = 0; l < ((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement.Count; l++)
										{
											string a2 = arrayList[j].ToString();
											id = (((ObjectSkyLineInfo)arrayList2[k]).Info.SlaverElement[l] as SlaverElement3D).Id;
											if (a2 == id.ToString())
											{
												this.sgworld.ProjectTree.DeleteItem(((ObjectSkyLineInfo)arrayList2[k]).Id);
												num3 = k;
												break;
											}
										}
										if (flag)
										{
											break;
										}
									}
								}
								if (num3 >= 0)
								{
									bool flag = false;
									for (int m = 0; m < arrayList.Count; m++)
									{
										long id = (arrayList2[num3] as ObjectSkyLineInfo).Info.Id;
										if (id.ToString() == arrayList[m].ToString())
										{
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										try
										{
											ModelReference activeModelReference =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
											long id = (arrayList2[num3] as ObjectSkyLineInfo).Info.Id;
											Element elementByID = activeModelReference.GetElementByID(ref id);
											if (elementByID != null)
											{
												arrayList3.Add(elementByID.ID);
											}
										}
										catch (Exception ex) { Console.WriteLine(ex.Message); }
									}
									if ((arrayList2[num3] as ObjectSkyLineInfo).Info.SlaverElement != null && (arrayList2[num3] as ObjectSkyLineInfo).Info.SlaverElement.Count > 0)
									{
										for (int n = 0; n < (arrayList2[num3] as ObjectSkyLineInfo).Info.SlaverElement.Count; n++)
										{
											flag = false;
											for (int num4 = 0; num4 < arrayList.Count; num4++)
											{
												long id = ((arrayList2[num3] as ObjectSkyLineInfo).Info.SlaverElement[n] as SlaverElement3D).Id;
												if (id.ToString() == arrayList[num4].ToString())
												{
													flag = true;
													break;
												}
											}
											if (!flag)
											{
												try
												{
													ModelReference activeModelReference2 =  StaticObjects.DefineObject.MicroApp.ActiveModelReference;
													long id = ((arrayList2[num3] as ObjectSkyLineInfo).Info.SlaverElement[n] as SlaverElement3D).Id;
													Element elementByID = activeModelReference2.GetElementByID(ref id);
													if (elementByID != null)
													{
														arrayList3.Add(elementByID.ID);
													}
												}
												catch (Exception ex) { Console.WriteLine(ex.Message); }
											}
										}
									}
									arrayList2.RemoveAt(num3);
								}
							}
							if (arrayList3.Count > 0)
							{
								for (int j = 0; j < arrayList3.Count; j++)
								{
									arrayList.Add(arrayList3[j]);
								}
							}
							ChuyenNhanhSang3D chuyenNhanhSang3D = new ChuyenNhanhSang3D();
							chuyenNhanhSang3D.Object3ds = new ArrayList();
							chuyenNhanhSang3D.CapNhat_CacDoiTuongDaChon(arrayList);
							chuyenNhanhSang3D.ShowObjectSlyLine(false);
							this.mnu_SaveFile_Click(sender, e);
						}
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00015744 File Offset: 0x00013944
		private void mnu_DoiMauDem_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ObjectSelected != null)
				{
					ITerraExplorerObject65 terraExplorerObject = this.ObjectSelected as ITerraExplorerObject65;
					string text = terraExplorerObject.get_ClientData("IdElement");
					string text2 = terraExplorerObject.get_ClientData("ObjectInfo");
					string itemName = this.sgworld.ProjectTree.GetItemName(terraExplorerObject.ID);
					ArrayList arrayList = new ArrayList();
					if (text2 == null || text2.Trim() == "")
					{
						MessageBox.Show("Không có định nghĩa về đối tượng này", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else
					{
						MasterElement3D masterElement3D = new MasterElement3D();
						if (!masterElement3D.XMLToObject(text2))
						{
							MessageBox.Show("Không có định nghĩa về đối tượng này", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else if (!File.Exists(masterElement3D.FileImage))
						{
							MessageBox.Show("Không tìm thấy file ảnh", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							Bitmap bitmap = new Bitmap(masterElement3D.FileImage);
							Random random = new Random();
							Random random2 = new Random();
							for (int i = 0; i < 1000; i++)
							{
								Color pixel = bitmap.GetPixel(random.Next(bitmap.Width), random2.Next(bitmap.Height));
								bool flag = false;
								for (int j = 0; j < arrayList.Count; j++)
								{
									if (pixel.ToArgb() == ((Color)arrayList[j]).ToArgb())
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									arrayList.Add(pixel);
								}
							}
							bitmap.Dispose();
							FrmDoiMauChoDoiTuong frmDoiMauChoDoiTuong = new FrmDoiMauChoDoiTuong();
							frmDoiMauChoDoiTuong.ArrColor = arrayList;
							frmDoiMauChoDoiTuong.filename = masterElement3D.FileImage;
							frmDoiMauChoDoiTuong.ShowDialog();
							if (frmDoiMauChoDoiTuong.DoiDuoc)
							{
								ObjectTypeCode objectType = terraExplorerObject.ObjectType;
								if (terraExplorerObject.ObjectType == ObjectTypeCode.OT_LABEL)
								{
									ITerrainLabel65 terrainLabel = terraExplorerObject as ITerrainLabel65;
									terrainLabel.ImageFileName = frmDoiMauChoDoiTuong.fileout;
								}
								else if (terraExplorerObject.ObjectType == ObjectTypeCode.OT_POLYGON)
								{
									ITerrainPolygon65 terrainPolygon = terraExplorerObject as ITerrainPolygon65;
									terrainPolygon.FillStyle.Texture.FileName = frmDoiMauChoDoiTuong.fileout;
								}
							}
						}
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000159DC File Offset: 0x00013BDC
		private void SelectObjectInArea(ref ArrayList Objs, string parent, string nodeid)
		{
			try
			{
				string nextItem = this.sgworld.ProjectTree.GetNextItem(nodeid, ItemCode.NEXT);
				if (nextItem != null && nextItem != "")
				{
					try
					{
						ITerraExplorerObject65 @object = this.sgworld.Creator.GetObject(nextItem);
						if (@object != null)
						{
							Objs.Add(@object);
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					this.SelectObjectInArea(ref Objs, parent, nextItem);
				}
				string nextItem2 = this.sgworld.ProjectTree.GetNextItem(nodeid, ItemCode.CHILD);
				if (nextItem2 != null && nextItem2 != "")
				{
					try
					{
						ITerraExplorerObject65 @object = this.sgworld.Creator.GetObject(nextItem2);
						if (@object != null)
						{
							Objs.Add(@object);
						}
					}
					catch (Exception ex) { Console.WriteLine(ex.Message); }
					this.SelectObjectInArea(ref Objs, nodeid, nextItem2);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00015AEC File Offset: 0x00013CEC
		private void toolStripMenuItem3_Click(object sender, EventArgs e)
		{
			try
			{
				ArrayList arrayList = new ArrayList();
				this.SelectObjectInArea(ref arrayList, "", "");
				MessageBox.Show(arrayList.Count.ToString());
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00015B44 File Offset: 0x00013D44
		private void timer1_Tick(object sender, EventArgs e)
		{
			try
			{
				this.mnu_SaveFile_Click(sender, e);
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x04000012 RID: 18
		public SGWorld65 sgworld;

		// Token: 0x04000013 RID: 19
		public string FileBanDo = "";

		// Token: 0x04000014 RID: 20
		private ElementMicroStationToObjectSkyLine ChuyenDoi;

		// Token: 0x04000015 RID: 21
		private int PostX;

		// Token: 0x04000016 RID: 22
		private int PostY;

		// Token: 0x04000017 RID: 23
		private object ObjectSelected;

		// Token: 0x04000018 RID: 24
		public ArrayList ElementsHide = new ArrayList();

		// Token: 0x04000019 RID: 25
		public ConvertElementTo3DObject convert;

		// Token: 0x0400001A RID: 26
		public ChuyenNhanhSang3D chuyen3d;

		// Token: 0x0400001B RID: 27
		public ArrayList ArrHieuUng;

		// Token: 0x0400001C RID: 28
		public TaoHieuUng taohieuung;

		// Token: 0x0400001D RID: 29
		public bool dangtrinhchieu = false;

		// Token: 0x0400001E RID: 30
		public int indextrinhchieu = 0;

		// Token: 0x0400001F RID: 31
		private ThongTinHieuUng3D HieuUngXoay;

		// Token: 0x04000020 RID: 32
		private Timer time_nhapnhay = new Timer();

		// Token: 0x04000021 RID: 33
		private bool hide = true;

		// Token: 0x04000022 RID: 34
		private ArrayList arrobjhideshow = new ArrayList();

		// Token: 0x04000023 RID: 35
		private Timer t_HieuUngXoay = null;
	}
}
