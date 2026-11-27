
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;

using ConsoleApp.Classes;
using ConsoleApp.Models;

namespace ConsoleApp.Forms
{
    public class MainForm : Form
    {
        private readonly Grafo _grafo = new();

        private readonly Color corFundo = Color.FromArgb(18, 24, 38);
        private readonly Color corPainel = Color.FromArgb(27, 36, 54);
        private readonly Color corDestaque = Color.FromArgb(45, 130, 230);
        private readonly Color corTexto = Color.White;
        private readonly Color corSecundaria = Color.Silver;
        private readonly Color corRota = Color.FromArgb(40, 220, 150);

        private Panel painelGrafo = null!;
        private Panel painelBusca = null!;

        private Label lblTotalLugares = null!;
        private Label lblTotalConexoes = null!;
        private Label lblStatus = null!;
        private Label lblResultado = null!;

        private ComboBox comboOrigem = null!;
        private ComboBox comboDestino = null!;

        private ResultadoRota? _ultimaRota;

        public MainForm()
        {
            ConfigurarJanela();
            CriarLayout();
            AtualizarInterface();
        }

        private void ConfigurarJanela()
        {
            Text = "RoutaLab | Sistema de Rotas";
            Size = new Size(1250, 800);
            MinimumSize = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = corFundo;
            ForeColor = corTexto;
            Font = new Font("Segoe UI", 10);

            DoubleBuffered = true;
        }

        private void CriarLayout()
        {
            // ESTRUTURA PRINCIPAL: MENU + CONTEÚDO
            TableLayoutPanel estrutura = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = corFundo,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            estrutura.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 235));

            estrutura.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            estrutura.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Controls.Add(estrutura);

