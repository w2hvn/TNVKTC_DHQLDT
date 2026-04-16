using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CellBusiness;
using Objects;
using StaticObjects;
using TaoVungVaDemMau;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000020 RID: 32
	public partial class FrmTabCell : Form
	{
		// Token: 0x06000226 RID: 550 RVA: 0x00034F58 File Offset: 0x00033158
		public void TabToolsInit()
		{
			try
			{
				this.t_Tools = new TabPage();
				this.Tab_Main.Controls.Add(this.t_Tools);
				this.t_Tools.AutoScroll = true;
				this.t_Tools.ImageKey = "(none)";
				this.t_Tools.Location = new Point(4, 22);
				this.t_Tools.Name = "t_Tools";
				this.t_Tools.Size = new Size(591, 59);
				this.t_Tools.TabIndex = 6;
				this.t_Tools.Text = "Công cụ";
				this.t_Tools.ToolTipText = "Công cụ tác nghiệp";
				this.t_Tools.UseVisualStyleBackColor = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function TabToolsInit is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00035058 File Offset: 0x00033258
		public void Init()
		{
			try
			{
				FrmProgress frmProgress = new FrmProgress();
				frmProgress.Init(30);
				frmProgress.InsertTitle("Xin hãy đợi, chương trình đang load dữ liệu.");
				frmProgress.Show();
				frmProgress.InsertPost(1);
				if (this.width == 0)
				{
				}
				this.lv_CongCu.SelectedIndexChanged += this.lv_CongCu_SelectedIndexChanged;
				this.lv_KHQSTD.SelectedIndexChanged += this.lv_KHQSTD_SelectedIndexChanged;
				this.lv_HDTC.SelectedIndexChanged += this.lv_HDTC_SelectedIndexChanged;
				this.lv_CoTa.SelectedIndexChanged += this.lv_CoTa_SelectedIndexChanged;
				this.lv_CoDich.SelectedIndexChanged += this.lv_CoDich_SelectedIndexChanged;
				this.lv_CoBC.SelectedIndexChanged += this.lv_CoBC_SelectedIndexChanged;
				this.lv_SCHPT.SelectedIndexChanged += this.lv_SCHPT_SelectedIndexChanged;
				this.lv_SCHPS.SelectedIndexChanged += this.lv_SCHPS_SelectedIndexChanged;
				this.lv_BB.SelectedIndexChanged += this.lv_BB_SelectedIndexChanged;
				this.lv_TTG.SelectedIndexChanged += this.lv_TTG_SelectedIndexChanged;
				this.lv_PB.SelectedIndexChanged += this.lv_PB_SelectedIndexChanged;
				this.lv_PK.SelectedIndexChanged += this.lv_PK_SelectedIndexChanged;
				this.lv_KQ.SelectedIndexChanged += this.lv_KQ_SelectedIndexChanged;
				this.lv_TSQB.SelectedIndexChanged += this.lv_TSQB_SelectedIndexChanged;
				this.lv_DC.SelectedIndexChanged += this.lv_DC_SelectedIndexChanged;
				this.lv_TT.SelectedIndexChanged += this.lv_TT_SelectedIndexChanged;
				this.lv_TCDT.SelectedIndexChanged += this.lv_TCDT_SelectedIndexChanged;
				this.lv_CB.SelectedIndexChanged += this.lv_CB_SelectedIndexChanged;
				this.lv_HH.SelectedIndexChanged += this.lv_HH_SelectedIndexChanged;
				this.lv_HQ.SelectedIndexChanged += this.lv_HQ_SelectedIndexChanged;
				this.lv_QSDP.SelectedIndexChanged += this.lv_QSDP_SelectedIndexChanged;
				this.lv_DBDV.SelectedIndexChanged += this.lv_DBDV_SelectedIndexChanged;
				this.lv_BDBP.SelectedIndexChanged += this.lv_BDBP_SelectedIndexChanged;
				this.lv_BLLD.SelectedIndexChanged += this.lv_BLLD_SelectedIndexChanged;
				this.lv_HC.SelectedIndexChanged += this.lv_HC_SelectedIndexChanged;
				this.lv_KT.SelectedIndexChanged += this.lv_KT_SelectedIndexChanged;
				this.lv_QY.SelectedIndexChanged += this.lv_QY_SelectedIndexChanged;
				this.lv_CHCN.SelectedIndexChanged += this.lv_CHCN_SelectedIndexChanged;
				this.lv_TBTTHL.SelectedIndexChanged += this.lv_TBTTHL_SelectedIndexChanged;
				this.t_KHQSTD.Controls.Add(this.lv_KHQSTD);
				this.t_HDTC.Controls.Add(this.lv_HDTC);
				this.t_CoChiHuyTa.Controls.Add(this.lv_CoTa);
				this.t_CoChiHuyDich.Controls.Add(this.lv_CoDich);
				this.t_CoBinhChung.Controls.Add(this.lv_CoBC);
				this.t_SCHPT.Controls.Add(this.lv_SCHPT);
				this.t_SCHPS.Controls.Add(this.lv_SCHPS);
				this.t_BB.Controls.Add(this.lv_BB);
				this.t_TTG.Controls.Add(this.lv_TTG);
				this.t_PB.Controls.Add(this.lv_PB);
				this.t_PK.Controls.Add(this.lv_PK);
				this.t_KQ.Controls.Add(this.lv_KQ);
				this.t_TS.Controls.Add(this.lv_TSQB);
				this.t_DC.Controls.Add(this.lv_DC);
				this.t_TT.Controls.Add(this.lv_TT);
				this.t_TCDT.Controls.Add(this.lv_TCDT);
				this.t_CB.Controls.Add(this.lv_CB);
				this.t_HH.Controls.Add(this.lv_HH);
				this.t_HQ.Controls.Add(this.lv_HQ);
				this.t_QSDP.Controls.Add(this.lv_QSDP);
				this.t_DBDV.Controls.Add(this.lv_DBDV);
				this.t_BDBP.Controls.Add(this.lv_BDBP);
				this.t_BLLD.Controls.Add(this.lv_BLLD);
				this.t_HC.Controls.Add(this.lv_HC);
				this.t_KT.Controls.Add(this.lv_KT);
				this.t_QY.Controls.Add(this.lv_QY);
				this.t_CHCN.Controls.Add(this.lv_CHCN);
				this.t_TBTTHL.Controls.Add(this.lv_TBTTHL);
				this.Tab_Main.Dock = DockStyle.Fill;
				this.lv_CongCu.Scrollable = false;
				this.lv_KHQSTD.Scrollable = false;
				this.lv_HDTC.Scrollable = false;
				this.lv_CoTa.Scrollable = false;
				this.lv_CoDich.Scrollable = false;
				this.lv_CoBC.Scrollable = false;
				this.lv_SCHPT.Scrollable = false;
				this.lv_SCHPS.Scrollable = false;
				this.lv_BB.Scrollable = false;
				this.lv_TTG.Scrollable = false;
				this.lv_PB.Scrollable = false;
				this.lv_PK.Scrollable = false;
				this.lv_KQ.Scrollable = false;
				this.lv_TSQB.Scrollable = false;
				this.lv_DC.Scrollable = false;
				this.lv_TT.Scrollable = false;
				this.lv_TCDT.Scrollable = false;
				this.lv_CB.Scrollable = false;
				this.lv_HH.Scrollable = false;
				this.lv_HQ.Scrollable = false;
				this.lv_QSDP.Scrollable = false;
				this.lv_DBDV.Scrollable = false;
				this.lv_BDBP.Scrollable = false;
				this.lv_BLLD.Scrollable = false;
				this.lv_HC.Scrollable = false;
				this.lv_KT.Scrollable = false;
				this.lv_QY.Scrollable = false;
				this.lv_CHCN.Scrollable = false;
				this.lv_TBTTHL.Scrollable = false;
				this.lv_CongCu.BorderStyle = BorderStyle.None;
				this.lv_KHQSTD.BorderStyle = BorderStyle.None;
				this.lv_HDTC.BorderStyle = BorderStyle.None;
				this.lv_CoTa.BorderStyle = BorderStyle.None;
				this.lv_CoDich.BorderStyle = BorderStyle.None;
				this.lv_CoBC.BorderStyle = BorderStyle.None;
				this.lv_SCHPT.BorderStyle = BorderStyle.None;
				this.lv_SCHPS.BorderStyle = BorderStyle.None;
				this.lv_BB.BorderStyle = BorderStyle.None;
				this.lv_TTG.BorderStyle = BorderStyle.None;
				this.lv_PB.BorderStyle = BorderStyle.None;
				this.lv_PK.BorderStyle = BorderStyle.None;
				this.lv_KQ.BorderStyle = BorderStyle.None;
				this.lv_TSQB.BorderStyle = BorderStyle.None;
				this.lv_DC.BorderStyle = BorderStyle.None;
				this.lv_TT.BorderStyle = BorderStyle.None;
				this.lv_TCDT.BorderStyle = BorderStyle.None;
				this.lv_CB.BorderStyle = BorderStyle.None;
				this.lv_HH.BorderStyle = BorderStyle.None;
				this.lv_HQ.BorderStyle = BorderStyle.None;
				this.lv_QSDP.BorderStyle = BorderStyle.None;
				this.lv_DBDV.BorderStyle = BorderStyle.None;
				this.lv_BDBP.BorderStyle = BorderStyle.None;
				this.lv_BLLD.BorderStyle = BorderStyle.None;
				this.lv_HC.BorderStyle = BorderStyle.None;
				this.lv_KT.BorderStyle = BorderStyle.None;
				this.lv_QY.BorderStyle = BorderStyle.None;
				this.lv_CHCN.BorderStyle = BorderStyle.None;
				this.lv_TBTTHL.BorderStyle = BorderStyle.None;
				this.Tab_Main.Dock = DockStyle.Fill;
				Rectangle bounds = Screen.PrimaryScreen.Bounds;
				this.buttom = bounds.Height;
				Rectangle bound = TaskBarProcess.GetBound();
				if (TaskBarProcess.CheckShow() == 0)
				{
					bound = TaskBarProcess.GetBound();
					this.buttom = bound.Y;
				}
				if (this.state == 0)
				{
					this.state = 1;
					this.height = 100;
					this.top = 25;
				}
				if (this.state == 1)
				{
					base.Top = this.top;
					base.Left = 0;
					base.Width = bounds.Width;
					base.Height = this.height;
					this.Tab_Main.Alignment = TabAlignment.Top;
				}
				else if (this.state == 2)
				{
					base.Top = this.top;
					base.Left = 0;
					base.Height = this.buttom - this.top;
					base.Width = this.width;
					this.Tab_Main.Alignment = TabAlignment.Left;
				}
				else if (this.state == 3)
				{
					base.Top = this.top;
					base.Left = bounds.Width - this.width;
					base.Height = this.buttom - this.top;
					base.Width = this.width;
					this.Tab_Main.Alignment = TabAlignment.Right;
				}
				else if (this.state == 4)
				{
					base.Top = this.buttom - this.height;
					base.Left = 0;
					base.Width = bounds.Width;
					base.Height = bound.Height - this.top;
					this.Tab_Main.Alignment = TabAlignment.Bottom;
				}
				this.TaoToolTip();
				CellBusiness.LoadCell loadCell = new CellBusiness.LoadCell();
				Size size = default(Size);
				frmProgress.InsertPost(1);
				loadCell.ShowCell(this.lv_KHQSTD, this.im_KHQSTD, "td", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(2);
				loadCell.ShowCell(this.lv_HDTC, this.im_HDTC, "hdtc", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(3);
				loadCell.ShowCell(this.lv_CoTa, this.im_CoTa, "sch\\ta", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(4);
				loadCell.ShowCell(this.lv_CoDich, this.im_CoDich, "sch\\dich", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(5);
				loadCell.ShowCell(this.lv_CoBC, this.im_CoBC, "sch\\bc", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(6);
				loadCell.ShowCell(this.lv_SCHPT, this.im_SCHPT, "sch\\pt", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(7);
				loadCell.ShowCell(this.lv_SCHPS, this.im_SCHPS, "sch\\ps", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(8);
				loadCell.ShowCell(this.lv_BB, this.im_BB, "bb", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(9);
				loadCell.ShowCell(this.lv_TTG, this.im_TTG, "ttg", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(10);
				loadCell.ShowCell(this.lv_PB, this.im_PB, "pb", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(11);
				loadCell.ShowCell(this.lv_PK, this.im_PK, "pk", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(12);
				loadCell.ShowCell(this.lv_KQ, this.im_KQ, "kq", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(13);
				loadCell.ShowCell(this.lv_TSQB, this.im_TSQB, "ts", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(14);
				loadCell.ShowCell(this.lv_DC, this.im_DC, "dc", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(15);
				loadCell.ShowCell(this.lv_TT, this.im_TT, "tt", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(16);
				loadCell.ShowCell(this.lv_TCDT, this.im_TCDT, "tcdt", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(17);
				loadCell.ShowCell(this.lv_CB, this.im_CB, "cb", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(18);
				loadCell.ShowCell(this.lv_HH, this.im_HH, "hh", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(19);
				loadCell.ShowCell(this.lv_HQ, this.im_HQ, "hq", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(20);
				loadCell.ShowCell(this.lv_QSDP, this.im_QSDP, "dp", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(21);
				loadCell.ShowCell(this.lv_DBDV, this.im_DBDV, "dbdv", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(22);
				loadCell.ShowCell(this.lv_BDBP, this.im_BDBP, "bp", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(23);
				loadCell.ShowCell(this.lv_BLLD, this.im_BLLD, "bl", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(24);
				loadCell.ShowCell(this.lv_HC, this.im_HC, "hc", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(25);
				loadCell.ShowCell(this.lv_KT, this.im_KT, "kt", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(26);
				loadCell.ShowCell(this.lv_QY, this.im_QY, "qy", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(27);
				loadCell.ShowCell(this.lv_CHCN, this.im_CHCN, "chcn", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(28);
				loadCell.ShowCell(this.lv_TBTTHL, this.im_TBTTHL, "tbtthl", this.IconWidth, this.IconHeight, ref size);
				frmProgress.InsertPost(29);
				ListViewSpacing.SetListViewSpacing(this.lv_KHQSTD, this.im_KHQSTD);
				ListViewSpacing.SetListViewSpacing(this.lv_HDTC, this.im_HDTC);
				ListViewSpacing.SetListViewSpacing(this.lv_CoTa, this.im_CoTa);
				ListViewSpacing.SetListViewSpacing(this.lv_CoDich, this.im_CoDich);
				ListViewSpacing.SetListViewSpacing(this.lv_CoBC, this.im_CoBC);
				ListViewSpacing.SetListViewSpacing(this.lv_SCHPT, this.im_SCHPT);
				ListViewSpacing.SetListViewSpacing(this.lv_SCHPS, this.im_SCHPS);
				ListViewSpacing.SetListViewSpacing(this.lv_BB, this.im_BB);
				ListViewSpacing.SetListViewSpacing(this.lv_TTG, this.im_TTG);
				ListViewSpacing.SetListViewSpacing(this.lv_PB, this.im_PK);
				ListViewSpacing.SetListViewSpacing(this.lv_PK, this.im_PK);
				ListViewSpacing.SetListViewSpacing(this.lv_KQ, this.im_KQ);
				ListViewSpacing.SetListViewSpacing(this.lv_TSQB, this.im_TSQB);
				ListViewSpacing.SetListViewSpacing(this.lv_DC, this.im_DC);
				ListViewSpacing.SetListViewSpacing(this.lv_TT, this.im_TT);
				ListViewSpacing.SetListViewSpacing(this.lv_TCDT, this.im_TCDT);
				ListViewSpacing.SetListViewSpacing(this.lv_CB, this.im_CB);
				ListViewSpacing.SetListViewSpacing(this.lv_HH, this.im_HH);
				ListViewSpacing.SetListViewSpacing(this.lv_HQ, this.im_HQ);
				ListViewSpacing.SetListViewSpacing(this.lv_QSDP, this.im_QSDP);
				ListViewSpacing.SetListViewSpacing(this.lv_DBDV, this.im_DBDV);
				ListViewSpacing.SetListViewSpacing(this.lv_BDBP, this.im_BDBP);
				ListViewSpacing.SetListViewSpacing(this.lv_BLLD, this.im_BLLD);
				ListViewSpacing.SetListViewSpacing(this.lv_HC, this.im_HC);
				ListViewSpacing.SetListViewSpacing(this.lv_KT, this.im_KT);
				ListViewSpacing.SetListViewSpacing(this.lv_QY, this.im_QY);
				ListViewSpacing.SetListViewSpacing(this.lv_CHCN, this.im_CHCN);
				ListViewSpacing.SetListViewSpacing(this.lv_TBTTHL, this.im_TBTTHL);
				frmProgress.InsertPost(30);
				frmProgress.CloseFrom();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Init is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00036260 File Offset: 0x00034460
		public FrmTabCell()
		{
			try
			{
				this.InitializeComponent();
				this.Init();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function FrmTabCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0003657C File Offset: 0x0003477C
		public FrmTabCell(int _state, int _width, int _height, int _top, int _IconWidth, int _IconHeight)
		{
			try
			{
				this.state = _state;
				this.width = _width;
				this.height = _height;
				this.top = _top;
				this.IconWidth = _IconWidth;
				this.IconHeight = _IconHeight;
				this.InitializeComponent();
				this.Init();
				this.Tab_Main.SelectedIndexChanged += this.Tab_Main_SelectedIndexChanged;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function FrmTabCell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000368DC File Offset: 0x00034ADC
		private void RowAndCollumCount(ListView lv, ref int hang, ref int cot)
		{
			try
			{
				hang = (cot = 0);
				if (lv != null && lv.Items.Count > 0)
				{
					Rectangle bound = TaskBarProcess.GetBound();
					int y = lv.Items[0].Position.Y;
					for (int i = 1; i < lv.Items.Count; i++)
					{
						if (lv.Items[i].Position.Y > bound.Y - this.IconHeight)
						{
							hang = i;
							break;
						}
					}
					if (hang == 0)
					{
						hang = 1;
						cot = 1;
					}
					else
					{
						cot = Convert.ToInt32(lv.Items.Count / hang);
						if (lv.Items.Count % hang > 0)
						{
							cot++;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function RowAndCollumCount is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00036A14 File Offset: 0x00034C14
		private int RowCount(ListView lv)
		{
			int result;
			try
			{
				if (lv == null || lv.Items.Count <= 0)
				{
					result = 0;
				}
				else
				{
					int num = 1;
					int y = lv.Items[0].Position.Y;
					for (int i = 1; i < lv.Items.Count; i++)
					{
						if (lv.Items[i].Position.Y != y)
						{
							y = lv.Items[i].Position.Y;
							num++;
						}
					}
					result = num;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function RowCoun is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = 0;
			}
			return result;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00036B04 File Offset: 0x00034D04
		private int CollumCount(ListView lv)
		{
			int result;
			try
			{
				if (lv == null || lv.Items.Count <= 0)
				{
					result = 0;
				}
				else
				{
					int num = 1;
					int y = lv.Items[0].Position.Y;
					for (int i = 1; i < lv.Items.Count; i++)
					{
						if (lv.Items[i].Position.Y != y)
						{
							return num;
						}
						num++;
					}
					result = num;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function CollumCount is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = 0;
			}
			return result;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00036BE4 File Offset: 0x00034DE4
		private int GetHeaderCount()
		{
			int result;
			try
			{
				int num = 1;
				ArrayList arrayList = new ArrayList();
				if (this.state == 1)
				{
					arrayList.Add(this.Tab_Main.TabPages[0].Top);
					for (int i = 0; i < this.Tab_Main.TabPages.Count; i++)
					{
						bool flag = false;
						for (int j = 0; j < arrayList.Count; j++)
						{
							if (this.Tab_Main.TabPages[i].Top == (int)arrayList[j])
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							arrayList.Add(this.Tab_Main.TabPages[i].Top);
						}
					}
					num = arrayList.Count;
				}
				else if (this.state == 2)
				{
					arrayList.Add(this.Tab_Main.TabPages[0].Left);
					for (int i = 0; i < this.Tab_Main.TabPages.Count; i++)
					{
						bool flag = false;
						for (int j = 0; j < arrayList.Count; j++)
						{
							if (this.Tab_Main.TabPages[i].Left == (int)arrayList[j])
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							arrayList.Add(this.Tab_Main.TabPages[i].Left);
						}
					}
					num = arrayList.Count;
				}
				else if (this.state == 3)
				{
					arrayList.Add(this.Tab_Main.TabPages[0].Right);
					for (int i = 0; i < this.Tab_Main.TabPages.Count; i++)
					{
						bool flag = false;
						for (int j = 0; j < arrayList.Count; j++)
						{
							if (this.Tab_Main.TabPages[i].Right == (int)arrayList[j])
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							arrayList.Add(this.Tab_Main.TabPages[i].Right);
						}
					}
					num = arrayList.Count;
				}
				else if (this.state == 4)
				{
					arrayList.Add(this.Tab_Main.TabPages[0].Bottom);
					for (int i = 0; i < this.Tab_Main.TabPages.Count; i++)
					{
						bool flag = false;
						for (int j = 0; j < arrayList.Count; j++)
						{
							if (this.Tab_Main.TabPages[i].Bottom == (int)arrayList[j])
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							arrayList.Add(this.Tab_Main.TabPages[i].Bottom);
						}
					}
					num = arrayList.Count;
				}
				result = num;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function GetHeaderCount is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = 0;
			}
			return result;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00036FE8 File Offset: 0x000351E8
		private void Tab_Main_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				TabPage selectedTab = ((TabControl)sender).SelectedTab;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				string name = selectedTab.Name;
				switch (name)
				{
				case "t_Tools":
					num = this.RowCount(this.lv_CongCu);
					num2 = this.CollumCount(this.lv_CongCu);
					this.RowAndCollumCount(this.lv_CongCu, ref num3, ref num4);
					break;
				case "t_KHQSTD":
					num = this.RowCount(this.lv_KHQSTD);
					num2 = this.CollumCount(this.lv_KHQSTD);
					this.RowAndCollumCount(this.lv_KHQSTD, ref num3, ref num4);
					break;
				case "t_HDTC":
					num = this.RowCount(this.lv_HDTC);
					num2 = this.CollumCount(this.lv_HDTC);
					this.RowAndCollumCount(this.lv_HDTC, ref num3, ref num4);
					break;
				case "t_CoChiHuyTa":
					num = this.RowCount(this.lv_CoTa);
					num2 = this.CollumCount(this.lv_CoTa);
					this.RowAndCollumCount(this.lv_CoTa, ref num3, ref num4);
					break;
				case "t_CoChiHuyDich":
					num = this.RowCount(this.lv_CoDich);
					num2 = this.CollumCount(this.lv_CoDich);
					this.RowAndCollumCount(this.lv_CoDich, ref num3, ref num4);
					break;
				case "t_CoBinhChung":
					num = this.RowCount(this.lv_CoBC);
					num2 = this.CollumCount(this.lv_CoBC);
					this.RowAndCollumCount(this.lv_CoBC, ref num3, ref num4);
					break;
				case "t_SCHPT":
					num = this.RowCount(this.lv_SCHPT);
					num2 = this.CollumCount(this.lv_SCHPT);
					this.RowAndCollumCount(this.lv_SCHPT, ref num3, ref num4);
					break;
				case "t_SCHPS":
					num = this.RowCount(this.lv_SCHPS);
					num2 = this.CollumCount(this.lv_SCHPS);
					this.RowAndCollumCount(this.lv_SCHPS, ref num3, ref num4);
					break;
				case "t_BB":
					num = this.RowCount(this.lv_BB);
					num2 = this.CollumCount(this.lv_BB);
					this.RowAndCollumCount(this.lv_BB, ref num3, ref num4);
					break;
				case "t_TTG":
					num = this.RowCount(this.lv_TTG);
					num2 = this.CollumCount(this.lv_TTG);
					this.RowAndCollumCount(this.lv_TTG, ref num3, ref num4);
					break;
				case "t_PB":
					num = this.RowCount(this.lv_PB);
					num2 = this.CollumCount(this.lv_PB);
					this.RowAndCollumCount(this.lv_PB, ref num3, ref num4);
					break;
				case "t_PK":
					num = this.RowCount(this.lv_PK);
					num2 = this.CollumCount(this.lv_PK);
					this.RowAndCollumCount(this.lv_PK, ref num3, ref num4);
					break;
				case "t_KQ":
					num = this.RowCount(this.lv_KQ);
					num2 = this.CollumCount(this.lv_KQ);
					this.RowAndCollumCount(this.lv_KQ, ref num3, ref num4);
					break;
				case "t_TS":
					num = this.RowCount(this.lv_TSQB);
					num2 = this.CollumCount(this.lv_TSQB);
					this.RowAndCollumCount(this.lv_TSQB, ref num3, ref num4);
					break;
				case "t_DC":
					num = this.RowCount(this.lv_DC);
					num2 = this.CollumCount(this.lv_DC);
					this.RowAndCollumCount(this.lv_DC, ref num3, ref num4);
					break;
				case "t_TT":
					num = this.RowCount(this.lv_TT);
					num2 = this.CollumCount(this.lv_TT);
					this.RowAndCollumCount(this.lv_TT, ref num3, ref num4);
					break;
				case "t_TCDT":
					num = this.RowCount(this.lv_TCDT);
					num2 = this.CollumCount(this.lv_TCDT);
					this.RowAndCollumCount(this.lv_TCDT, ref num3, ref num4);
					break;
				case "t_CB":
					num = this.RowCount(this.lv_CB);
					num2 = this.CollumCount(this.lv_CB);
					this.RowAndCollumCount(this.lv_CB, ref num3, ref num4);
					break;
				case "t_HH":
					num = this.RowCount(this.lv_HH);
					num2 = this.CollumCount(this.lv_HH);
					this.RowAndCollumCount(this.lv_HH, ref num3, ref num4);
					break;
				case "t_HQ":
					num = this.RowCount(this.lv_HQ);
					num2 = this.CollumCount(this.lv_HQ);
					this.RowAndCollumCount(this.lv_HQ, ref num3, ref num4);
					break;
				case "t_QSDP":
					num = this.RowCount(this.lv_QSDP);
					num2 = this.CollumCount(this.lv_QSDP);
					this.RowAndCollumCount(this.lv_QSDP, ref num3, ref num4);
					break;
				case "t_DBDV":
					num = this.RowCount(this.lv_DBDV);
					num2 = this.CollumCount(this.lv_DBDV);
					this.RowAndCollumCount(this.lv_DBDV, ref num3, ref num4);
					break;
				case "t_BDBP":
					num = this.RowCount(this.lv_BDBP);
					num2 = this.CollumCount(this.lv_BDBP);
					this.RowAndCollumCount(this.lv_BDBP, ref num3, ref num4);
					break;
				case "t_BLLD":
					num = this.RowCount(this.lv_BLLD);
					num2 = this.CollumCount(this.lv_BLLD);
					this.RowAndCollumCount(this.lv_BLLD, ref num3, ref num4);
					break;
				case "t_HC":
					num = this.RowCount(this.lv_HC);
					num2 = this.CollumCount(this.lv_HC);
					this.RowAndCollumCount(this.lv_HC, ref num3, ref num4);
					break;
				case "t_KT":
					num = this.RowCount(this.lv_KT);
					num2 = this.CollumCount(this.lv_KT);
					this.RowAndCollumCount(this.lv_KT, ref num3, ref num4);
					break;
				case "t_QY":
					num = this.RowCount(this.lv_QY);
					num2 = this.CollumCount(this.lv_QY);
					this.RowAndCollumCount(this.lv_QY, ref num3, ref num4);
					break;
				case "t_CHCN":
					num = this.RowCount(this.lv_CHCN);
					num2 = this.CollumCount(this.lv_CHCN);
					this.RowAndCollumCount(this.lv_CHCN, ref num3, ref num4);
					break;
				case "t_TBTTHL":
					num = this.RowCount(this.lv_TBTTHL);
					num2 = this.CollumCount(this.lv_TBTTHL);
					this.RowAndCollumCount(this.lv_TBTTHL, ref num3, ref num4);
					break;
				}
				Rectangle bounds = Screen.PrimaryScreen.Bounds;
				Rectangle bound = TaskBarProcess.GetBound();
				if (this.state == 1)
				{
					base.Width = bounds.Width;
				}
				else if (this.state == 2)
				{
					base.Top = this.top;
					base.Left = 0;
					if (TaskBarProcess.CheckShow() == 0)
					{
						base.Height = bound.Y - base.Top;
					}
					else
					{
						base.Height = bounds.Height - base.Top;
					}
				}
				else if (this.state == 3)
				{
					base.Top = this.top;
					if (TaskBarProcess.CheckShow() == 0)
					{
						base.Height = bound.Y - base.Top;
					}
					else
					{
						base.Height = bounds.Height - base.Top;
					}
				}
				else if (this.state == 4)
				{
					base.Width = bounds.Width;
				}
				int headerCount = this.GetHeaderCount();
				if (num2 >= 1 && num >= 1)
				{
					if (this.state == 1)
					{
						base.Height = num * this.IconHeight + this.Tab_Main.SelectedTab.Top + num * 4 + 5;
					}
					else if (this.state == 2)
					{
						base.Width = num4 * this.IconWidth + this.Tab_Main.SelectedTab.Left + num4 * 4 + 5;
						base.Left = 0;
					}
					else if (this.state == 3)
					{
						base.Width = num4 * this.IconWidth + (base.Width - this.Tab_Main.SelectedTab.Right) + num4 * 4 + 5;
						base.Left = bounds.Width - base.Width;
					}
					else if (this.state == 4)
					{
						base.Height = num * this.IconHeight + this.Tab_Main.Bottom - this.Tab_Main.SelectedTab.Bottom + num * 4 + 5;
						if (TaskBarProcess.CheckShow() == 0)
						{
							base.Top = bound.Y - base.Height;
						}
						else
						{
							base.Top = bounds.Height - base.Height;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Tab_Main_SelectedIndexChanged is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00037A98 File Offset: 0x00035C98
		private void lv_TBTTHL_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_TBTTHL.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_TBTTHL.SelectedItems.Count; i++)
					{
						this.lv_TBTTHL.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00037B5C File Offset: 0x00035D5C
		private void lv_CHCN_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_CHCN.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_CHCN.SelectedItems.Count; i++)
					{
						this.lv_CHCN.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00037C20 File Offset: 0x00035E20
		private void lv_QY_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_QY.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_QY.SelectedItems.Count; i++)
					{
						this.lv_QY.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00037CE4 File Offset: 0x00035EE4
		private void lv_KT_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_KT.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_KT.SelectedItems.Count; i++)
					{
						this.lv_KT.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00037DA8 File Offset: 0x00035FA8
		private void lv_HC_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_HC.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_HC.SelectedItems.Count; i++)
					{
						this.lv_HC.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00037E6C File Offset: 0x0003606C
		private void lv_BLLD_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_BLLD.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_BLLD.SelectedItems.Count; i++)
					{
						this.lv_BLLD.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00037F30 File Offset: 0x00036130
		private void lv_BDBP_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_BDBP.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_BDBP.SelectedItems.Count; i++)
					{
						this.lv_BDBP.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00037FF4 File Offset: 0x000361F4
		private void lv_DBDV_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_DBDV.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_DBDV.SelectedItems.Count; i++)
					{
						this.lv_DBDV.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000380B8 File Offset: 0x000362B8
		private void lv_QSDP_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_QSDP.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_QSDP.SelectedItems.Count; i++)
					{
						this.lv_QSDP.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0003817C File Offset: 0x0003637C
		private void lv_HQ_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_HQ.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_HQ.SelectedItems.Count; i++)
					{
						this.lv_HQ.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00038240 File Offset: 0x00036440
		private void lv_HH_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_HH.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_HH.SelectedItems.Count; i++)
					{
						this.lv_HH.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00038304 File Offset: 0x00036504
		private void lv_CB_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_CB.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_CB.SelectedItems.Count; i++)
					{
						this.lv_CB.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000383C8 File Offset: 0x000365C8
		private void lv_TCDT_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_TCDT.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_TCDT.SelectedItems.Count; i++)
					{
						this.lv_TCDT.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0003848C File Offset: 0x0003668C
		private void lv_TT_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_TT.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_TT.SelectedItems.Count; i++)
					{
						this.lv_TT.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00038550 File Offset: 0x00036750
		private void lv_DC_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_DC.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_DC.SelectedItems.Count; i++)
					{
						this.lv_DC.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00038614 File Offset: 0x00036814
		private void lv_TSQB_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_TSQB.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_TSQB.SelectedItems.Count; i++)
					{
						this.lv_TSQB.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000386D8 File Offset: 0x000368D8
		private void lv_KQ_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_KQ.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_KQ.SelectedItems.Count; i++)
					{
						this.lv_KQ.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0003879C File Offset: 0x0003699C
		private void lv_PK_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_PK.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_PK.SelectedItems.Count; i++)
					{
						this.lv_PK.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00038860 File Offset: 0x00036A60
		private void lv_PB_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_PB.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_PB.SelectedItems.Count; i++)
					{
						this.lv_PB.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00038924 File Offset: 0x00036B24
		private void lv_TTG_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_TTG.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_TTG.SelectedItems.Count; i++)
					{
						this.lv_TTG.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000389E8 File Offset: 0x00036BE8
		private void lv_BB_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_BB.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_BB.SelectedItems.Count; i++)
					{
						this.lv_BB.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00038AAC File Offset: 0x00036CAC
		private void lv_SCHPS_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_SCHPS.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_SCHPS.SelectedItems.Count; i++)
					{
						this.lv_SCHPS.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00038B70 File Offset: 0x00036D70
		private void lv_SCHPT_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_SCHPT.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_SCHPT.SelectedItems.Count; i++)
					{
						this.lv_SCHPT.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00038C34 File Offset: 0x00036E34
		private void lv_CoBC_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_CoBC.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_CoBC.SelectedItems.Count; i++)
					{
						this.lv_CoBC.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00038CF8 File Offset: 0x00036EF8
		private void lv_CoDich_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_CoDich.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_CoDich.SelectedItems.Count; i++)
					{
						this.lv_CoDich.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00038DBC File Offset: 0x00036FBC
		private void lv_CoTa_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_CoTa.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_CoTa.SelectedItems.Count; i++)
					{
						this.lv_CoTa.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00038E80 File Offset: 0x00037080
		private void lv_HDTC_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_HDTC.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_HDTC.SelectedItems.Count; i++)
					{
						this.lv_HDTC.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00038F44 File Offset: 0x00037144
		private void lv_KHQSTD_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_KHQSTD.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_KHQSTD.SelectedItems.Count; i++)
					{
						this.lv_KHQSTD.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00039008 File Offset: 0x00037208
		private void lv_CongCu_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				ListView.SelectedListViewItemCollection selectedItems = this.lv_CongCu.SelectedItems;
				if (selectedItems != null && selectedItems.Count > 0)
				{
					ListViewItem listViewItem = selectedItems[0];
					CellInfo elem = (CellInfo)listViewItem.Tag;
					this.CellSelected(elem);
					for (int i = 0; i < this.lv_CongCu.SelectedItems.Count; i++)
					{
						this.lv_CongCu.SelectedItems[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000390CC File Offset: 0x000372CC
		private void SelectedTools(CellInfo elem)
		{
			try
			{
				string tenCell = elem.TenCell;
				if (tenCell != null)
				{
					if (!(tenCell == "taovung"))
					{
						if (tenCell == "demmau")
						{
							DemMau demMau = new DemMau();
							FrmChonLucNet frmChonLucNet = new FrmChonLucNet();
							frmChonLucNet.ShowDialog();
							if (!frmChonLucNet.isCancel)
							{
								demMau.KhoangCach = frmChonLucNet.Result;
								demMau.MauDem = 7;
								demMau.DemMauDoiTuong();
							}
						}
					}
					else
					{
						TaoVung taoVung = new TaoVung();
						FrmChonLucNet frmChonLucNet2 = new FrmChonLucNet();
						frmChonLucNet2.ShowDialog();
						if (!frmChonLucNet2.isCancel)
						{
							taoVung.KhoangCach = frmChonLucNet2.Result;
							taoVung.TaoVungDoiTuong();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000391BC File Offset: 0x000373BC
		private void CellSelected(CellInfo elem)
		{
			try
			{
				if (elem != null)
				{
					if (elem.ThuMuc == "tools")
					{
						this.SelectedTools(elem);
					}
					else
					{
						LoadCell loadCell = new LoadCell();
						loadCell.LoadThuVienCell(elem);
						if (elem == null)
						{
							MessageBox.Show("Không tìm thấy cell", "Lỗi khi chọn cell", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							 StaticObjects.DefineObject.MicroApp.SetCExpressionValue("tcb->lineStyle.modifiers", 1, null);
							 StaticObjects.DefineObject.MicroApp.CadInputQueue.SendKeyin("ac=" + elem.TenCellChinh);
							DefineObject.dlgDatCell.isShow = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function Select cell is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00002495 File Offset: 0x00000695
		public void CloseForm()
		{
			this.show = false;
			base.Dispose();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000024A6 File Offset: 0x000006A6
		private void FrmTabCell_Load(object sender, EventArgs e)
		{
			this.show = true;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x000392F8 File Offset: 0x000374F8
		public void ShowForm()
		{
			try
			{
				Rectangle bounds = Screen.PrimaryScreen.Bounds;
				this.buttom = bounds.Height;
				if (TaskBarProcess.CheckShow() == 0)
				{
					this.buttom = TaskBarProcess.GetBound().X;
				}
				if (this.state == 1)
				{
					base.Top = this.top;
					base.Left = 0;
					base.Width = bounds.Width;
					base.Height = this.height;
					this.Tab_Main.Alignment = TabAlignment.Top;
				}
				else if (this.state == 2)
				{
					base.Top = this.top;
					base.Left = 0;
					base.Height = bounds.Height;
					base.Width = this.width;
					this.Tab_Main.Alignment = TabAlignment.Left;
				}
				else if (this.state == 3)
				{
					base.Top = this.top;
					base.Left = bounds.Width - this.width;
					base.Height = bounds.Height;
					base.Width = this.width;
					this.Tab_Main.Alignment = TabAlignment.Right;
				}
				else if (this.state == 4)
				{
					base.Top = this.buttom - this.height;
					base.Left = 0;
					base.Width = bounds.Width;
					base.Height = this.height;
					this.Tab_Main.Alignment = TabAlignment.Bottom;
				}
				this.Tab_Main_SelectedIndexChanged(this.Tab_Main, null);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function ShowForm is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000394F0 File Offset: 0x000376F0
		private void TaoToolTip()
		{
			try
			{
				ToolTip toolTip = new ToolTip();
				toolTip.SetToolTip(this.t_KHQSTD, "Ký hiệu thường dùng");
				ToolTip toolTip2 = new ToolTip();
				toolTip2.SetToolTip(this.t_CoChiHuyTa, "Sở chỉ huy, vị trí chỉ chuy của ta");
				ToolTip toolTip3 = new ToolTip();
				toolTip3.SetToolTip(this.t_CoChiHuyDich, "Sở chỉ huy, vị trí chỉ huy của địch");
				ToolTip toolTip4 = new ToolTip();
				toolTip4.SetToolTip(this.t_CoBinhChung, "Sở chỉ huy, vị trí chỉ huy của các binh chủng, ngành");
				ToolTip toolTip5 = new ToolTip();
				toolTip5.SetToolTip(this.t_HDTC, "Hành động tác chiến");
				ToolTip toolTip6 = new ToolTip();
				toolTip6.SetToolTip(this.t_SCHPT, "Sở chỉ huy phía trước");
				ToolTip toolTip7 = new ToolTip();
				toolTip7.SetToolTip(this.t_SCHPS, "Sở chỉ huy phía sau");
				ToolTip toolTip8 = new ToolTip();
				toolTip7.SetToolTip(this.t_BB, "Bộ binh");
				ToolTip toolTip9 = new ToolTip();
				toolTip9.SetToolTip(this.t_TTG, "Binh chủng Tăng thiết giáp");
				ToolTip toolTip10 = new ToolTip();
				toolTip10.SetToolTip(this.t_PB, "Binh chủng Pháo binh");
				ToolTip toolTip11 = new ToolTip();
				toolTip11.SetToolTip(this.t_PK, "Phòng không");
				ToolTip toolTip12 = new ToolTip();
				toolTip12.SetToolTip(this.t_KQ, "Không quân");
				ToolTip toolTip13 = new ToolTip();
				toolTip13.SetToolTip(this.t_TS, "Trinh sát, quâm báo");
				ToolTip toolTip14 = new ToolTip();
				toolTip14.SetToolTip(this.t_DC, "Binh chủng Đặc công");
				ToolTip toolTip15 = new ToolTip();
				toolTip15.SetToolTip(this.t_TT, "Binh chủng Thông tin liên lạc");
				ToolTip toolTip16 = new ToolTip();
				toolTip16.SetToolTip(this.t_TCDT, "Tác chiến điện tử");
				ToolTip toolTip17 = new ToolTip();
				toolTip17.SetToolTip(this.t_CB, "Binh chủng Công binh");
				ToolTip toolTip18 = new ToolTip();
				toolTip18.SetToolTip(this.t_HH, "Binh chủng Hóa học");
				ToolTip toolTip19 = new ToolTip();
				toolTip19.SetToolTip(this.t_HQ, "Quân chủng Hải quân");
				ToolTip toolTip20 = new ToolTip();
				toolTip20.SetToolTip(this.t_QSDP, "Quân sự địa phương");
				ToolTip toolTip21 = new ToolTip();
				toolTip21.SetToolTip(this.t_DBDV, "Dự bị động viên");
				ToolTip toolTip22 = new ToolTip();
				toolTip22.SetToolTip(this.t_BDBP, "Bộ đội biên phòng");
				ToolTip toolTip23 = new ToolTip();
				toolTip23.SetToolTip(this.t_BLLD, "Bạo loạn lật đổ");
				ToolTip toolTip24 = new ToolTip();
				toolTip24.SetToolTip(this.t_HC, "Hậu cần");
				ToolTip toolTip25 = new ToolTip();
				toolTip25.SetToolTip(this.t_KT, "Kỹ thuật");
				ToolTip toolTip26 = new ToolTip();
				toolTip26.SetToolTip(this.t_QY, "Quân y");
				ToolTip toolTip27 = new ToolTip();
				toolTip27.SetToolTip(this.t_CHCN, "Cứu hộ, cứu nạn");
				ToolTip toolTip28 = new ToolTip();
				toolTip28.SetToolTip(this.t_TBTTHL, "Trường bắn, thao trường huấn luyện");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function TaoToolTip is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000024B0 File Offset: 0x000006B0
		private void mnu_ShowTop_Click(object sender, EventArgs e)
		{
			this.state = 1;
			this.ShowForm();
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000024C1 File Offset: 0x000006C1
		private void mnu_ShowButtom_Click(object sender, EventArgs e)
		{
			this.state = 4;
			this.ShowForm();
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000024D2 File Offset: 0x000006D2
		private void mnu_ShowLeft_Click(object sender, EventArgs e)
		{
			this.state = 2;
			this.ShowForm();
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000024E3 File Offset: 0x000006E3
		private void mnu_ShowRight_Click(object sender, EventArgs e)
		{
			this.state = 3;
			this.ShowForm();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000024F4 File Offset: 0x000006F4
		private void mnu_Hide_Click(object sender, EventArgs e)
		{
			base.Hide();
			this.show = false;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00002069 File Offset: 0x00000269
		private void FrmTabCell_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00002505 File Offset: 0x00000705
		private void FrmTabCell_FormClosing(object sender, FormClosingEventArgs e)
		{
			e.Cancel = true;
			this.show = false;
		}

		// Token: 0x040001D7 RID: 471
		public int width = 0;

		// Token: 0x040001D8 RID: 472
		public int height = 0;

		// Token: 0x040001D9 RID: 473
		public int top = 0;

		// Token: 0x040001DA RID: 474
		public int state = 0;

		// Token: 0x040001DB RID: 475
		public bool show = false;

		// Token: 0x040001DC RID: 476
		public int buttom = 0;

		// Token: 0x040001DD RID: 477
		public int IconWidth = 30;

		// Token: 0x040001DE RID: 478
		public int IconHeight = 30;

		// Token: 0x040001DF RID: 479
		private ListView lv_CongCu = new ListView();

		// Token: 0x040001E0 RID: 480
		private ImageList im_CongCu = new ImageList();

		// Token: 0x040001E1 RID: 481
		private ListView lv_KHQSTD = new ListView();

		// Token: 0x040001E2 RID: 482
		private ImageList im_KHQSTD = new ImageList();

		// Token: 0x040001E3 RID: 483
		private ListView lv_HDTC = new ListView();

		// Token: 0x040001E4 RID: 484
		private ImageList im_HDTC = new ImageList();

		// Token: 0x040001E5 RID: 485
		private ListView lv_CoTa = new ListView();

		// Token: 0x040001E6 RID: 486
		private ImageList im_CoTa = new ImageList();

		// Token: 0x040001E7 RID: 487
		private ImageList im_CoDich = new ImageList();

		// Token: 0x040001E8 RID: 488
		private ListView lv_CoDich = new ListView();

		// Token: 0x040001E9 RID: 489
		private ListView lv_CoBC = new ListView();

		// Token: 0x040001EA RID: 490
		private ImageList im_CoBC = new ImageList();

		// Token: 0x040001EB RID: 491
		private ListView lv_SCHPT = new ListView();

		// Token: 0x040001EC RID: 492
		private ImageList im_SCHPT = new ImageList();

		// Token: 0x040001ED RID: 493
		private ListView lv_SCHPS = new ListView();

		// Token: 0x040001EE RID: 494
		private ImageList im_SCHPS = new ImageList();

		// Token: 0x040001EF RID: 495
		private ListView lv_BB = new ListView();

		// Token: 0x040001F0 RID: 496
		private ImageList im_BB = new ImageList();

		// Token: 0x040001F1 RID: 497
		private ListView lv_TTG = new ListView();

		// Token: 0x040001F2 RID: 498
		private ImageList im_TTG = new ImageList();

		// Token: 0x040001F3 RID: 499
		private ListView lv_PB = new ListView();

		// Token: 0x040001F4 RID: 500
		private ImageList im_PB = new ImageList();

		// Token: 0x040001F5 RID: 501
		private ListView lv_PK = new ListView();

		// Token: 0x040001F6 RID: 502
		private ImageList im_PK = new ImageList();

		// Token: 0x040001F7 RID: 503
		private ListView lv_KQ = new ListView();

		// Token: 0x040001F8 RID: 504
		private ImageList im_KQ = new ImageList();

		// Token: 0x040001F9 RID: 505
		private ListView lv_TSQB = new ListView();

		// Token: 0x040001FA RID: 506
		private ImageList im_TSQB = new ImageList();

		// Token: 0x040001FB RID: 507
		private ListView lv_DC = new ListView();

		// Token: 0x040001FC RID: 508
		private ImageList im_DC = new ImageList();

		// Token: 0x040001FD RID: 509
		private ListView lv_TT = new ListView();

		// Token: 0x040001FE RID: 510
		private ImageList im_TT = new ImageList();

		// Token: 0x040001FF RID: 511
		private ListView lv_TCDT = new ListView();

		// Token: 0x04000200 RID: 512
		private ImageList im_TCDT = new ImageList();

		// Token: 0x04000201 RID: 513
		private ListView lv_CB = new ListView();

		// Token: 0x04000202 RID: 514
		private ImageList im_CB = new ImageList();

		// Token: 0x04000203 RID: 515
		private ListView lv_HH = new ListView();

		// Token: 0x04000204 RID: 516
		private ImageList im_HH = new ImageList();

		// Token: 0x04000205 RID: 517
		private ListView lv_HQ = new ListView();

		// Token: 0x04000206 RID: 518
		private ImageList im_HQ = new ImageList();

		// Token: 0x04000207 RID: 519
		private ListView lv_QSDP = new ListView();

		// Token: 0x04000208 RID: 520
		private ImageList im_QSDP = new ImageList();

		// Token: 0x04000209 RID: 521
		private ListView lv_DBDV = new ListView();

		// Token: 0x0400020A RID: 522
		private ImageList im_DBDV = new ImageList();

		// Token: 0x0400020B RID: 523
		private ListView lv_BDBP = new ListView();

		// Token: 0x0400020C RID: 524
		private ImageList im_BDBP = new ImageList();

		// Token: 0x0400020D RID: 525
		private ListView lv_BLLD = new ListView();

		// Token: 0x0400020E RID: 526
		private ImageList im_BLLD = new ImageList();

		// Token: 0x0400020F RID: 527
		private ListView lv_HC = new ListView();

		// Token: 0x04000210 RID: 528
		private ImageList im_HC = new ImageList();

		// Token: 0x04000211 RID: 529
		private ListView lv_KT = new ListView();

		// Token: 0x04000212 RID: 530
		private ImageList im_KT = new ImageList();

		// Token: 0x04000213 RID: 531
		private ListView lv_QY = new ListView();

		// Token: 0x04000214 RID: 532
		private ImageList im_QY = new ImageList();

		// Token: 0x04000215 RID: 533
		private ListView lv_CHCN = new ListView();

		// Token: 0x04000216 RID: 534
		private ImageList im_CHCN = new ImageList();

		// Token: 0x04000217 RID: 535
		private ListView lv_TBTTHL = new ListView();

		// Token: 0x04000218 RID: 536
		private ImageList im_TBTTHL = new ImageList();

		// Token: 0x04000219 RID: 537
		private TabPage t_Tools;
	}
}
