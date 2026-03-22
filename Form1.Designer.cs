namespace HashImplementation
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
            txtInput = new TextBox();
            txtSecretKey = new TextBox();
            txtOutput = new TextBox();
            btnSHA256 = new Button();
            btnHMAC = new Button();
            btnRSA = new Button();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(0, 38);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(801, 23);
            txtInput.TabIndex = 0;
            // 
            // txtSecretKey
            // 
            txtSecretKey.Location = new Point(0, 93);
            txtSecretKey.Name = "txtSecretKey";
            txtSecretKey.Size = new Size(801, 23);
            txtSecretKey.TabIndex = 1;
            txtSecretKey.TextChanged += txtSecretKey_TextChanged;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(0, 147);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(801, 114);
            txtOutput.TabIndex = 2;
            // 
            // btnSHA256
            // 
            btnSHA256.Location = new Point(207, 299);
            btnSHA256.Name = "btnSHA256";
            btnSHA256.Size = new Size(420, 23);
            btnSHA256.TabIndex = 3;
            btnSHA256.Text = "Calculates SHA-256";
            btnSHA256.UseVisualStyleBackColor = true;
            btnSHA256.Click += btnSHA256_Click;
            // 
            // btnHMAC
            // 
            btnHMAC.Location = new Point(211, 337);
            btnHMAC.Name = "btnHMAC";
            btnHMAC.Size = new Size(416, 23);
            btnHMAC.TabIndex = 4;
            btnHMAC.Text = "Calculates HMAC";
            btnHMAC.UseVisualStyleBackColor = true;
            btnHMAC.Click += btnHMAC_Click;
            // 
            // btnRSA
            // 
            btnRSA.Location = new Point(377, 390);
            btnRSA.Name = "btnRSA";
            btnRSA.Size = new Size(75, 23);
            btnRSA.TabIndex = 5;
            btnRSA.Text = "RSA";
            btnRSA.UseVisualStyleBackColor = true;
            btnRSA.Click += btnRSA_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRSA);
            Controls.Add(btnHMAC);
            Controls.Add(btnSHA256);
            Controls.Add(txtOutput);
            Controls.Add(txtSecretKey);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private TextBox txtSecretKey;
        private TextBox txtOutput;
        private Button btnSHA256;
        private Button btnHMAC;
        private Button bnt;
        private Button btnRSA;
    }
}
