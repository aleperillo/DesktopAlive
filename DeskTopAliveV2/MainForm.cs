using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MouseIdleMover
{
    public partial class MainForm : Form
    {
        // Import Windows API functions for mouse control
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);


        const int KEYEVENTF_KEYUP = 0x0002;
        const byte VK_SHIFT = 0x10;

        private System.Timers.Timer mouseTimer;
        private Point initialPosition;
        private double angle = 0;
        private bool isRunning = false;
        private const int radius = 50; // Radius of circular motion in pixels

        [StructLayout(LayoutKind.Sequential)]
        struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("kernel32.dll")]
        static extern uint GetTickCount();

        private System.Windows.Forms.Timer checkIdleTimer;

        public MainForm()
        {
            InitializeComponent();
            
        }

        private void CheckIdleTimer_Tick(object sender, EventArgs e)
        {
            int idleSeconds = (int)intervalUpDown.Value; // o valor do teu controle
            if (GetIdleTime() >= idleSeconds )
            {
                MoverMouse();
            }
        }

        private static uint GetIdleTime()
        {
            LASTINPUTINFO lastInputInfo = new LASTINPUTINFO();
            lastInputInfo.cbSize = (uint)Marshal.SizeOf(lastInputInfo);
            GetLastInputInfo(ref lastInputInfo);
            return GetTickCount() - lastInputInfo.dwTime;
        }

        private void MoverMouse()
        {
            //// Move 1 pixel e volta
            //var p = Cursor.Position;
            //Cursor.Position = new Point(p.X + 1, p.Y);
            //Cursor.Position = new Point(p.X, p.Y);

            try
            {
                // Get current cursor position as the center of the circular motion
                Point currentPosition;
                Point OriginalPosition;
                if (!GetCursorPos(out currentPosition))
                {
                    throw new Exception("Failed to get current cursor position.");
                }

                OriginalPosition = currentPosition;

                // Set the number of points to iterate over
                int numPoints = 36;
                // Set the radius of the circle
                int radius = 15;
                // Set the delay between each point movement (in milliseconds)
                int delay = 10;

                for (int i = 0; i <= numPoints; i++)
                {
                    // Calculate the angle in radians
                    double angle = 2 * Math.PI * i / numPoints;

                    //// Calculate the x and y coordinates of the point on the circle
                    //int x = (int)(currentPosition.X + radius * Math.Cos(angle));
                    //int y = (int)(currentPosition.Y + radius * Math.Sin(angle));
                    angle += Math.PI / 15; // Increment for fast, perceptible motion
                    int x = currentPosition.X + (int)(radius * Math.Cos(angle));
                    int y = currentPosition.Y + (int)(radius * Math.Sin(angle));

                    // Set the cursor position
                    Cursor.Position = new Point(x, y);

                    // Wait for a short period to create the animation effect
                    Thread.Sleep(delay);
                }
                SetCursorPos(OriginalPosition.X, OriginalPosition.Y);
                SimulaTecla();

                //// Calculate new cursor position (circular motion around current position)
                //angle += Math.PI / 15; // Increment for fast, perceptible motion
                //int x = currentPosition.X + (int)(radius * Math.Cos(angle));
                //int y = currentPosition.Y + (int)(radius * Math.Sin(angle));

                //// Move the cursor
                //SetCursorPos(x, y);

                //// Reset angle to avoid overflow
                //if (angle >= 2 * Math.PI)
                //    angle -= 2 * Math.PI;
            }
            catch (Exception ex)
            {
                // Stop the timer and update UI on the main thread
                if (mouseTimer != null)
                {
                    mouseTimer.Stop();
                    mouseTimer.Dispose();
                    mouseTimer = null;
                }

                this.Invoke((Action)(() =>
                {
                    isRunning = false;
                    var button = this.Controls.OfType<Button>().First();
                    button.Text = "Start";
                    MessageBox.Show($"Error during mouse movement: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }));

            }
        }

        void SimulaTecla()
        {
            keybd_event(VK_SHIFT, 0, 0, UIntPtr.Zero); // Pressiona Shift
            keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // Solta Shift
        }

        private void StartStopButton_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var intervalUpDown = this.Controls["intervalUpDown"] as NumericUpDown;

            if (!isRunning)
            {
                // Start the mouse movement
                if (intervalUpDown == null || intervalUpDown.Value < 1000)
                {
                    MessageBox.Show("Please set a valid interval (1000–60000 ms).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Store initial cursor position
                if (!GetCursorPos(out initialPosition))
                {
                    MessageBox.Show("Failed to get initial cursor position.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Initialize and start the timer
                //mouseTimer = new System.Timers.Timer((double)intervalUpDown.Value);
                //mouseTimer.Elapsed += MouseTimer_Elapsed;
                //mouseTimer.AutoReset = true;
                //mouseTimer.Start();

                checkIdleTimer = new System.Windows.Forms.Timer();
                checkIdleTimer.Interval = 1000; // Checa a cada 1 segundo
                checkIdleTimer.Tick += CheckIdleTimer_Tick;
                checkIdleTimer.Start();

                isRunning = true;
                button.Text = "Stop";
            }
            else
            {
                // Stop the mouse movement
                if (mouseTimer != null)
                {
                    mouseTimer.Stop();
                    mouseTimer.Dispose();
                    mouseTimer = null;
                }

                // Restore cursor to initial position
                SetCursorPos(initialPosition.X, initialPosition.Y);

                isRunning = false;
                button.Text = "Start";
            }
        }
    }
}
