namespace _4JLSC_LuceroLopez_10._01
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbcampo = new System.Windows.Forms.Label();
            this.tbbuscar = new System.Windows.Forms.TextBox();
            this.btbuscar = new System.Windows.Forms.Button();
            this.btmostrartodos = new System.Windows.Forms.Button();
            this.dgvRegistro = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistro)).BeginInit();
            this.SuspendLayout();
            // 
            // lbcampo
            // 
            this.lbcampo.AutoSize = true;
            this.lbcampo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbcampo.Location = new System.Drawing.Point(143, 58);
            this.lbcampo.Name = "lbcampo";
            this.lbcampo.Size = new System.Drawing.Size(56, 16);
            this.lbcampo.TabIndex = 0;
            this.lbcampo.Text = "Campo";
            // 
            // tbbuscar
            // 
            this.tbbuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbbuscar.Location = new System.Drawing.Point(265, 51);
            this.tbbuscar.Name = "tbbuscar";
            this.tbbuscar.Size = new System.Drawing.Size(100, 22);
            this.tbbuscar.TabIndex = 1;
            // 
            // btbuscar
            // 
            this.btbuscar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btbuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbuscar.Location = new System.Drawing.Point(497, 42);
            this.btbuscar.Name = "btbuscar";
            this.btbuscar.Size = new System.Drawing.Size(75, 42);
            this.btbuscar.TabIndex = 2;
            this.btbuscar.Text = "Buscar";
            this.btbuscar.UseVisualStyleBackColor = false;
            this.btbuscar.Click += new System.EventHandler(this.btbuscar_Click);
            // 
            // btmostrartodos
            // 
            this.btmostrartodos.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btmostrartodos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btmostrartodos.Location = new System.Drawing.Point(597, 42);
            this.btmostrartodos.Name = "btmostrartodos";
            this.btmostrartodos.Size = new System.Drawing.Size(75, 42);
            this.btmostrartodos.TabIndex = 3;
            this.btmostrartodos.Text = "Mostrar Todos";
            this.btmostrartodos.UseVisualStyleBackColor = false;
            this.btmostrartodos.Click += new System.EventHandler(this.btmostrartodos_Click);
            // 
            // dgvRegistro
            // 
            this.dgvRegistro.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.dgvRegistro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegistro.Location = new System.Drawing.Point(146, 122);
            this.dgvRegistro.Name = "dgvRegistro";
            this.dgvRegistro.Size = new System.Drawing.Size(526, 254);
            this.dgvRegistro.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_4JLSC_LuceroLopez_10._01.Properties.Resources.pastel_color_checkered_seamless_background_free_vector;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvRegistro);
            this.Controls.Add(this.btmostrartodos);
            this.Controls.Add(this.btbuscar);
            this.Controls.Add(this.tbbuscar);
            this.Controls.Add(this.lbcampo);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbcampo;
        private System.Windows.Forms.TextBox tbbuscar;
        private System.Windows.Forms.Button btbuscar;
        private System.Windows.Forms.Button btmostrartodos;
        private System.Windows.Forms.DataGridView dgvRegistro;
    }
}

