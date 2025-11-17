using Innovatec.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Innovatec
{
    public partial class Form1 : Form
    {
        private Arbol tree;
        private Grafo graph;
        public Form1()
        {
            InitializeComponent();
            tree = new Arbol("Innovatec");
            graph = new Grafo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string origen = tbInicioOrigen.Text.Trim();
            string destino = tbFinDestino.Text.Trim();

            if (string.IsNullOrEmpty(origen) || string.IsNullOrEmpty(destino))
            {
                MessageBox.Show("Ingrese origen y destino para calcular la ruta más corta.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = graph.Dijkstra(origen, destino);
            var path = resultado.Item1;
            var cost = resultado.Item2;
            if (path == null || path.Count == 0 || double.IsInfinity(cost))
            {
                MessageBox.Show($"No existe ruta entre {origen} y {destino}.", "Ruta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void tbFinDestino_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void RefreshTreeView()
        {
            tvArbol.Nodes.Clear();

            if (tree == null || tree.Raiz == null)
                return;

            TreeNode raizUI = CrearNodoUI(tree.Raiz);
            tvArbol.Nodes.Add(raizUI);
            tvArbol.ExpandAll();
        }

        private TreeNode CrearNodoUI(Nodo nodo)
        {
            TreeNode uiNode = new TreeNode(nodo.Nombre);

            foreach (var hijo in nodo.Hijos)
            {
                uiNode.Nodes.Add(CrearNodoUI(hijo));
            }

            return uiNode;
        }

        
        private void SelectTreeNodeByText(TreeNodeCollection nodes, string text)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Text.Equals(text, StringComparison.OrdinalIgnoreCase))
                {
                    node.EnsureVisible(); 
                    node.TreeView.SelectedNode = node;
                    return;
                }
               
                SelectTreeNodeByText(node.Nodes, text);
            }
        }

        private void RefreshGraphLists()
        {
            lbNodo.Items.Clear();
            foreach (var nodo in graph.Nodos) // Depende de cómo tengas tu clase
            {
                lbNodo.Items.Add(nodo);
            }
        }


        private void btnInsertar_Click_1(object sender, EventArgs e)
        {
            string padre = tbNodoPadre.Text.Trim();
            string hijo = tbNodoHijo.Text.Trim();

            if (padre == "" || hijo == "")
            {
                MessageBox.Show("Debe ingresar padre e hijo.");
                return;
            }

            if (!tree.Insertar(padre, hijo))
            {
                MessageBox.Show($"No existe el nodo padre '{padre}'.");
            }
            RefreshTreeView();
        }

        private void btnContarNodo_Click_1(object sender, EventArgs e)
        {
            int total = tree.Contar();
            MessageBox.Show($"Total de nodos en el árbol: {total}", "Conteo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshTreeView();
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            string nombre = tbNombreNodo.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese el nombre del nodo a buscar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool existe = tree.Buscar(nombre);
            MessageBox.Show(existe ? $"Nodo '{nombre}' encontrado." : $"Nodo '{nombre}' NO existe.",
                            "Buscar", MessageBoxButtons.OK,
                            existe ? MessageBoxIcon.Information : MessageBoxIcon.Exclamation);

            if (existe)
            {
                SelectTreeNodeByText(tvArbol.Nodes, nombre);
            }
            RefreshTreeView();
        }

        private void btnVerNivel_Click_1(object sender, EventArgs e)
        {
            string nombre = tbNombreNodo2.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese el nombre del nodo para ver su nivel.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nivel = tree.GetLevelOf(nombre); // adapta si tu método tiene otro nombre
            if (nivel >= 0)
                MessageBox.Show($"Nivel de '{nombre}': {nivel}", "Nivel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show($"Nodo '{nombre}' no encontrado.", "Nivel", MessageBoxButtons.OK, MessageBoxIcon.Error);
            RefreshTreeView();
        }

        private void btnAñadirNodo_Click_1(object sender, EventArgs e)
        {
            string nombre = tbGrafoNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese el nombre del nodo.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            graph.AgregarNodo(nombre); // o graph.AgregarNodo(nombre) según tu clase
            MessageBox.Show($"Nodo '{nombre}' agregado al grafo.", "Grafo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshGraphLists();
            RefreshTreeView();
        }

        private void btnAñadirArista_Click_1(object sender, EventArgs e)
        {
            string origen = tbGrafoOrigen.Text.Trim();
            string destino = tbGrafoDestino.Text.Trim();

            if (!int.TryParse(tbGrafoDistancia.Text.Trim(), out int distancia))
            {
                MessageBox.Show("Ingrese una distancia válida (número entero).", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(origen) || string.IsNullOrEmpty(destino))
            {
                MessageBox.Show("Ingrese origen y destino para la arista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            graph.AgregarArista(origen, destino, distancia);
            MessageBox.Show($"Arista añadida: {origen} <-> {destino} ({distancia}).", "Grafo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshTreeView();
        }

        private void btnMostrarCone_Click_1(object sender, EventArgs e)
        {
            try
            {
                lbArista.Items.Clear();
                var aristas = graph.GetAristas();
                if (aristas != null && aristas.Count > 0)
                {
                    foreach (var arista in aristas)
                    {
                        lbArista.Items.Add($"{arista.Item1} <-> {arista.Item2} ({arista.Item3})");
                    }
                    MessageBox.Show("Conexiones cargadas en la lista.", "Conexiones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No hay conexiones para mostrar.", "Conexiones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error mostrando conexiones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefreshTreeView();
        }

        private void btnConexo_Click_1(object sender, EventArgs e)
        {
            bool conexo = graph.EsConexo();
            MessageBox.Show(conexo ? "El grafo es conexo." : "El grafo NO es conexo.", "Conexidad", MessageBoxButtons.OK,
                            conexo ? MessageBoxIcon.Information : MessageBoxIcon.Exclamation);
            RefreshTreeView();
        }
    }
}
