namespace PROYECTO1_HILOS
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
            this.btnCargar = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            this.dgvAltos = new System.Windows.Forms.DataGridView();
            this.dgvTodos = new System.Windows.Forms.DataGridView();
            this.dgvBajos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAltos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBajos)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCargar
            // 
            this.btnCargar.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnCargar.Location = new System.Drawing.Point(1022, 591);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(160, 60);
            this.btnCargar.TabIndex = 0;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = false;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(873, 627);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(40, 13);
            this.lblEstado.TabIndex = 1;
            this.lblEstado.Text = "Estado";
            // 
            // dgvAltos
            // 
            this.dgvAltos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAltos.Location = new System.Drawing.Point(29, 53);
            this.dgvAltos.Name = "dgvAltos";
            this.dgvAltos.Size = new System.Drawing.Size(335, 465);
            this.dgvAltos.TabIndex = 2;
            // 
            // dgvTodos
            // 
            this.dgvTodos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTodos.Location = new System.Drawing.Point(835, 53);
            this.dgvTodos.Name = "dgvTodos";
            this.dgvTodos.Size = new System.Drawing.Size(334, 465);
            this.dgvTodos.TabIndex = 3;
            // 
            // dgvBajos
            // 
            this.dgvBajos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBajos.Location = new System.Drawing.Point(441, 53);
            this.dgvBajos.Name = "dgvBajos";
            this.dgvBajos.Size = new System.Drawing.Size(317, 465);
            this.dgvBajos.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 672);
            this.Controls.Add(this.dgvBajos);
            this.Controls.Add(this.dgvTodos);
            this.Controls.Add(this.dgvAltos);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.btnCargar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAltos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBajos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.DataGridView dgvAltos;
        private System.Windows.Forms.DataGridView dgvTodos;
        private System.Windows.Forms.DataGridView dgvBajos;
    }
}

