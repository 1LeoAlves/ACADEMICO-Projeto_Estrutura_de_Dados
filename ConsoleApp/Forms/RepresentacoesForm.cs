
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ConsoleApp.Classes;
using ConsoleApp.Models;

namespace ConsoleApp.Forms
{
    public class RepresentacoesForm : Form
    {
        private readonly Grafo _grafo;
        private readonly Color fundo = Color.FromArgb(18, 24, 38);
        private readonly Color painel = Color.FromArgb(27, 36, 54);
        private readonly Color destaque = Color.FromArgb(45, 130, 230);
        private readonly Color texto = Color.White;
        private readonly Color secundaria = Color.Silver;

        public RepresentacoesForm(Grafo grafo)
        {
            _grafo = grafo;
            Text = "RoutaLab | Representações do Grafo";
            Size = new Size(1050, 700);
            MinimumSize = new Size(800, 550);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = fundo;
            ForeColor = texto;
            Font = new Font("Segoe UI", 10);
            CriarInterface();
        }

        private void CriarInterface()
        {
            var titulo = new Label { Text = "REPRESENTAÇÕES DO GRAFO", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = texto, Dock = DockStyle.Top, Height = 55, Padding = new Padding(15, 10, 0, 0) };
            var descricao = new Label { Text = "Visualização das conexões entre cidades e suas distâncias em quilômetros.", ForeColor = secundaria, Dock = DockStyle.Top, Height = 35, Padding = new Padding(18, 0, 0, 0) };
            var abas = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10) };
            var abaArestas = new TabPage("Lista de arestas") { BackColor = fundo };
            var abaAdjacencia = new TabPage("Lista de adjacência") { BackColor = fundo };
            var abaMatriz = new TabPage("Matriz de adjacência") { BackColor = fundo };
            abas.TabPages.AddRange(new[] { abaArestas, abaAdjacencia, abaMatriz });
            Controls.Add(abas);
            Controls.Add(descricao);
            Controls.Add(titulo);
            ExibirArestas(abaArestas);
            ExibirAdjacencia(abaAdjacencia);
            ExibirMatriz(abaMatriz);
        }

        private Label CriarDescricao(string conteudo)
        {
            return new Label { Text = conteudo, Dock = DockStyle.Top, Height = 55, ForeColor = secundaria, Padding = new Padding(15, 12, 10, 0) };
        }

        private void ExibirArestas(TabPage aba)
        {
            aba.Controls.Add(CriarDescricao("Cada cartão representa um trecho de estrada entre duas cidades. A distância é o peso da conexão."));
            var lista = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12), BackColor = fundo };
            foreach (var conexao in _grafo.Conexoes)
            {
                string origem = _grafo.BuscarLugar(conexao.Origem)?.Nome ?? "Lugar não encontrado";
                string destino = _grafo.BuscarLugar(conexao.Destino)?.Nome ?? "Lugar não encontrado";
                var cartao = new Panel { Size = new Size(440, 85), BackColor = painel, Margin = new Padding(8) };
                cartao.Controls.Add(new Label { Text = origem, Location = new Point(15, 15), AutoSize = true, ForeColor = texto, Font = new Font("Segoe UI", 11, FontStyle.Bold) });
                cartao.Controls.Add(new Label { Text = "→", Location = new Point(190, 15), AutoSize = true, ForeColor = destaque, Font = new Font("Segoe UI", 15, FontStyle.Bold) });
                cartao.Controls.Add(new Label { Text = destino, Location = new Point(230, 15), AutoSize = true, ForeColor = texto, Font = new Font("Segoe UI", 11, FontStyle.Bold) });
                cartao.Controls.Add(new Label { Text = $"Distância: {conexao.Distancia:N2} km", Location = new Point(15, 50), AutoSize = true, ForeColor = secundaria });
                lista.Controls.Add(cartao);
            }
            if (_grafo.Conexoes.Count == 0) lista.Controls.Add(new Label { Text = "Nenhuma conexão cadastrada.", ForeColor = secundaria, AutoSize = true });
            aba.Controls.Add(lista);
        }

        private void ExibirAdjacencia(TabPage aba)
        {
            aba.Controls.Add(CriarDescricao("Cada cidade aparece com todos os seus vizinhos diretamente conectados e a distância até eles."));
            var lista = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12), BackColor = fundo };
            var adjacencia = _grafo.GerarListaAdjacencia();
            foreach (var lugar in _grafo.Lugares)
            {
                var cartao = new Panel { Width = 900, Height = 85, BackColor = painel, Margin = new Padding(5) };
                cartao.Controls.Add(new Label { Text = lugar.Nome, Location = new Point(15, 12), AutoSize = true, ForeColor = texto, Font = new Font("Segoe UI", 11, FontStyle.Bold) });
                string vizinhos = adjacencia.TryGetValue(lugar.Id, out var conexoes) && conexoes.Count > 0
                    ? string.Join("   |   ", conexoes.Select(c => $"{_grafo.BuscarLugar(c.Destino)?.Nome ?? "?"} ({c.Peso:N2} km)"))
                    : "Sem conexões cadastradas";
                cartao.Controls.Add(new Label { Text = "Conectado a: " + vizinhos, Location = new Point(15, 45), AutoSize = true, ForeColor = secundaria });
                lista.Controls.Add(cartao);
            }
            if (_grafo.Lugares.Count == 0) lista.Controls.Add(new Label { Text = "Nenhum lugar cadastrado.", ForeColor = secundaria, AutoSize = true });
            aba.Controls.Add(lista);
        }

        private void ExibirMatriz(TabPage aba)
        {
            aba.Controls.Add(CriarDescricao("As linhas e colunas representam as cidades. O valor indica a distância direta; o traço indica que não existe conexão."));
            var matriz = _grafo.GerarMatrizAdjacencia();
            var grade = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = fundo,
                ForeColor = Color.Black,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersWidth = 180,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                MultiSelect = false,
                BorderStyle = BorderStyle.None
            };
            grade.ColumnHeadersDefaultCellStyle.BackColor = painel;
            grade.ColumnHeadersDefaultCellStyle.ForeColor = texto;
            grade.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grade.EnableHeadersVisualStyles = false;
            grade.RowHeadersDefaultCellStyle.BackColor = painel;
            grade.RowHeadersDefaultCellStyle.ForeColor = texto;
            grade.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grade.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grade.DefaultCellStyle.SelectionBackColor = destaque;
            grade.DefaultCellStyle.SelectionForeColor = Color.White;

            foreach (var lugar in _grafo.Lugares)
                grade.Columns.Add($"col{lugar.Id}", lugar.Nome);

            for (int i = 0; i < _grafo.Lugares.Count; i++)
            {
                int linha = grade.Rows.Add();
                grade.Rows[linha].HeaderCell.Value = _grafo.Lugares[i].Nome;
                for (int j = 0; j < _grafo.Lugares.Count; j++)
                {
                    double distancia = matriz[i, j];
                    bool conectado = distancia != 0;
                    grade.Rows[linha].Cells[j].Value = conectado ? $"{distancia:N2} km" : "—";
                    grade.Rows[linha].Cells[j].Style.BackColor = conectado ? Color.FromArgb(190, 225, 205) : Color.FromArgb(225, 225, 225);
                }
            }
            aba.Controls.Add(grade);
        }
    }
}
