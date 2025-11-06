namespace Lab1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnUp = new Button();
            btnDown = new Button();
            btnLeft = new Button();
            btnRight = new Button();
            btnStart = new Button();
            btnStop = new Button();
            txtResult = new TextBox();
            txtInterval = new TextBox();
            label1 = new Label();
            label2 = new Label();
            timerColorChange = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnUp
            // 
            btnUp.Location = new Point(214, 237);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(94, 29);
            btnUp.TabIndex = 0;
            btnUp.Text = "UP";
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            // 
            // btnDown
            // 
            btnDown.Location = new Point(214, 324);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(94, 28);
            btnDown.TabIndex = 1;
            btnDown.Text = "DOWN";
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            // 
            // btnLeft
            // 
            btnLeft.Location = new Point(515, 237);
            btnLeft.Name = "btnLeft";
            btnLeft.Size = new Size(94, 29);
            btnLeft.TabIndex = 2;
            btnLeft.Text = "LEFT";
            btnLeft.UseVisualStyleBackColor = true;
            btnLeft.Click += btnLeft_Click;
            // 
            // btnRight
            // 
            btnRight.Location = new Point(515, 324);
            btnRight.Name = "btnRight";
            btnRight.Size = new Size(94, 29);
            btnRight.TabIndex = 3;
            btnRight.Text = "RIGHT";
            btnRight.UseVisualStyleBackColor = true;
            btnRight.Click += btnRight_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 237);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 29);
            btnStart.TabIndex = 4;
            btnStart.Text = "START";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(12, 313);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(94, 29);
            btnStop.TabIndex = 5;
            btnStop.Text = "STOP";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(211, 111);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(125, 27);
            txtResult.TabIndex = 6;
            // 
            // txtInterval
            // 
            txtInterval.Location = new Point(494, 111);
            txtInterval.Name = "txtInterval";
            txtInterval.Size = new Size(143, 27);
            txtInterval.TabIndex = 7;
            txtInterval.TextChanged += txtInterval_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(246, 53);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 8;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(542, 53);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 9;
            label2.Text = "label2";
            // 
            // timerColorChange
            // 
            timerColorChange.Interval = 300;
            timerColorChange.Tick += timerColorChange_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 529);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtInterval);
            Controls.Add(txtResult);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(btnRight);
            Controls.Add(btnLeft);
            Controls.Add(btnDown);
            Controls.Add(btnUp);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUp;
        private Button btnDown;
        private Button btnLeft;
        private Button btnRight;
        private Button btnStart;
        private Button btnStop;
        private TextBox txtResult;
        private TextBox txtInterval;
        private Label label1;
        private Label label2;
        private System.Windows.Forms.Timer timerColorChange;
    }
}
