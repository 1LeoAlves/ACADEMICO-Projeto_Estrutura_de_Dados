
using ConsoleApp.Classes;
using ConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace ConsoleApp.Forms
{
    public class MainForm : Form
    {
        private readonly Grafo _grafo = new();
        private float _zoom = 1.0f;
        private const float ZoomMinimo = 0.4f;
        private const float ZoomMaximo = 3.0f;
        private float _deslocamentoX = 0;
        private float _deslocamentoY = 0;

        private bool _arrastando = false;
        private Point _ultimaPosicaoMouse;
        private readonly Color corFundo = Color.FromArgb(18, 24, 38);
        private readonly Color corPainel = Color.FromArgb(27, 36, 54);
        private readonly Color corDestaque = Color.FromArgb(45, 130, 230);
        private readonly Color corTexto = Color.White;
        private readonly Color corSecundaria = Color.Silver;
        private readonly Color corRota = Color.FromArgb(40, 220, 150);

        //NÃO FUNCIONA NA FACULDADE
        private static readonly HttpClient _httpClient = CriarHttpClient();
        private static HttpClient CriarHttpClient()
        {
            var cliente = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(20)
            };

            cliente.DefaultRequestHeaders.UserAgent.ParseAdd("RoutaLab/1.0");
            return cliente;
        }
        //

        private sealed record CidadeMock(string Nome, double Latitude, double Longitude);
        private sealed record LugarComCidade(Lugar Lugar, CidadeMock Cidade);

        private sealed record ConexaoMock(string Origem, string Destino, double DistanciaFallback);

        private static readonly CidadeMock[] CidadesMock =
        {
    new("Lauro de Freitas", -12.8978, -38.3210),
    new("Salvador", -12.9777, -38.5016),
    new("Camaçari", -12.6975, -38.3242),
    new("Simões Filho", -12.7844, -38.4039),
    new("Dias d'Ávila", -12.6127, -38.2967),
    new("Feira de Santana", -12.2664, -38.9663),
    new("Alagoinhas", -12.1356, -38.4192),
    new("Aracaju", -10.9472, -37.0731),
    new("Maceió", -9.6498, -35.7089),
    new("Recife", -8.0476, -34.8770),
    new("João Pessoa", -7.1195, -34.8450),
    new("Natal", -5.7793, -35.2009),
    new("Fortaleza", -3.7319, -38.5267),
    new("Brasília", -15.7939, -47.8828),
    new("Belo Horizonte", -19.9167, -43.9345),
    new("Rio de Janeiro", -22.9068, -43.1729),
    new("São Paulo", -23.5505, -46.6333),
    new("Curitiba", -25.4284, -49.2733),
    new("Lisboa", 38.7223, -9.1393),
    new("Porto", 41.1579, -8.6291),
    new("Madri", 40.4168, -3.7038),
    new("Barcelona", 41.3874, 2.1686),
    new("Paris", 48.8566, 2.3522),
    new("Bruxelas", 50.8503, 4.3517)
};

        private static readonly ConexaoMock[] ConexoesMock =
        {
            new("Lauro de Freitas", "Salvador", 25),
            new("Lauro de Freitas", "Camaçari", 30),
            new("Salvador", "Simões Filho", 25),
            new("Simões Filho", "Camaçari", 20),
            new("Camaçari", "Dias d'Ávila", 18),
            new("Camaçari", "Feira de Santana", 85),
            new("Feira de Santana", "Alagoinhas", 105),
            new("Alagoinhas", "Aracaju", 170),
            new("Aracaju", "Maceió", 280),
            new("Maceió", "Recife", 260),
            new("Recife", "João Pessoa", 120),
            new("João Pessoa", "Natal", 185),
            new("Natal", "Fortaleza", 530),
            new("Fortaleza", "Brasília", 2200),
            new("Brasília", "Belo Horizonte", 740),
            new("Belo Horizonte", "Rio de Janeiro", 440),
            new("Rio de Janeiro", "São Paulo", 430),
            new("São Paulo", "Curitiba", 410),
            new("Lisboa", "Porto", 315),
            new("Porto", "Madri", 560),
            new("Madri", "Barcelona", 620),
            new("Barcelona", "Paris", 1035),
            new("Paris", "Bruxelas", 315),
            new("Salvador", "Camaçari", 55),
            new("Lauro de Freitas", "Simões Filho", 35),
            new("Simões Filho", "Feira de Santana", 95),
            new("Dias d'Ávila", "Feira de Santana", 75),
            new("Feira de Santana", "Aracaju", 250),
            new("Salvador", "Feira de Santana", 115),
        };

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

        private void Mainform_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                _zoom *= 1.1f;
            else
                _zoom /= 1.1f;

            _zoom = Math.Clamp(_zoom, ZoomMinimo, ZoomMaximo);

            painelGrafo.Invalidate();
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

        private void PainelGrafo_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _arrastando = true;
            _ultimaPosicaoMouse = e.Location;

            painelGrafo.Cursor = Cursors.SizeAll;
        }

        private void PainelGrafo_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_arrastando)
                return;

            int deslocamentoX = e.X - _ultimaPosicaoMouse.X;
            int deslocamentoY = e.Y - _ultimaPosicaoMouse.Y;

            _deslocamentoX += deslocamentoX;
            _deslocamentoY += deslocamentoY;

            _ultimaPosicaoMouse = e.Location;

            painelGrafo.Invalidate();
        }

        private void PainelGrafo_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _arrastando = false;
            painelGrafo.Cursor = Cursors.Hand;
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
            // PAINEL DO GRAFO
            painelGrafo = new Panel
            {
                BackColor = corPainel,
                BorderStyle = BorderStyle.FixedSingle,
                TabStop = true,
                Cursor = Cursors.Hand
            };

            painelGrafo.Paint += DesenharGrafo;

            // Zoom
            painelGrafo.MouseEnter += (s, e) => painelGrafo.Focus();
            painelGrafo.MouseWheel += Mainform_MouseWheel;

            // Movimentação com o mouse
            painelGrafo.MouseDown += PainelGrafo_MouseDown;
            painelGrafo.MouseMove += PainelGrafo_MouseMove;
            painelGrafo.MouseUp += PainelGrafo_MouseUp;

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

            CriarBotao(menu, "Lista de adjacência", 575, ExibirListaAdjacencia);
            CriarBotao(menu, "Matriz de adjacência", 630, ExibirMatrizAdjacencia);
            CriarBotao(menu, "Comparar estruturas", 685, CompararEstruturas);
            CriarBotao(menu, "Representações gráficas", 520, ExibirRepresentacoesGraficas);
        }

        private void ExibirRepresentacoesGraficas()
        {
            if (_grafo.Lugares.Count == 0)
            {
                MessageBox.Show("Cadastre lugares ou gere os dados de exemplo primeiro.");
                return;
            }

            using var tela = new RepresentacoesForm(_grafo);
            tela.ShowDialog(this);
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
            _grafo.Lugares.Clear();
            _grafo.Conexoes.Clear();

            // 1. Carrega todas as localidades
            foreach (var cidade in CidadesMock)
            {
                _grafo.AdicionarLugar(cidade.Nome);
            }

            // 2. Carrega todas as conexões e distâncias
            foreach (var conexao in ConexoesMock)
            {
                bool adicionou = _grafo.AdicionarConexaoPorNome(
                    conexao.Origem,
                    conexao.Destino,
                    conexao.DistanciaFallback
                );

                if (!adicionou)
                {
                    MessageBox.Show(
                        $"Falha ao carregar conexão: {conexao.Origem} -> {conexao.Destino}"
                    );
                    return;
                }
            }

            // 3. Limpa a rota anterior
            _ultimaRota = null;
            lblResultado.Text = "Resultado da busca aparecerá aqui.";
            lblResultado.ForeColor = corSecundaria;

            // 4. Atualiza a interface
            AtualizarInterface();

            lblStatus.Text =
                $"Mock local carregado: {_grafo.Lugares.Count} localidades e {_grafo.Conexoes.Count} conexões.";

            MessageBox.Show(
                $"Mock carregado com sucesso!\n\n" +
                $"Localidades: {_grafo.Lugares.Count}\n" +
                $"Conexões: {_grafo.Conexoes.Count}\n" +
                $"Origem dos dados: memória local",
                "RoutaLab",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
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

            float largura = painelGrafo.ClientSize.Width;
            float altura = painelGrafo.ClientSize.Height;

            // Centralização + deslocamento + zoom
            g.TranslateTransform(
                largura / 2 + _deslocamentoX,
                altura / 2 + _deslocamentoY);

            g.ScaleTransform(_zoom, _zoom);

            g.TranslateTransform(
                -largura / 2,
                -altura / 2);

            if (_grafo.Lugares.Count == 0)
            {
                using Font fonte = new Font("Segoe UI", 12);
                using Brush pincel = new SolidBrush(corSecundaria);
                g.DrawString("Nenhum dado carregado.", fonte, pincel, 30, 80);
                return;
            }

            // Verifica se todos os lugares possuem coordenadas geográficas
            var cidadesConhecidas = _grafo.Lugares
                .Select(l => new
                {
                    Lugar = l,
                    Cidade = CidadesMock.FirstOrDefault(c => c.Nome == l.Nome)
                })
                .ToList();

            bool possuiCoordenadas = cidadesConhecidas.All(x => x.Cidade != null);

            var posicoes = new Dictionary<int, PointF>();

            if (possuiCoordenadas)
            {
                // Divide a visualização em duas regiões
                float margem = 18;
                float espacamento = 12;
                float larguraDisponivel = largura - (margem * 2) - espacamento;
                float larguraBrasil = larguraDisponivel * 0.65f;
                float larguraEuropa = larguraDisponivel - larguraBrasil;

                RectangleF areaBrasil = new RectangleF(
                    margem, 65, larguraBrasil, altura - 85);

                RectangleF areaEuropa = new RectangleF(
                    margem + larguraBrasil + espacamento,
                    65,
                    larguraEuropa,
                    altura - 85);

                DesenharTituloRegiao(g, "BRASIL", areaBrasil);
                DesenharTituloRegiao(g, "EUROPA", areaEuropa);

                var cidadesBrasil = cidadesConhecidas
                    .Where(x => x.Cidade!.Longitude < 0)
                    .Select(x => new LugarComCidade(x.Lugar, x.Cidade!))
                    .ToList();


                var cidadesEuropa = cidadesConhecidas
                    .Where(x => x.Cidade!.Longitude >= 0)
                    .Select(x => new LugarComCidade(x.Lugar, x.Cidade!))
                    .ToList();

                CalcularPosicoesGeograficas(cidadesBrasil, areaBrasil, posicoes);
                CalcularPosicoesGeograficas(cidadesEuropa, areaEuropa, posicoes);
            }
            else
            {
                // Grafos aleatórios ou lugares sem coordenadas usam layout circular
                float centroX = largura / 2;
                float centroY = (altura + 45) / 2;
                float raio = Math.Max(40, Math.Min(largura, altura) * 0.35f);

                for (int i = 0; i < _grafo.Lugares.Count; i++)
                {
                    double angulo = (2 * Math.PI * i / _grafo.Lugares.Count) - Math.PI / 2;

                    float x = centroX + (float)Math.Cos(angulo) * raio;
                    float y = centroY + (float)Math.Sin(angulo) * raio;

                    posicoes[_grafo.Lugares[i].Id] = new PointF(x, y);
                }
            }

            // Identifica as conexões que fazem parte da menor rota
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

            // Desenha as conexões
            foreach (var conexao in _grafo.Conexoes)
            {
                if (!posicoes.ContainsKey(conexao.Origem) ||
                    !posicoes.ContainsKey(conexao.Destino))
                    continue;

                PointF p1 = posicoes[conexao.Origem];
                PointF p2 = posicoes[conexao.Destino];

                bool fazParteDaRota = arestasRota.Contains(
                    ChaveAresta(conexao.Origem, conexao.Destino));

                using Pen caneta = new Pen(
                    fazParteDaRota ? corRota : Color.FromArgb(100, 130, 160),
                    fazParteDaRota ? 4 : 2);

                g.DrawLine(caneta, p1, p2);

                string peso = conexao.Distancia.ToString("N1");

                PointF meio = new PointF(
                    (p1.X + p2.X) / 2,
                    (p1.Y + p2.Y) / 2);

                using Font fontePeso = new Font("Segoe UI", 7, FontStyle.Bold);
                SizeF tamanho = g.MeasureString(peso, fontePeso);

                RectangleF fundo = new RectangleF(
                    meio.X - tamanho.Width / 2 - 3,
                    meio.Y - tamanho.Height / 2 - 2,
                    tamanho.Width + 6,
                    tamanho.Height + 4);

                using Brush pincelFundo = new SolidBrush(corPainel);
                using Brush pincelTexto = new SolidBrush(Color.White);

                g.FillRectangle(pincelFundo, fundo);
                g.DrawString(peso, fontePeso, pincelTexto,
                    meio.X - tamanho.Width / 2,
                    meio.Y - tamanho.Height / 2);
            }

            // Desenha os lugares
            foreach (var lugar in _grafo.Lugares)
            {
                if (!posicoes.TryGetValue(lugar.Id, out PointF posicao))
                    continue;

                bool fazParteDaRota =
                    _ultimaRota?.EncontrouRota == true &&
                    _ultimaRota.Caminho.Any(l => l.Id == lugar.Id);

                float tamanho = 32;

                RectangleF circulo = new RectangleF(
                    posicao.X - tamanho / 2,
                    posicao.Y - tamanho / 2,
                    tamanho,
                    tamanho);

                using Brush pincel = new SolidBrush(
                    fazParteDaRota ? corRota : corDestaque);

                using Pen contorno = new Pen(Color.White, 1.5f);

                g.FillEllipse(pincel, circulo);
                g.DrawEllipse(contorno, circulo);

                using Font fonteId = new Font("Segoe UI", 9, FontStyle.Bold);
                using Brush pincelTexto = new SolidBrush(Color.White);

                string id = lugar.Id.ToString();
                SizeF tamanhoId = g.MeasureString(id, fonteId);

                g.DrawString(id, fonteId, pincelTexto,
                    posicao.X - tamanhoId.Width / 2,
                    posicao.Y - tamanhoId.Height / 2);

                // Alterna a posição dos nomes para reduzir sobreposição
                int indice = _grafo.Lugares.IndexOf(lugar);
                float deslocamentoY = indice % 2 == 0 ? 20 : -30;

                using Font fonteNome = new Font("Segoe UI", 7, FontStyle.Bold);

                SizeF tamanhoNome = g.MeasureString(lugar.Nome, fonteNome);

                RectangleF areaNome = new RectangleF(
                    posicao.X - tamanhoNome.Width / 2 - 3,
                    posicao.Y + deslocamentoY,
                    tamanhoNome.Width + 6,
                    tamanhoNome.Height + 3);

                using Brush fundoNome = new SolidBrush(corPainel);
                g.FillRectangle(fundoNome, areaNome);

                g.DrawString(lugar.Nome, fonteNome, pincelTexto,
                    areaNome.X + 3, areaNome.Y + 1);
            }
        }

        private void DesenharTituloRegiao(Graphics g, string titulo, RectangleF area)
        {
            using Font fonte = new Font("Segoe UI", 10, FontStyle.Bold);
            using Brush pincel = new SolidBrush(corSecundaria);

            g.DrawString(titulo, fonte, pincel, area.X + 5, 38);

            using Pen contorno = new Pen(Color.FromArgb(65, 85, 115), 1);
            g.DrawRectangle(contorno, area.X, area.Y,
                area.Width, area.Height);
        }


        private void CalcularPosicoesGeograficas(
            IEnumerable<LugarComCidade> cidades,
            RectangleF area,
            Dictionary<int, PointF> posicoes)
        {
            var lista = cidades.ToList();
            if (lista.Count == 0) return;

            double latitudeMedia = lista.Average(x => x.Cidade.Latitude);
            double fatorLongitude = Math.Cos(latitudeMedia * Math.PI / 180);

            var coordenadas = lista.Select(x => new
            {
                x.Lugar,
                Longitude = x.Cidade.Longitude * fatorLongitude,
                Latitude = x.Cidade.Latitude
            }).ToList();

            double minX = coordenadas.Min(x => x.Longitude);
            double maxX = coordenadas.Max(x => x.Longitude);
            double minY = coordenadas.Min(x => x.Latitude);
            double maxY = coordenadas.Max(x => x.Latitude);

            double larguraGeo = Math.Max(0.01, maxX - minX);
            double alturaGeo = Math.Max(0.01, maxY - minY);

            float margem = 30;
            double escalaX = Math.Max(1, area.Width - margem * 2) / larguraGeo;
            double escalaY = Math.Max(1, area.Height - margem * 2) / alturaGeo;
            double escala = Math.Min(escalaX, escalaY);

            double centroGeoX = (minX + maxX) / 2;
            double centroGeoY = (minY + maxY) / 2;

            foreach (var cidade in coordenadas)
            {
                float x = area.X + area.Width / 2f +
                    (float)((cidade.Longitude - centroGeoX) * escala);

                float y = area.Y + area.Height / 2f -
                    (float)((cidade.Latitude - centroGeoY) * escala);

                posicoes[cidade.Lugar.Id] = new PointF(x, y);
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

            const int repeticoes = 100;

            // ==========================================
            // PREPARAÇÃO
            // ==========================================

            int vertices = _grafo.Lugares.Count;
            int arestas = _grafo.Conexoes.Count;

            // Usa uma conexão existente como referência
            Conexao? conexaoTeste = _grafo.Conexoes.FirstOrDefault();

            // ==========================================
            // 1. LISTA DE ARESTAS
            // ==========================================

            // Aquecimento
            for (int i = 0; i < 5; i++)
            {
                var aquecimento = _grafo.Conexoes.ToList();
                GC.KeepAlive(aquecimento);
            }

            var cronometro = System.Diagnostics.Stopwatch.StartNew();

            List<Conexao> listaArestas = new();

            for (int i = 0; i < repeticoes; i++)
            {
                listaArestas = _grafo.Conexoes.ToList();
            }

            cronometro.Stop();

            double tempoConstrucaoArestas =
                cronometro.Elapsed.TotalMilliseconds / repeticoes;

            // ==========================================
            // 2. LISTA DE ADJACÊNCIA
            // ==========================================

            for (int i = 0; i < 5; i++)
            {
                var aquecimento = _grafo.GerarListaAdjacencia();
                GC.KeepAlive(aquecimento);
            }

            cronometro.Restart();

            Dictionary<int, List<(int Destino, double Peso)>> listaAdjacencia = new();

            for (int i = 0; i < repeticoes; i++)
            {
                listaAdjacencia = _grafo.GerarListaAdjacencia();
            }

            cronometro.Stop();

            double tempoConstrucaoLista =
                cronometro.Elapsed.TotalMilliseconds / repeticoes;

            // ==========================================
            // 3. MATRIZ DE ADJACÊNCIA
            // ==========================================

            for (int i = 0; i < 5; i++)
            {
                var aquecimento = _grafo.GerarMatrizAdjacencia();
                GC.KeepAlive(aquecimento);
            }

            cronometro.Restart();

            double[,] matriz = new double[vertices, vertices];

            for (int i = 0; i < repeticoes; i++)
            {
                matriz = _grafo.GerarMatrizAdjacencia();
            }

            cronometro.Stop();

            double tempoConstrucaoMatriz =
                cronometro.Elapsed.TotalMilliseconds / repeticoes;

            // ==========================================
            // CONSULTA DE CONEXÃO
            // ==========================================

            double tempoBuscaArestas = 0;
            double tempoBuscaLista = 0;
            double tempoBuscaMatriz = 0;

            if (conexaoTeste != null)
            {
                int origem = conexaoTeste.Origem;
                int destino = conexaoTeste.Destino;

                int indiceOrigem = _grafo.Lugares.FindIndex(
                    l => l.Id == origem);

                int indiceDestino = _grafo.Lugares.FindIndex(
                    l => l.Id == destino);

                const int consultas = 10000;

                // Lista de arestas
                cronometro.Restart();

                for (int i = 0; i < consultas; i++)
                {
                    bool existe = listaArestas.Any(c =>
                        (c.Origem == origem && c.Destino == destino) ||
                        (!_grafo.Direcionado &&
                         c.Origem == destino && c.Destino == origem));

                    GC.KeepAlive(existe);
                }

                cronometro.Stop();

                tempoBuscaArestas = cronometro.Elapsed.TotalMilliseconds;

                // Lista de adjacência
                cronometro.Restart();

                for (int i = 0; i < consultas; i++)
                {
                    bool existe = listaAdjacencia[origem].Any(
                        v => v.Destino == destino);

                    GC.KeepAlive(existe);
                }

                cronometro.Stop();

                tempoBuscaLista = cronometro.Elapsed.TotalMilliseconds;

                // Matriz de adjacência
                cronometro.Restart();

                for (int i = 0; i < consultas; i++)
                {
                    bool existe = matriz[indiceOrigem, indiceDestino] != 0;

                    GC.KeepAlive(existe);
                }

                cronometro.Stop();

                tempoBuscaMatriz = cronometro.Elapsed.TotalMilliseconds;
            }

            // ==========================================
            // RESULTADO
            // ==========================================

            string resultado =
                "COMPARAÇÃO DE ESTRUTURAS DE DADOS" +
                Environment.NewLine +
                "========================================" +
                Environment.NewLine +
                Environment.NewLine +

                $"VÉRTICES: {vertices}" +
                Environment.NewLine +
                $"ARESTAS: {arestas}" +
                Environment.NewLine +
                Environment.NewLine +

                "1. LISTA DE ARESTAS" +
                Environment.NewLine +
                $"Elementos: {listaArestas.Count}" +
                Environment.NewLine +
                "Espaço: O(E)" +
                Environment.NewLine +
                $"Construção média: {tempoConstrucaoArestas:F6} ms" +
                Environment.NewLine +
                $"Busca de conexão: {tempoBuscaArestas:F4} ms" +
                Environment.NewLine +
                Environment.NewLine +

                "2. LISTA DE ADJACÊNCIA" +
                Environment.NewLine +
                $"Vértices: {listaAdjacencia.Count}" +
                Environment.NewLine +
                $"Relações: {listaAdjacencia.Sum(x => x.Value.Count)}" +
                Environment.NewLine +
                "Espaço: O(V + E)" +
                Environment.NewLine +
                $"Construção média: {tempoConstrucaoLista:F6} ms" +
                Environment.NewLine +
                $"Busca de conexão: {tempoBuscaLista:F4} ms" +
                Environment.NewLine +
                Environment.NewLine +

                "3. MATRIZ DE ADJACÊNCIA" +
                Environment.NewLine +
                $"Posições: {matriz.Length}" +
                Environment.NewLine +
                "Espaço: O(V²)" +
                Environment.NewLine +
                $"Construção média: {tempoConstrucaoMatriz:F6} ms" +
                Environment.NewLine +
                $"Busca de conexão: {tempoBuscaMatriz:F4} ms" +
                Environment.NewLine +
                Environment.NewLine +

                "METODOLOGIA" +
                Environment.NewLine +
                $"Construção: média de {repeticoes} execuções." +
                Environment.NewLine +
                "Busca: 10.000 consultas da mesma conexão." +
                Environment.NewLine +
                "Tempos apresentados em milissegundos.";

            MessageBox.Show(
                resultado,
                "RoutaLab - Comparação de estruturas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }


        //NÃO FUNCIONA NA FACULDADE
        private async Task<double> ObterDistanciaRodoviariaAsync(CidadeMock origem, CidadeMock destino)
        {
            string coordenadas =
                $"{origem.Longitude.ToString(CultureInfo.InvariantCulture)}," +
                $"{origem.Latitude.ToString(CultureInfo.InvariantCulture)};" +
                $"{destino.Longitude.ToString(CultureInfo.InvariantCulture)}," +
                $"{destino.Latitude.ToString(CultureInfo.InvariantCulture)}";

            string url =
                $"https://router.project-osrm.org/route/v1/driving/{coordenadas}?overview=false";

            using var resposta = await _httpClient.GetAsync(url);
            resposta.EnsureSuccessStatusCode();

            string conteudo = await resposta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(conteudo);
            var raiz = documento.RootElement;

            string? codigo = raiz.TryGetProperty("code", out var elementoCodigo)
                ? elementoCodigo.GetString()
                : null;

            if (codigo != "Ok")
                throw new Exception($"OSRM retornou: {codigo ?? "resposta inválida"}");

            if (!raiz.TryGetProperty("routes", out var rotas) ||
                rotas.GetArrayLength() == 0)
                throw new Exception("Nenhuma rota encontrada.");

            double metros = rotas[0]
                .GetProperty("distance")
                .GetDouble();

            return metros / 1000.0;
        }

    }

}
