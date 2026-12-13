namespace MinesweeperCoursework
{
    partial class DifficultyForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnNovice = new System.Windows.Forms.Button();
            this.btnExpert = new System.Windows.Forms.Button();
            this.btnAmateur = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial Black", 28.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(343, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Выберите сложность";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNovice
            // 
            this.btnNovice.BackColor = System.Drawing.Color.LightGreen;
            this.btnNovice.Font = new System.Drawing.Font("Arial Black", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnNovice.ForeColor = System.Drawing.Color.Black;
            this.btnNovice.Location = new System.Drawing.Point(767, 267);
            this.btnNovice.Name = "btnNovice";
            this.btnNovice.Size = new System.Drawing.Size(350, 60);
            this.btnNovice.TabIndex = 2;
            this.btnNovice.Text = "Новичок (9×9, 10 мин)";
            this.btnNovice.UseVisualStyleBackColor = false;
            this.btnNovice.Click += new System.EventHandler(this.btnNovice_Click);
            // 
            // btnExpert
            // 
            this.btnExpert.BackColor = System.Drawing.Color.LightCoral;
            this.btnExpert.Font = new System.Drawing.Font("Arial", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExpert.ForeColor = System.Drawing.Color.Black;
            this.btnExpert.Location = new System.Drawing.Point(767, 470);
            this.btnExpert.Name = "btnExpert";
            this.btnExpert.Size = new System.Drawing.Size(350, 60);
            this.btnExpert.TabIndex = 3;
            this.btnExpert.Text = "Эксперт (16×32, 99 мин)";
            this.btnExpert.UseVisualStyleBackColor = false;
            this.btnExpert.Click += new System.EventHandler(this.btnExpert_Click);
            // 
            // btnAmateur
            // 
            this.btnAmateur.BackColor = System.Drawing.Color.LightBlue;
            this.btnAmateur.Font = new System.Drawing.Font("Arial Black", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAmateur.ForeColor = System.Drawing.Color.Black;
            this.btnAmateur.Location = new System.Drawing.Point(767, 363);
            this.btnAmateur.Name = "btnAmateur";
            this.btnAmateur.Size = new System.Drawing.Size(350, 60);
            this.btnAmateur.TabIndex = 4;
            this.btnAmateur.Text = "Любитель (16×16, 40 мин)";
            this.btnAmateur.UseVisualStyleBackColor = false;
            this.btnAmateur.Click += new System.EventHandler(this.btnAmateur_Click);
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Arial Black", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBack.Location = new System.Drawing.Point(891, 572);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(200, 50);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // DifficultyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1838, 698);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnAmateur);
            this.Controls.Add(this.btnExpert);
            this.Controls.Add(this.btnNovice);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DifficultyForm";
            this.Text = "Выбор сложности";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DifficultyForm_Load);
            this.Resize += new System.EventHandler(this.DifficultyForm_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnNovice;
        private System.Windows.Forms.Button btnExpert;
        private System.Windows.Forms.Button btnAmateur;
        private System.Windows.Forms.Button btnBack;
    }
}