            // MENU LATERAL
            Panel menu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = corPainel,
                Margin = Padding.Empty
            };

            estrutura.Controls.Add(menu, 0, 0);

            CriarMenu(menu);

            // CONTEÚDO PRINCIPAL
            Panel conteudo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = corFundo,
                Margin = Padding.Empty
            };

            estrutura.Controls.Add(conteudo, 1, 0);

            // CABEÇALHO
            Label titulo = new Label
            {
                Text = "Visão geral",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = corTexto,
                Location = new Point(25, 20),
                AutoSize = true
            };

            conteudo.Controls.Add(titulo);

            Label descricao = new Label
            {
                Text = "Gerencie lugares, conexões e encontre os melhores caminhos.",
                ForeColor = corSecundaria,
                Location = new Point(29, 65),
                AutoSize = true
            };

            conteudo.Controls.Add(descricao);

            // CONTADORES
            Panel cardLugares = CriarCard(
                conteudo, "LUGARES", "0", 25, 105);

            lblTotalLugares = cardLugares.Controls
                .OfType<Label>()
                .Last();

            Panel cardConexoes = CriarCard(
                conteudo, "CONEXÕES", "0", 215, 105);

            lblTotalConexoes = cardConexoes.Controls
                .OfType<Label>()
                .Last();

            // PAINEL DO GRAFO
            painelGrafo = new Panel
            {
                BackColor = corPainel,
                BorderStyle = BorderStyle.FixedSingle
            };

            painelGrafo.Paint += DesenharGrafo;

            conteudo.Controls.Add(painelGrafo);

            Label tituloGrafo = new Label
            {
                Text = "MAPA DO GRAFO",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = corTexto,
                Location = new Point(18, 12),
                AutoSize = true
            };

            painelGrafo.Controls.Add(tituloGrafo);
            tituloGrafo.BringToFront();

            // PAINEL DE BUSCA
            painelBusca = new Panel
            {
                BackColor = corPainel,
                BorderStyle = BorderStyle.FixedSingle
            };

            conteudo.Controls.Add(painelBusca);

            CriarPainelBusca();

            // STATUS
            lblStatus = new Label
            {
                Text = "Gere dados de exemplo para começar.",
                AutoSize = true,
                ForeColor = corSecundaria
            };

            conteudo.Controls.Add(lblStatus);

            // REDIMENSIONAMENTO AUTOMÁTICO
            conteudo.Resize += (s, e) =>
                AjustarLayoutConteudo(conteudo);

            AjustarLayoutConteudo(conteudo);
        }

        private void AjustarLayoutConteudo(Panel conteudo)
        {
            int largura = conteudo.ClientSize.Width;
            int altura = conteudo.ClientSize.Height;

            int margem = 25;
            int larguraBusca = 300;
            int espacamento = 18;

            int topo = 205;
            int margemInferior = 55;

            // LARGURA DISPONÍVEL PARA O GRAFO
            int larguraGrafo =
                largura -
                margem -
                larguraBusca -
                espacamento -
                margem;

            larguraGrafo = Math.Max(350, larguraGrafo);

            // ALTURA DOS PAINÉIS
            int alturaPainel = Math.Max(
                300,
                altura - topo - margemInferior);

            // GRAFO
            painelGrafo.Location = new Point(
                margem,
                topo);

            painelGrafo.Size = new Size(
                larguraGrafo,
                alturaPainel);

            // BUSCA
            painelBusca.Location = new Point(
                margem + larguraGrafo + espacamento,
                topo);

            painelBusca.Size = new Size(
                larguraBusca,
                alturaPainel);

            // STATUS
            lblStatus.Location = new Point(
                margem,
                altura - 30);

            painelGrafo.Invalidate();
        }

        private void CriarMenu(Panel menu)
        {
            Label logo = new Label
            {
                Text = "ROUTALAB",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = corTexto,
                Location = new Point(20, 25),
                AutoSize = true
            };

            menu.Controls.Add(logo);

            Label subtitulo = new Label
            {
                Text = "GERENCIADOR DE ROTAS",
                Font = new Font("Segoe UI", 8),
                ForeColor = corSecundaria,
                Location = new Point(22, 65),
                AutoSize = true
            };

            menu.Controls.Add(subtitulo);

            CriarBotao(
                menu,
                "Gerar dados de exemplo",
                120,
                GerarDadosExemplo);

            CriarBotao(
                menu,
                "Gerar grafo aleatório",
                175,
                GerarGrafoAleatorio);

            CriarBotao(
                menu,
                "Cadastrar lugar",
                245,
                CadastrarLugar);

            CriarBotao(
                menu,
                "Cadastrar conexão",
                300,
                CadastrarConexao);

            CriarBotao(
                menu,
                "Remover lugar",
                355,
                RemoverLugar);

            CriarBotao(
                menu,
                "Listar lugares",
                410,
                ListarLugares);

            CriarBotao(
                menu,
                "Listar conexões",
                465,
                ListarConexoes);

            CriarBotao(
                menu,
                "Lista de adjacência",
                520,
                ExibirListaAdjacencia);

            CriarBotao(
                menu,
                "Matriz de adjacência",
                575,
                ExibirMatrizAdjacencia);

            CriarBotao(
                menu,
                "Comparar estruturas",
                630,
                CompararEstruturas);
        }

        private Panel CriarCard(
            Control pai,
            string titulo,
            string valor,
            int x,
            int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(170, 80),
                BackColor = corPainel
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Location = new Point(12, 9),
                AutoSize = true,
                ForeColor = corSecundaria,
                Font = new Font("Segoe UI", 8, FontStyle.Bold)
            };

            Label lblValor = new Label
            {
                Text = valor,
                Location = new Point(12, 30),
                AutoSize = true,
                ForeColor = corTexto,
                Font = new Font("Segoe UI", 22, FontStyle.Bold)
            };

            card.Controls.Add(lblTitulo);
            card.Controls.Add(lblValor);

            pai.Controls.Add(card);

            return card;
        }

        private void CriarBotao(
            Panel painel,
            string texto,
            int posicaoY,
            Action acao)
        {
            Button botao = new Button
            {
                Text = texto,
                Location = new Point(12, posicaoY),
                Size = new Size(210, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = corPainel,
                ForeColor = corTexto,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            botao.FlatAppearance.BorderSize = 0;

            botao.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(45, 65, 95);

            botao.Click += (s, e) => acao();

            painel.Controls.Add(botao);
        }

        private void CriarPainelBusca()
        {
            Label titulo = new Label
            {
                Text = "BUSCAR MENOR ROTA",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = corTexto,
                Location = new Point(18, 20),
                AutoSize = true
            };

            painelBusca.Controls.Add(titulo);

            AdicionarLabel(painelBusca, "Origem", 20, 85);

            comboOrigem = new ComboBox
            {
                Location = new Point(20, 110),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.Black
            };

            painelBusca.Controls.Add(comboOrigem);

            AdicionarLabel(painelBusca, "Destino", 20, 165);

            comboDestino = new ComboBox
            {
                Location = new Point(20, 190),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.Black
            };

            painelBusca.Controls.Add(comboDestino);

            Button btnBuscar = new Button
            {
                Text = "Encontrar menor rota",
                Location = new Point(20, 245),
                Size = new Size(250, 45),
                BackColor = corDestaque,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnBuscar.Click += (s, e) => BuscarMenorRota();

            painelBusca.Controls.Add(btnBuscar);

            lblResultado = new Label
            {
                Text = "Resultado da busca aparecerá aqui.",
                Location = new Point(20, 320),
                Size = new Size(250, 140),
                ForeColor = corSecundaria,
                AutoSize = false
            };

            painelBusca.Controls.Add(lblResultado);
        }

        private void AdicionarLabel(
            Control painel,
            string texto,
            int x,
            int y)
        {
            painel.Controls.Add(new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = corTexto
            });
        }

        // ==========================================
        // GERAÇÃO DE DADOS
        // ==========================================

        private void GerarDadosExemplo()
        {
            // LIMPA OS DADOS ANTERIORES
            _grafo.Lugares.Clear();
            _grafo.Conexoes.Clear();

            // CARREGA OS DADOS DE EXEMPLO
            _grafo.CarregarDadosExemplo();

            _ultimaRota = null;

            AtualizarInterface();

            lblStatus.Text =
                "Dados de exemplo carregados com sucesso.";
        }

        private void GerarGrafoAleatorio()
        {
            using Form dialogo = new Form
            {
                Text = "Gerar grafo aleatório",
                Size = new Size(350, 190),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = corPainel,
                ForeColor = corTexto
            };

            Label label = new Label
            {
                Text = "Quantidade de lugares:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            NumericUpDown quantidade = new NumericUpDown
            {
                Location = new Point(20, 50),
                Width = 280,
                Minimum = 2,
                Maximum = 100,
                Value = 10
            };

            Button confirmar = new Button
            {
                Text = "Gerar",
                Location = new Point(20, 95),
                Width = 130,
                DialogResult = DialogResult.OK
            };

            Button cancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(165, 95),
                Width = 130,
                DialogResult = DialogResult.Cancel
            };

            dialogo.Controls.Add(label);
            dialogo.Controls.Add(quantidade);
            dialogo.Controls.Add(confirmar);
            dialogo.Controls.Add(cancelar);

            dialogo.AcceptButton = confirmar;
            dialogo.CancelButton = cancelar;

            if (dialogo.ShowDialog(this) != DialogResult.OK)
                return;

            _grafo.GerarGrafoAleatorio((int)quantidade.Value);

            _ultimaRota = null;

            AtualizarInterface();

            lblStatus.Text =
                $"Grafo aleatório criado com {quantidade.Value} lugares.";
        }

        // ==========================================
        // CADASTRO E REMOÇÃO
        // ==========================================

        private void CadastrarLugar()
        {
            string? nome = SolicitarTexto(
                "Cadastrar lugar",
                "Nome do lugar:");

            if (string.IsNullOrWhiteSpace(nome))
                return;

            if (!_grafo.AdicionarLugar(nome))
            {
                MessageBox.Show(
                    "Não foi possível cadastrar o lugar. Verifique se o nome já existe.",
                    "RoutaLab",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            _ultimaRota = null;
            AtualizarInterface();

            lblStatus.Text = $"Lugar '{nome}' cadastrado.";
        }

        private void CadastrarConexao()
        {
            if (_grafo.Lugares.Count < 2)
            {
                MessageBox.Show("Cadastre pelo menos dois lugares.");
                return;
            }

            string? origem = SolicitarTexto(
                "Cadastrar conexão",
                "Nome do lugar de origem:");

            if (string.IsNullOrWhiteSpace(origem))
                return;

            string? destino = SolicitarTexto(
                "Cadastrar conexão",
                "Nome do lugar de destino:");

            if (string.IsNullOrWhiteSpace(destino))
                return;

            string? textoDistancia = SolicitarTexto(
                "Cadastrar conexão",
                "Distância:");

            if (!double.TryParse(
                textoDistancia,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out double distancia))
            {
                MessageBox.Show("Distância inválida.");
                return;
            }

            if (!_grafo.AdicionarConexaoPorNome(
                origem,
                destino,
                distancia))
            {
                MessageBox.Show(
                    "Não foi possível cadastrar a conexão. Confira os lugares, a distância e se a conexão já existe.");

                return;
            }

            _ultimaRota = null;
            AtualizarInterface();

            lblStatus.Text = "Conexão cadastrada.";
        }

        private void RemoverLugar()
        {
            if (_grafo.Lugares.Count == 0)
            {
                MessageBox.Show("Não existem lugares cadastrados.");
                return;
            }

            string? nome = SolicitarTexto(
                "Remover lugar",
                "Informe o nome do lugar:");

            if (string.IsNullOrWhiteSpace(nome))
                return;

            Lugar? lugar = _grafo.BuscarLugarPorNome(nome);

            if (lugar == null || !_grafo.RemoverLugar(lugar.Id))
            {
                MessageBox.Show("Lugar não encontrado.");
                return;
            }

            _ultimaRota = null;
            AtualizarInterface();

            lblStatus.Text = $"Lugar '{nome}' removido.";
        }

        private string? SolicitarTexto(
            string titulo,
            string mensagem)
        {
            using Form dialogo = new Form
            {
                Text = titulo,
                Size = new Size(380, 170),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = corPainel,
                ForeColor = corTexto
            };

            Label label = new Label
            {
                Text = mensagem,
                Location = new Point(15, 15),
                AutoSize = true
            };

            TextBox entrada = new TextBox
            {
                Location = new Point(15, 45),
                Width = 330
            };

            Button confirmar = new Button
            {
                Text = "Confirmar",
                Location = new Point(15, 85),
                Width = 150,
                DialogResult = DialogResult.OK
            };

            Button cancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(190, 85),
                Width = 150,
                DialogResult = DialogResult.Cancel
            };

            dialogo.Controls.Add(label);
            dialogo.Controls.Add(entrada);
            dialogo.Controls.Add(confirmar);
            dialogo.Controls.Add(cancelar);

            dialogo.AcceptButton = confirmar;
            dialogo.CancelButton = cancelar;

            return dialogo.ShowDialog(this) == DialogResult.OK
                ? entrada.Text
                : null;
        }

        // ==========================================
        // ATUALIZAÇÃO DA INTERFACE
        // ==========================================

        private void AtualizarInterface()
        {
            lblTotalLugares.Text = _grafo.Lugares.Count.ToString();
            lblTotalConexoes.Text = _grafo.Conexoes.Count.ToString();

            comboOrigem.DataSource = null;
            comboDestino.DataSource = null;

            var lugares = _grafo.Lugares
                .OrderBy(l => l.Id)
                .ToList();

            comboOrigem.DisplayMember = nameof(Lugar.Nome);
            comboOrigem.ValueMember = nameof(Lugar.Id);
            comboOrigem.DataSource = lugares.ToList();

            comboDestino.DisplayMember = nameof(Lugar.Nome);
            comboDestino.ValueMember = nameof(Lugar.Id);
            comboDestino.DataSource = lugares.ToList();

            if (lugares.Count > 1)
                comboDestino.SelectedIndex = 1;

            painelGrafo.Invalidate();
        }

        // ==========================================
        // BUSCA DE MENOR ROTA
        // ==========================================

        private void BuscarMenorRota()
        {
            if (comboOrigem.SelectedItem is not Lugar origem ||
                comboDestino.SelectedItem is not Lugar destino)
            {
                MessageBox.Show("Selecione a origem e o destino.");
                return;
            }

            _ultimaRota = _grafo.CalcularMenorRota(
                origem.Id,
                destino.Id);

            if (!_ultimaRota.EncontrouRota)
            {
                lblResultado.Text = _ultimaRota.Mensagem;
                lblResultado.ForeColor = Color.OrangeRed;
            }
            else
            {
                string caminho = string.Join(
                    Environment.NewLine + "↓" + Environment.NewLine,
                    _ultimaRota.Caminho.Select(l => l.Nome));

                lblResultado.Text =
                    "MENOR ROTA" +
                    Environment.NewLine +
                    Environment.NewLine +
                    caminho +
                    Environment.NewLine +
                    Environment.NewLine +
                    $"Distância total: {_ultimaRota.DistanciaTotal:N2}";

                lblResultado.ForeColor = corRota;
            }

            painelGrafo.Invalidate();
        }

        // ==========================================
        // DESENHO DO GRAFO
        // ==========================================

        private void DesenharGrafo(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (_grafo.Lugares.Count == 0)
            {
                using Font fonte = new Font("Segoe UI", 12);
                using Brush pincel = new SolidBrush(corSecundaria);

                string texto = "Nenhum dado carregado." +
                               Environment.NewLine +
                               "Clique em 'Gerar dados de exemplo'.";

                SizeF tamanho = g.MeasureString(texto, fonte);

                g.DrawString(
                    texto,
                    fonte,
                    pincel,
                    (painelGrafo.Width - tamanho.Width) / 2,
                    (painelGrafo.Height - tamanho.Height) / 2);

                return;
            }

            int total = _grafo.Lugares.Count;

            float centroX = painelGrafo.ClientSize.Width / 2f;

            float centroY =
                (painelGrafo.ClientSize.Height + 35) / 2f;

            float raio = Math.Max(
                40,
                Math.Min(
                    painelGrafo.ClientSize.Width - 100,
                    painelGrafo.ClientSize.Height - 100) * 0.38f);

            var posicoes = new Dictionary<int, PointF>();

            for (int i = 0; i < total; i++)
            {
                double angulo =
                    (2 * Math.PI * i / total) - Math.PI / 2;

                float x = centroX + (float)Math.Cos(angulo) * raio;
                float y = centroY + (float)Math.Sin(angulo) * raio;

                posicoes[_grafo.Lugares[i].Id] = new PointF(x, y);
            }

            HashSet<string> arestasRota = new();

            if (_ultimaRota?.EncontrouRota == true)
            {
                for (int i = 0; i < _ultimaRota.Caminho.Count - 1; i++)
                {
                    int a = _ultimaRota.Caminho[i].Id;
                    int b = _ultimaRota.Caminho[i + 1].Id;

                    arestasRota.Add(ChaveAresta(a, b));
                }
            }

            // DESENHAR CONEXÕES
            foreach (var conexao in _grafo.Conexoes)
            {
                if (!posicoes.ContainsKey(conexao.Origem) ||
                    !posicoes.ContainsKey(conexao.Destino))
                    continue;

                PointF p1 = posicoes[conexao.Origem];
                PointF p2 = posicoes[conexao.Destino];

                bool fazParteDaRota =
                    arestasRota.Contains(
                        ChaveAresta(conexao.Origem, conexao.Destino));

                using Pen caneta = new Pen(
                    fazParteDaRota ? corRota : Color.FromArgb(100, 130, 160),
                    fazParteDaRota ? 4 : 2);

                g.DrawLine(caneta, p1, p2);

                string peso = conexao.Distancia.ToString("N1");

                PointF meio = new PointF(
                    (p1.X + p2.X) / 2,
                    (p1.Y + p2.Y) / 2);

                using Font fontePeso = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold);

                using Brush fundoPeso = new SolidBrush(corPainel);
                using Brush pincelPeso = new SolidBrush(Color.White);

                SizeF tamanho = g.MeasureString(peso, fontePeso);

                RectangleF fundo = new RectangleF(
                    meio.X - tamanho.Width / 2 - 4,
                    meio.Y - tamanho.Height / 2 - 2,
                    tamanho.Width + 8,
                    tamanho.Height + 4);

                g.FillRectangle(fundoPeso, fundo);

                g.DrawString(
                    peso,
                    fontePeso,
                    pincelPeso,
                    meio.X - tamanho.Width / 2,
                    meio.Y - tamanho.Height / 2);
            }

            // DESENHAR LUGARES
            foreach (var lugar in _grafo.Lugares)
            {
                PointF posicao = posicoes[lugar.Id];

                bool fazParteDaRota =
                    _ultimaRota?.EncontrouRota == true &&
                    _ultimaRota.Caminho.Any(l => l.Id == lugar.Id);

                float tamanho = 48;

                RectangleF circulo = new RectangleF(
                    posicao.X - tamanho / 2,
                    posicao.Y - tamanho / 2,
                    tamanho,
                    tamanho);

                using Brush pincel = new SolidBrush(
                    fazParteDaRota
                        ? corRota
                        : corDestaque);

                using Pen contorno = new Pen(Color.White, 2);

                g.FillEllipse(pincel, circulo);
                g.DrawEllipse(contorno, circulo);

                using Font fonteId = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

                using Brush pincelTexto = new SolidBrush(Color.White);

                string id = lugar.Id.ToString();

                SizeF tamanhoTexto = g.MeasureString(id, fonteId);

                g.DrawString(
                    id,
                    fonteId,
                    pincelTexto,
                    posicao.X - tamanhoTexto.Width / 2,
                    posicao.Y - tamanhoTexto.Height / 2);

                using Font fonteNome = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold);

                SizeF tamanhoNome = g.MeasureString(
                    lugar.Nome,
                    fonteNome);

                g.DrawString(
                    lugar.Nome,
                    fonteNome,
                    pincelTexto,
                    posicao.X - tamanhoNome.Width / 2,
                    posicao.Y + 29);
            }
        }

        private string ChaveAresta(int origem, int destino)
        {
            if (!_grafo.Direcionado)
            {
                int menor = Math.Min(origem, destino);
                int maior = Math.Max(origem, destino);

                return $"{menor}-{maior}";
            }

            return $"{origem}-{destino}";
        }

        // ==========================================
        // CONSULTAS
        // ==========================================

        private void ListarLugares()
        {
            string texto = string.Join(
                Environment.NewLine,
                _grafo.Lugares.OrderBy(l => l.Id)
                    .Select(l => $"{l.Id} - {l.Nome}"));

            MessageBox.Show(
                string.IsNullOrEmpty(texto) ? "Nenhum lugar cadastrado." : texto,
                "Lugares cadastrados");
        }

        private void ListarConexoes()
        {
            string texto = string.Join(
                Environment.NewLine,
                _grafo.Conexoes.Select(c =>
                {
                    string origem = _grafo.BuscarLugar(c.Origem)?.Nome ?? "?";
                    string destino = _grafo.BuscarLugar(c.Destino)?.Nome ?? "?";

                    return $"{origem} -> {destino} | {c.Distancia:N2}";
                }));

            MessageBox.Show(
                string.IsNullOrEmpty(texto) ? "Nenhuma conexão cadastrada." : texto,
                "Conexões cadastradas");
        }

        private void ExibirListaAdjacencia()
        {
            var lista = _grafo.GerarListaAdjacencia();

            string texto = string.Join(
                Environment.NewLine,
                lista.Select(item =>
                {
                    string nome = _grafo.BuscarLugar(item.Key)?.Nome ?? "?";

                    string vizinhos = string.Join(
                        ", ",
                        item.Value.Select(v =>
                            $"{_grafo.BuscarLugar(v.Destino)?.Nome} ({v.Peso:N1})"));

                    return $"{nome}: {vizinhos}";
                }));

            MessageBox.Show(
                string.IsNullOrEmpty(texto) ? "Grafo vazio." : texto,
                "Lista de adjacência");
        }

        private void ExibirMatrizAdjacencia()
        {
            if (_grafo.Lugares.Count == 0)
            {
                MessageBox.Show("Grafo vazio.");
                return;
            }

            var matriz = _grafo.GerarMatrizAdjacencia();

            string texto = "       " +
                string.Join(" ", _grafo.Lugares.Select(l => $"{l.Id,6}")) +
                Environment.NewLine;

            for (int i = 0; i < _grafo.Lugares.Count; i++)
            {
                texto += $"{_grafo.Lugares[i].Id,6} ";

                for (int j = 0; j < _grafo.Lugares.Count; j++)
                    texto += $"{matriz[i, j],6:N1} ";

                texto += Environment.NewLine;
            }

            MessageBox.Show(
                texto,
                "Matriz de adjacência");
        }

        private void CompararEstruturas()
        {
            if (_grafo.Lugares.Count == 0)
            {
                MessageBox.Show("Gere os dados primeiro.");
                return;
            }

            var cronometro = System.Diagnostics.Stopwatch.StartNew();

            var lista = _grafo.GerarListaAdjacencia();

            cronometro.Stop();
            long tempoLista = cronometro.ElapsedTicks;

            cronometro.Restart();

            var matriz = _grafo.GerarMatrizAdjacencia();

            cronometro.Stop();
            long tempoMatriz = cronometro.ElapsedTicks;

            string resultado =
                "COMPARAÇÃO DE ESTRUTURAS" +
                Environment.NewLine +
                Environment.NewLine +
                $"Lugares: {_grafo.Lugares.Count}" +
                Environment.NewLine +
                $"Conexões: {_grafo.Conexoes.Count}" +
                Environment.NewLine +
                Environment.NewLine +
                "LISTA DE ADJACÊNCIA" +
                Environment.NewLine +
                $"Tempo: {tempoLista} ticks" +
                Environment.NewLine +
                "Complexidade espacial: O(V + E)" +
                Environment.NewLine +
                Environment.NewLine +
                "MATRIZ DE ADJACÊNCIA" +
                Environment.NewLine +
                $"Tempo: {tempoMatriz} ticks" +
                Environment.NewLine +
                $"Posições: {matriz.Length}" +
                Environment.NewLine +
                "Complexidade espacial: O(V²)" +
                Environment.NewLine +
                Environment.NewLine +
                $"Relações na lista: {lista.Sum(x => x.Value.Count)}";

            MessageBox.Show(resultado, "Comparação de estruturas");
        }
    }
}
