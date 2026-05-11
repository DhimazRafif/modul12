namespace modul12_103082430003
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
            tbAngka = new TextBox();
            tbPangkat = new TextBox();
            btnInput = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // tbAngka
            // 
            tbAngka.Location = new Point(149, 124);
            tbAngka.Name = "tbAngka";
            tbAngka.Size = new Size(125, 27);
            tbAngka.TabIndex = 0;
            // 
            // tbPangkat
            // 
            tbPangkat.Location = new Point(307, 124);
            tbPangkat.Name = "tbPangkat";
            tbPangkat.Size = new Size(125, 27);
            tbPangkat.TabIndex = 1;
            // 
            // btnInput
            // 
            btnInput.Location = new Point(477, 124);
            btnInput.Name = "btnInput";
            btnInput.Size = new Size(94, 29);
            btnInput.TabIndex = 2;
            btnInput.Text = "Input";
            btnInput.UseVisualStyleBackColor = true;
            btnInput.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(216, 188);
            label1.Name = "label1";
            label1.Size = new Size(136, 20);
            label1.TabIndex = 3;
            label1.Text = "Hasil Perpangkatan";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnInput);
            Controls.Add(tbPangkat);
            Controls.Add(tbAngka);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbAngka;
        private TextBox tbPangkat;
        private Button btnInput;
        private Label label1;
    }
}
