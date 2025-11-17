namespace Innovatec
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
            this.lblNodoPadre = new System.Windows.Forms.Label();
            this.NodoHijo = new System.Windows.Forms.Label();
            this.NombreNodo1 = new System.Windows.Forms.Label();
            this.NombreNodo2 = new System.Windows.Forms.Label();
            this.tbNodoPadre = new System.Windows.Forms.TextBox();
            this.tbNodoHijo = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.gbArbolJerarquía = new System.Windows.Forms.GroupBox();
            this.btnContarNodo = new System.Windows.Forms.Button();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnVerNivel = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.lblDestino = new System.Windows.Forms.Label();
            this.lblOrigen = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.btnAñadirArista = new System.Windows.Forms.Button();
            this.btnAñadirNodo = new System.Windows.Forms.Button();
            this.tbDistancia = new System.Windows.Forms.TextBox();
            this.tbDestino = new System.Windows.Forms.TextBox();
            this.tbOrigen = new System.Windows.Forms.TextBox();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.lbNodo = new System.Windows.Forms.ListBox();
            this.lbArista = new System.Windows.Forms.ListBox();
            this.tbFinDestino = new System.Windows.Forms.TextBox();
            this.tbInicioOrigen = new System.Windows.Forms.TextBox();
            this.btnRutaCorta = new System.Windows.Forms.Button();
            this.btnConexo = new System.Windows.Forms.Button();
            this.btnMostrarCone = new System.Windows.Forms.Button();
            this.gbArbolJerarquía.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNodoPadre
            // 
            this.lblNodoPadre.AutoSize = true;
            this.lblNodoPadre.Location = new System.Drawing.Point(4, 34);
            this.lblNodoPadre.Name = "lblNodoPadre";
            this.lblNodoPadre.Size = new System.Drawing.Size(81, 16);
            this.lblNodoPadre.TabIndex = 1;
            this.lblNodoPadre.Text = "Nodo Padre";
            // 
            // NodoHijo
            // 
            this.NodoHijo.AutoSize = true;
            this.NodoHijo.Location = new System.Drawing.Point(4, 62);
            this.NodoHijo.Name = "NodoHijo";
            this.NodoHijo.Size = new System.Drawing.Size(68, 16);
            this.NodoHijo.TabIndex = 2;
            this.NodoHijo.Text = "Nodo Hijo";
            // 
            // NombreNodo1
            // 
            this.NombreNodo1.AutoSize = true;
            this.NombreNodo1.Location = new System.Drawing.Point(4, 118);
            this.NombreNodo1.Name = "NombreNodo1";
            this.NombreNodo1.Size = new System.Drawing.Size(115, 16);
            this.NombreNodo1.TabIndex = 3;
            this.NombreNodo1.Text = "Nombre del Nodo";
            // 
            // NombreNodo2
            // 
            this.NombreNodo2.AutoSize = true;
            this.NombreNodo2.Location = new System.Drawing.Point(4, 143);
            this.NombreNodo2.Name = "NombreNodo2";
            this.NombreNodo2.Size = new System.Drawing.Size(115, 16);
            this.NombreNodo2.TabIndex = 4;
            this.NombreNodo2.Text = "Nombre del Nodo";
            // 
            // tbNodoPadre
            // 
            this.tbNodoPadre.Location = new System.Drawing.Point(91, 34);
            this.tbNodoPadre.Name = "tbNodoPadre";
            this.tbNodoPadre.Size = new System.Drawing.Size(166, 22);
            this.tbNodoPadre.TabIndex = 5;
            // 
            // tbNodoHijo
            // 
            this.tbNodoHijo.Location = new System.Drawing.Point(78, 59);
            this.tbNodoHijo.Name = "tbNodoHijo";
            this.tbNodoHijo.Size = new System.Drawing.Size(171, 22);
            this.tbNodoHijo.TabIndex = 6;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(125, 115);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(187, 22);
            this.textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(125, 140);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(187, 22);
            this.textBox2.TabIndex = 8;
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(7, 182);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(466, 292);
            this.treeView1.TabIndex = 9;
            // 
            // gbArbolJerarquía
            // 
            this.gbArbolJerarquía.Controls.Add(this.btnVerNivel);
            this.gbArbolJerarquía.Controls.Add(this.btnBuscar);
            this.gbArbolJerarquía.Controls.Add(this.btnInsertar);
            this.gbArbolJerarquía.Controls.Add(this.btnContarNodo);
            this.gbArbolJerarquía.Controls.Add(this.treeView1);
            this.gbArbolJerarquía.Controls.Add(this.textBox2);
            this.gbArbolJerarquía.Controls.Add(this.lblNodoPadre);
            this.gbArbolJerarquía.Controls.Add(this.textBox1);
            this.gbArbolJerarquía.Controls.Add(this.NodoHijo);
            this.gbArbolJerarquía.Controls.Add(this.tbNodoHijo);
            this.gbArbolJerarquía.Controls.Add(this.NombreNodo1);
            this.gbArbolJerarquía.Controls.Add(this.tbNodoPadre);
            this.gbArbolJerarquía.Controls.Add(this.NombreNodo2);
            this.gbArbolJerarquía.Location = new System.Drawing.Point(6, 12);
            this.gbArbolJerarquía.Name = "gbArbolJerarquía";
            this.gbArbolJerarquía.Size = new System.Drawing.Size(508, 483);
            this.gbArbolJerarquía.TabIndex = 10;
            this.gbArbolJerarquía.TabStop = false;
            this.gbArbolJerarquía.Text = "Arbol - Jerarquía";
            // 
            // btnContarNodo
            // 
            this.btnContarNodo.Location = new System.Drawing.Point(287, 27);
            this.btnContarNodo.Name = "btnContarNodo";
            this.btnContarNodo.Size = new System.Drawing.Size(89, 54);
            this.btnContarNodo.TabIndex = 10;
            this.btnContarNodo.Text = "Contar Nodo";
            this.btnContarNodo.UseVisualStyleBackColor = true;
            // 
            // btnInsertar
            // 
            this.btnInsertar.Location = new System.Drawing.Point(395, 27);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(78, 54);
            this.btnInsertar.TabIndex = 11;
            this.btnInsertar.Text = "Insertar";
            this.btnInsertar.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(332, 114);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(81, 48);
            this.btnBuscar.TabIndex = 12;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnVerNivel
            // 
            this.btnVerNivel.Location = new System.Drawing.Point(419, 115);
            this.btnVerNivel.Name = "btnVerNivel";
            this.btnVerNivel.Size = new System.Drawing.Size(81, 48);
            this.btnVerNivel.TabIndex = 13;
            this.btnVerNivel.Text = "Ver Nivel";
            this.btnVerNivel.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnMostrarCone);
            this.groupBox1.Controls.Add(this.btnConexo);
            this.groupBox1.Controls.Add(this.btnRutaCorta);
            this.groupBox1.Controls.Add(this.tbInicioOrigen);
            this.groupBox1.Controls.Add(this.tbFinDestino);
            this.groupBox1.Controls.Add(this.lbArista);
            this.groupBox1.Controls.Add(this.lbNodo);
            this.groupBox1.Controls.Add(this.tbNombre);
            this.groupBox1.Controls.Add(this.tbOrigen);
            this.groupBox1.Controls.Add(this.tbDestino);
            this.groupBox1.Controls.Add(this.tbDistancia);
            this.groupBox1.Controls.Add(this.btnAñadirNodo);
            this.groupBox1.Controls.Add(this.btnAñadirArista);
            this.groupBox1.Controls.Add(this.lblNombre);
            this.groupBox1.Controls.Add(this.lblOrigen);
            this.groupBox1.Controls.Add(this.lblDestino);
            this.groupBox1.Controls.Add(this.lblDistancia);
            this.groupBox1.Location = new System.Drawing.Point(534, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(575, 480);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Grafos - Rutas";
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.Location = new System.Drawing.Point(15, 119);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Size = new System.Drawing.Size(63, 16);
            this.lblDistancia.TabIndex = 2;
            this.lblDistancia.Text = "Distancia";
            // 
            // lblDestino
            // 
            this.lblDestino.AutoSize = true;
            this.lblDestino.Location = new System.Drawing.Point(15, 88);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(53, 16);
            this.lblDestino.TabIndex = 3;
            this.lblDestino.Text = "Destino";
            // 
            // lblOrigen
            // 
            this.lblOrigen.AutoSize = true;
            this.lblOrigen.Location = new System.Drawing.Point(15, 57);
            this.lblOrigen.Name = "lblOrigen";
            this.lblOrigen.Size = new System.Drawing.Size(47, 16);
            this.lblOrigen.TabIndex = 4;
            this.lblOrigen.Text = "Origen";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(15, 25);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(56, 16);
            this.lblNombre.TabIndex = 5;
            this.lblNombre.Text = "Nombre";
            // 
            // btnAñadirArista
            // 
            this.btnAñadirArista.Location = new System.Drawing.Point(340, 90);
            this.btnAñadirArista.Name = "btnAñadirArista";
            this.btnAñadirArista.Size = new System.Drawing.Size(155, 48);
            this.btnAñadirArista.TabIndex = 13;
            this.btnAñadirArista.Text = "Añadir Arista";
            this.btnAñadirArista.UseVisualStyleBackColor = true;
            // 
            // btnAñadirNodo
            // 
            this.btnAñadirNodo.Location = new System.Drawing.Point(340, 25);
            this.btnAñadirNodo.Name = "btnAñadirNodo";
            this.btnAñadirNodo.Size = new System.Drawing.Size(155, 48);
            this.btnAñadirNodo.TabIndex = 14;
            this.btnAñadirNodo.Text = "Añadir Nodo";
            this.btnAñadirNodo.UseVisualStyleBackColor = true;
            // 
            // tbDistancia
            // 
            this.tbDistancia.Location = new System.Drawing.Point(84, 116);
            this.tbDistancia.Name = "tbDistancia";
            this.tbDistancia.Size = new System.Drawing.Size(233, 22);
            this.tbDistancia.TabIndex = 15;
            // 
            // tbDestino
            // 
            this.tbDestino.Location = new System.Drawing.Point(74, 85);
            this.tbDestino.Name = "tbDestino";
            this.tbDestino.Size = new System.Drawing.Size(243, 22);
            this.tbDestino.TabIndex = 16;
            // 
            // tbOrigen
            // 
            this.tbOrigen.Location = new System.Drawing.Point(68, 54);
            this.tbOrigen.Name = "tbOrigen";
            this.tbOrigen.Size = new System.Drawing.Size(249, 22);
            this.tbOrigen.TabIndex = 17;
            // 
            // tbNombre
            // 
            this.tbNombre.Location = new System.Drawing.Point(77, 22);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(240, 22);
            this.tbNombre.TabIndex = 18;
            // 
            // lbNodo
            // 
            this.lbNodo.FormattingEnabled = true;
            this.lbNodo.ItemHeight = 16;
            this.lbNodo.Location = new System.Drawing.Point(25, 156);
            this.lbNodo.Name = "lbNodo";
            this.lbNodo.Size = new System.Drawing.Size(224, 164);
            this.lbNodo.TabIndex = 19;
            // 
            // lbArista
            // 
            this.lbArista.FormattingEnabled = true;
            this.lbArista.ItemHeight = 16;
            this.lbArista.Location = new System.Drawing.Point(307, 156);
            this.lbArista.Name = "lbArista";
            this.lbArista.Size = new System.Drawing.Size(224, 164);
            this.lbArista.TabIndex = 20;
            // 
            // tbFinDestino
            // 
            this.tbFinDestino.Location = new System.Drawing.Point(25, 370);
            this.tbFinDestino.Name = "tbFinDestino";
            this.tbFinDestino.Size = new System.Drawing.Size(233, 22);
            this.tbFinDestino.TabIndex = 21;
            // 
            // tbInicioOrigen
            // 
            this.tbInicioOrigen.Location = new System.Drawing.Point(25, 342);
            this.tbInicioOrigen.Name = "tbInicioOrigen";
            this.tbInicioOrigen.Size = new System.Drawing.Size(233, 22);
            this.tbInicioOrigen.TabIndex = 22;
            // 
            // btnRutaCorta
            // 
            this.btnRutaCorta.Location = new System.Drawing.Point(68, 408);
            this.btnRutaCorta.Name = "btnRutaCorta";
            this.btnRutaCorta.Size = new System.Drawing.Size(155, 48);
            this.btnRutaCorta.TabIndex = 23;
            this.btnRutaCorta.Text = "La Ruta Mas corta";
            this.btnRutaCorta.UseVisualStyleBackColor = true;
            this.btnRutaCorta.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnConexo
            // 
            this.btnConexo.Location = new System.Drawing.Point(340, 408);
            this.btnConexo.Name = "btnConexo";
            this.btnConexo.Size = new System.Drawing.Size(155, 48);
            this.btnConexo.TabIndex = 24;
            this.btnConexo.Text = "Es conexo?";
            this.btnConexo.UseVisualStyleBackColor = true;
            // 
            // btnMostrarCone
            // 
            this.btnMostrarCone.Location = new System.Drawing.Point(340, 344);
            this.btnMostrarCone.Name = "btnMostrarCone";
            this.btnMostrarCone.Size = new System.Drawing.Size(155, 48);
            this.btnMostrarCone.TabIndex = 25;
            this.btnMostrarCone.Text = "Mostrar Las Conexiones";
            this.btnMostrarCone.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1117, 498);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbArbolJerarquía);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbArbolJerarquía.ResumeLayout(false);
            this.gbArbolJerarquía.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblNodoPadre;
        private System.Windows.Forms.Label NodoHijo;
        private System.Windows.Forms.Label NombreNodo1;
        private System.Windows.Forms.Label NombreNodo2;
        private System.Windows.Forms.TextBox tbNodoPadre;
        private System.Windows.Forms.TextBox tbNodoHijo;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.GroupBox gbArbolJerarquía;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Button btnContarNodo;
        private System.Windows.Forms.Button btnVerNivel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.TextBox tbOrigen;
        private System.Windows.Forms.TextBox tbDestino;
        private System.Windows.Forms.TextBox tbDistancia;
        private System.Windows.Forms.Button btnAñadirNodo;
        private System.Windows.Forms.Button btnAñadirArista;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.Button btnRutaCorta;
        private System.Windows.Forms.TextBox tbInicioOrigen;
        private System.Windows.Forms.TextBox tbFinDestino;
        private System.Windows.Forms.ListBox lbArista;
        private System.Windows.Forms.ListBox lbNodo;
        private System.Windows.Forms.Button btnMostrarCone;
        private System.Windows.Forms.Button btnConexo;
    }
}

