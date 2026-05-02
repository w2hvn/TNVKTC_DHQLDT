using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Bentley.Interop.MicroStationDGN;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	public partial class FrmColorTable : Form
	{
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern IntPtr GetForegroundWindow();

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetWindowThreadProcessId(IntPtr handle, out int processId);

		public FrmColorTable()
		{
			this.InitializeComponent();
			this.pic_BangMau.MouseMove += this.pic_BangMau_MouseMove;
			this.pic_BangMau.MouseClick += this.pic_BangMau_MouseClick;
		}

		public void SetPostionShow(int top, int left)
		{
			base.Top = top;
			base.Left = left;
		}

		private void pic_BangMau_MouseClick(object sender, MouseEventArgs e)
		{
			this.Result = this.GetPosition(e.X, e.Y);
			if (this.Result > 0)
			{
				ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
				int colorAtIndex = colorTable.GetColorAtIndex(this.Result);
				byte[] bytes = BitConverter.GetBytes(colorAtIndex);
				if (!BitConverter.IsLittleEndian)
				{
					Array.Reverse(bytes);
				}
				byte red = bytes[0];
				byte green = bytes[1];
				byte blue = bytes[2];
				this.MauThayThe = Color.FromArgb((int)red, (int)green, (int)blue);
				this.isCacel = false;
				this.DestroyHandle();
			}
		}

		private int GetPosition(int x, int y)
		{
			int result;
			try
			{
				if (this.rec == null || this.rec.Length <= 0)
				{
					result = -1;
				}
				else
				{
					for (int i = 0; i < this.rec.Length; i++)
					{
						if (y >= this.rec[i].Top && y <= this.rec[i].Bottom && x >= this.rec[i].Left && x <= this.rec[i].Right)
						{
							return i;
						}
					}
					result = -1;
				}
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		private void pic_BangMau_MouseMove(object sender, MouseEventArgs e)
		{
			try
			{
				this.pic_BangMau.Image = this.img;
				Bitmap image = new Bitmap(this.img);
				int position = this.GetPosition(e.X, e.Y);
				Rectangle rect = new Rectangle(this.rec[position].X - 3, this.rec[position].Y - 3, this.rec[position].Width + 6, this.rec[position].Height + 6);
				Pen pen = new Pen(Color.White, 1f);
				ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
				int colorAtIndex = colorTable.GetColorAtIndex(position);
				byte[] bytes = BitConverter.GetBytes(colorAtIndex);
				if (!BitConverter.IsLittleEndian)
				{
					Array.Reverse(bytes);
				}
				byte red = bytes[0];
				byte green = bytes[1];
				byte blue = bytes[2];
				Color color = Color.FromArgb((int)red, (int)green, (int)blue);
				SolidBrush brush = new SolidBrush(color);
				using (Graphics graphics = Graphics.FromImage(image))
				{
					graphics.FillRectangle(brush, rect);
					graphics.DrawRectangle(pen, rect);
					RectangleF layoutRectangle = new RectangleF((float)rect.X, (float)rect.Y, (float)rect.Width, (float)rect.Height);
					SolidBrush brush2 = new SolidBrush(Color.White);
					graphics.DrawString(position.ToString(), new System.Drawing.Font("Times New Roman", 8f), brush2, layoutRectangle);
				}
				this.pic_BangMau.Image = image;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		private void CreateImage()
		{
			try
			{
				int num = 257;
				int num2 = 257;
				this.img = new Bitmap(num, num2);
				Pen pen = new Pen(Color.White, 1f);
				using (Graphics graphics = Graphics.FromImage(this.img))
				{
					for (int i = 0; i <= 16; i++)
					{
						graphics.DrawLine(pen, 0, i * 16, num, i * 16);
						graphics.DrawLine(pen, i * 16, 0, i * 16, num2);
					}
				}
				using (Graphics graphics = Graphics.FromImage(this.img))
				{
					ColorTable colorTable =  StaticObjects.DefineObject.MicroApp.ActiveDesignFile.ExtractColorTable();
					int[] array = new int[255];
					for (int i = 0; i < 255; i++)
					{
						array[i] = colorTable.GetColorAtIndex(i);
					}
					int num3 = 0;
					int num5;
					int num4 = num5 = 2;
					this.rec = new Rectangle[255];
					for (int i = 0; i < 255; i++)
					{
						byte[] bytes = BitConverter.GetBytes(array[i]);
						if (!BitConverter.IsLittleEndian)
						{
							Array.Reverse(bytes);
						}
						byte red = bytes[0];
						byte green = bytes[1];
						byte blue = bytes[2];
						if (i > 0 && i % 16 == 0)
						{
							num3++;
							num5 = 2;
							num4 += 16;
						}
						this.rec[i] = new Rectangle(num5, num4, 15, 15);
						Color color = Color.FromArgb((int)red, (int)green, (int)blue);
						Pen pen2 = new Pen(color, 2f);
						SolidBrush brush = new SolidBrush(color);
						graphics.FillRectangle(brush, this.rec[i]);
						num5 += 16;
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		private void FrmColorTable_Load(object sender, EventArgs e)
		{
			try
			{
				this.CreateImage();
				this.pic_BangMau.Width = this.img.Width;
				this.pic_BangMau.Height = this.img.Height;
				this.pic_BangMau.Top = 0;
				this.pic_BangMau.Left = 0;
				this.pic_BangMau.Image = this.img;
				base.Width = this.pic_BangMau.Width;
				base.Height = this.pic_BangMau.Height;
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		private void mnu_Thoat_Click(object sender, EventArgs e)
		{
			this.DestroyHandle();
		}

		public static bool ApplicationIsActivated()
		{
			IntPtr foregroundWindow = FrmColorTable.GetForegroundWindow();
			bool result;
			if (foregroundWindow == IntPtr.Zero)
			{
				result = false;
			}
			else
			{
				int id = Process.GetCurrentProcess().Id;
				int num;
				FrmColorTable.GetWindowThreadProcessId(foregroundWindow, out num);
				result = (num == id);
			}
			return result;
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		private Rectangle[] rec;

		public bool isCacel = true;

		public int Result = -1;

		public Color MauThayThe;

		private Bitmap img = null;
	}
}
