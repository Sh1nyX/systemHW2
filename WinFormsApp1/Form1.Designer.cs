namespace WinFormsApp1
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
			txtLower = new Label();
			txtUpper = new Label();
			startButton = new Button();
			stopButton = new Button();
			output = new Label();
			SuspendLayout();
			// 
			// txtLower
			// 
			txtLower.AutoSize = true;
			txtLower.Location = new Point(12, 9);
			txtLower.Name = "txtLower";
			txtLower.Size = new Size(13, 15);
			txtLower.TabIndex = 0;
			txtLower.Text = "3";
			txtLower.Click += txtLower_Click;
			// 
			// txtUpper
			// 
			txtUpper.AutoSize = true;
			txtUpper.Location = new Point(12, 37);
			txtUpper.Name = "txtUpper";
			txtUpper.Size = new Size(19, 15);
			txtUpper.TabIndex = 1;
			txtUpper.Text = "18";
			txtUpper.Click += txtUpper_Click;
			// 
			// startButton
			// 
			startButton.Location = new Point(226, 142);
			startButton.Name = "startButton";
			startButton.Size = new Size(75, 23);
			startButton.TabIndex = 2;
			startButton.Text = "Start";
			startButton.UseVisualStyleBackColor = true;
			startButton.Click += startButton_Click;
			// 
			// stopButton
			// 
			stopButton.Location = new Point(226, 194);
			stopButton.Name = "stopButton";
			stopButton.Size = new Size(75, 23);
			stopButton.TabIndex = 3;
			stopButton.Text = "Stop";
			stopButton.UseVisualStyleBackColor = true;
			stopButton.Click += stopButton_Click;
			// 
			// output
			// 
			output.AutoSize = true;
			output.Location = new Point(300, 326);
			output.Name = "output";
			output.Size = new Size(146, 15);
			output.TabIndex = 5;
			output.Text = "Here will be your numbers";
			output.Click += output_Click;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(output);
			Controls.Add(stopButton);
			Controls.Add(startButton);
			Controls.Add(txtUpper);
			Controls.Add(txtLower);
			Name = "Form1";
			Text = "Form1";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label txtLower;
		private Label txtUpper;
		private Button startButton;
		private Button stopButton;
		private Label output;
	}
}
