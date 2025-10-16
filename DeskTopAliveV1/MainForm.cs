using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Timers;
using System.Linq;
using System.Threading;

namespace MokAlive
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

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.StartStopButton = new System.Windows.Forms.Button();
            this.intervalUpDown = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.intervalUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // StartStopButton
            // 
            this.StartStopButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartStopButton.Location = new System.Drawing.Point(12, 12);
            this.StartStopButton.Name = "StartStopButton";
            this.StartStopButton.Size = new System.Drawing.Size(150, 37);
            this.StartStopButton.TabIndex = 0;
            this.StartStopButton.Text = "Start";
            this.StartStopButton.UseVisualStyleBackColor = true;
            this.StartStopButton.Click += new System.EventHandler(this.StartStopButton_Click_1);
            // 
            // intervalUpDown
            // 
            this.intervalUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.intervalUpDown.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.intervalUpDown.Location = new System.Drawing.Point(12, 55);
            this.intervalUpDown.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.intervalUpDown.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.intervalUpDown.Name = "intervalUpDown";
            this.intervalUpDown.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.intervalUpDown.Size = new System.Drawing.Size(150, 26);
            this.intervalUpDown.TabIndex = 1;
            this.intervalUpDown.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(174, 101);
            this.Controls.Add(this.intervalUpDown);
            this.Controls.Add(this.StartStopButton);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.intervalUpDown)).EndInit();
            this.ResumeLayout(false);

        }


        private void MouseTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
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
        


        private void StartStopButton_Click_1(object sender, EventArgs e)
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
                mouseTimer = new System.Timers.Timer((double)intervalUpDown.Value);
                mouseTimer.Elapsed += MouseTimer_Elapsed;
                mouseTimer.AutoReset = true;
                mouseTimer.Start();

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