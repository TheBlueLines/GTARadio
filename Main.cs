using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using NAudio;
using NAudio.Wave;

namespace GTARadio
{
    public partial class Main : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
        private bool mouseIsDown;
        private Point firstPoint;
        IWavePlayer waveOutDevice = new WaveOut();
        AudioFileReader audioFileReader;
        public Main()
        {
            InitializeComponent();
            Directory.CreateDirectory("Radios");
            Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
            radio1.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, radio1.Width, radio1.Height, 5, 5));
            radio2.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, radio2.Width, radio2.Height, 5, 5));
            radio3.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, radio3.Width, radio3.Height, 5, 5));
            radio4.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, radio4.Width, radio4.Height, 5, 5));
            play.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, play.Width, play.Height, 5, 5));
            stop.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, stop.Width, stop.Height, 5, 5));
            Minimize.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Minimize.Width, Minimize.Height, 5, 5));
            Exit.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Exit.Width, Exit.Height, 5, 5));
        }
        private void Exit_MouseEnter(object sender, EventArgs e)
        {
            Exit.BackColor = Color.Red;
        }
        private void Exit_MouseLeave(object sender, EventArgs e)
        {
            Exit.BackColor = Color.DimGray;
        }
        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            firstPoint = e.Location;
            mouseIsDown = true;
        }
        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseIsDown)
            {
                int xDiff = firstPoint.X - e.Location.X;
                int yDiff = firstPoint.Y - e.Location.Y;
                int x = this.Location.X - xDiff;
                int y = this.Location.Y - yDiff;
                this.Location = new Point(x, y);
            }
        }
        private void TitleBar_MouseUp(object sender, MouseEventArgs e)
        {
            mouseIsDown = false;
        }
        private void radio1_Click(object sender, EventArgs e)
        {
            Enhance("Non Stop Pop FM.mp3");
        }
        private void radio2_Click(object sender, EventArgs e)
        {
            Enhance("iFruit Radio.mp3");
        }
        private void radio3_Click(object sender, EventArgs e)
        {
            Enhance("Radio Los Santos.mp3");
        }
        private void radio4_Click(object sender, EventArgs e)
        {
            Enhance("Soulwax FM.mp3");
        }
        private void Enhance(string music)
        {
            waveOutDevice.Stop();
            audioFileReader = new AudioFileReader("Radios" + Path.DirectorySeparatorChar + music);
            waveOutDevice.Init(audioFileReader);
            waveOutDevice.Play();
            audioFileReader.CurrentTime = new TimeSpan(0, 0, 0, 0, (int)(DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond % (long)audioFileReader.TotalTime.TotalMilliseconds));
        }
        private void Minimize_MouseEnter(object sender, EventArgs e)
        {
            Minimize.BackColor = Color.LimeGreen;
        }
        private void Minimize_MouseLeave(object sender, EventArgs e)
        {
            Minimize.BackColor = Color.DimGray;
        }
        private void Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void stop_MouseEnter(object sender, EventArgs e)
        {
            stop.BackColor = Color.Red;
        }
        private void stop_MouseLeave(object sender, EventArgs e)
        {
            stop.BackColor = Color.FromArgb(255, 192, 0, 0);
        }
        private void play_MouseEnter(object sender, EventArgs e)
        {
            play.BackColor = Color.Lime;
        }
        private void play_MouseLeave(object sender, EventArgs e)
        {
            play.BackColor = Color.FromArgb(255, 0, 192, 0);
        }
        private void stop_Click(object sender, EventArgs e)
        {
            waveOutDevice.Pause();
        }
        private void play_Click(object sender, EventArgs e)
        {
            audioFileReader.CurrentTime = new TimeSpan(0, 0, 0, 0, (int)(DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond % (long)audioFileReader.TotalTime.TotalMilliseconds));
            waveOutDevice.Play();
        }
        private void radio1_MouseEnter(object sender, EventArgs e)
        {
            radio1.BackColor = Color.Silver;
        }
        private void radio2_MouseEnter(object sender, EventArgs e)
        {
            radio2.BackColor = Color.Silver;
        }
        private void radio3_MouseEnter(object sender, EventArgs e)
        {
            radio3.BackColor = Color.Silver;
        }
        private void radio4_MouseEnter(object sender, EventArgs e)
        {
            radio4.BackColor = Color.Silver;
        }
        private void radio1_MouseLeave(object sender, EventArgs e)
        {
            radio1.BackColor = Color.DarkGray;
        }
        private void radio2_MouseLeave(object sender, EventArgs e)
        {
            radio2.BackColor = Color.DarkGray;
        }
        private void radio3_MouseLeave(object sender, EventArgs e)
        {
            radio3.BackColor = Color.DarkGray;
        }
        private void radio4_MouseLeave(object sender, EventArgs e)
        {
            radio4.BackColor = Color.DarkGray;
        }
    }
}