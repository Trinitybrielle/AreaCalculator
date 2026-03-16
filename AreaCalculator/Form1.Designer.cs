namespace AreaCalculator
{
    public partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWidth = new Label();
            txtWidth = new TextBox();
            lblHeight = new Label();
            txtHeight = new TextBox();
            lblTotal = new Label();
            btnCalculate = new Button();
            SuspendLayout();
            // 
            // lblWidth
            // 
            lblWidth.AutoSize = true;
            lblWidth.Location = new Point(23, 15);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(60, 25);
            lblWidth.TabIndex = 0;
            lblWidth.Text = "Width";
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(98, 15);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(150, 31);
            txtWidth.TabIndex = 1;
            txtWidth.Text = "0";
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(33, 85);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(65, 25);
            lblHeight.TabIndex = 2;
            lblHeight.Text = "Height";
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(98, 85);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(150, 31);
            txtHeight.TabIndex = 3;
            txtHeight.Text = "0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(180, 165);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(68, 25);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total: 0";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(136, 232);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(112, 34);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(290, 381);
            Controls.Add(btnCalculate);
            Controls.Add(lblTotal);
            Controls.Add(txtHeight);
            Controls.Add(lblHeight);
            Controls.Add(txtWidth);
            Controls.Add(lblWidth);
            Name = "Form1";
            Text = "Area";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWidth;
        private TextBox txtWidth;
        private Label lblHeight;
        private TextBox txtHeight;
        private Label lblTotal;
        private Button btnCalculate;
    }
}