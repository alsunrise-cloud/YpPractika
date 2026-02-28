using System;
using WF = System.Windows.Forms;

namespace YpPractika
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private WF.Label label1;
        private WF.Label label2;
        private WF.TextBox textBox1;
        private WF.TextBox textBox2;
        private WF.Button button1;
        private WF.PictureBox pictureBox1;

        private void InitializeComponent()
        {
            this.label1 = new WF.Label();
            this.label2 = new WF.Label();
            this.textBox1 = new WF.TextBox();
            this.textBox2 = new WF.TextBox();
            this.button1 = new WF.Button();
            this.pictureBox1 = new WF.PictureBox();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.Text = "Логин";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.Text = "Пароль";

            this.textBox1.Location = new System.Drawing.Point(80, 17);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(120, 20);

            this.textBox2.Location = new System.Drawing.Point(80, 47);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(120, 20);

            this.button1.Location = new System.Drawing.Point(80, 80);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 35);
            this.button1.Text = "Вход";
            this.button1.UseVisualStyleBackColor = true;

            this.pictureBox1.Location = new System.Drawing.Point(20, 130);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(180, 100);
            this.pictureBox1.TabStop = false;

            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}