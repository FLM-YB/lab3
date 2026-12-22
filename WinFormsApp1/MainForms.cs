#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        private TabControl tabControl;

        private static readonly Color BG = Color.FromArgb(18, 18, 18);
        private static readonly Color SURFACE = Color.FromArgb(30, 30, 30);
        private static readonly Color PRIMARY = Color.FromArgb(187, 134, 252);
        private static readonly Color SECONDARY = Color.FromArgb(3, 218, 198);
        private static readonly Color DANGER = Color.FromArgb(207, 102, 121);
        private static readonly Color TEXT_MAIN = Color.FromArgb(240, 240, 240);
        private static readonly Color TEXT_MUTED = Color.FromArgb(150, 150, 150);

        private OrderStrategy _orderStrategy = new OrderStrategy();
        private OrderObserver _observerOrder = new OrderObserver();
        private LiftControl _liftControl = new LiftControl();
        private List<Product> _catalog;
        private ICatalogIterator _currentIterator;
        private OrderStateContext _orderState = new OrderStateContext();
        private ShoppingCart _cart = new ShoppingCart();
        private Caretaker _caretaker = new Caretaker();
        private BoxElement _rootBox = new BoxElement();
        private OrderMediator _mediator;

        private string _cardNumber = "**** **** **** 1234";
        private Color _cardColor = PRIMARY;

        public MainForm()
        {
            BuildModernUI();
        }

        private void BuildModernUI()
        {
            this.Text = "✦ Lab 3: Behavioral Patterns (Ultimate Edition) ✦";
            this.Size = new Size(1350, 950);
            this.BackColor = BG;
            this.ForeColor = TEXT_MAIN;
            this.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            tabControl = new DarkTabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 12),
                Padding = new Point(25, 15),
                DrawMode = TabDrawMode.OwnerDrawFixed,
                ItemSize = new Size(130, 50)
            };

            tabControl.TabPages.Add(TabStrategy());
            tabControl.TabPages.Add(TabObserver());
            tabControl.TabPages.Add(TabCommand());
            tabControl.TabPages.Add(TabTemplate());
            tabControl.TabPages.Add(TabIterator());
            tabControl.TabPages.Add(TabState());
            tabControl.TabPages.Add(TabMemento());
            tabControl.TabPages.Add(TabVisitor());
            tabControl.TabPages.Add(TabMediator());
            tabControl.TabPages.Add(TabChain());

            this.Controls.Add(tabControl);
        }

        // --- Стилизованные элементы ---
        private Button CreateBtn(string text, EventHandler onClick, Color? bgColor = null)
        {
            var btn = new RoundButton
            {
                Text = text,
                BackColor = bgColor ?? PRIMARY,
                ForeColor = Color.Black,
                Size = new Size(300, 50),
                Margin = new Padding(0, 0, 0, 20),
                Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold)
            };
            btn.Click += onClick;
            return btn;
        }

        private ComboBox CreateCombo(string[] items, EventHandler onChanged = null)
        {
            var cmb = new ComboBox
            {
                Location = new Point(0, 20),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12),
                BackColor = SURFACE,
                ForeColor = TEXT_MAIN,
                FlatStyle = FlatStyle.Flat
            };
            cmb.Items.AddRange(items);
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            if (onChanged != null) cmb.SelectedIndexChanged += onChanged;
            return cmb;
        }

        private TabPage BaseTab(string title) => new TabPage { Text = title, BackColor = BG, Padding = new Padding(20) };
        private Panel SidePanel() => new Panel { Dock = DockStyle.Left, Width = 340, BackColor = BG, Padding = new Padding(0, 20, 0, 0) };

        // ================= 1. STRATEGY =================
        private TabPage TabStrategy()
        {
            var tab = BaseTab("1. Strategy");
            var side = SidePanel();
            var visualPanel = new Panel { Dock = DockStyle.Fill, BackColor = SURFACE, Padding = new Padding(30) };

            var cardPanel = new Panel { Size = new Size(450, 280), Location = new Point(50, 50), BackColor = Color.FromArgb(50, 50, 50) };
            cardPanel.Paint += (s, e) => DrawCreditCard(e.Graphics, cardPanel.ClientRectangle, _cardNumber, _cardColor);

            var lblResult = new Label { Text = "Ожидание оплаты...", ForeColor = TEXT_MUTED, Font = new Font("Segoe UI", 18, FontStyle.Bold), Location = new Point(50, 380), AutoSize = true };

            // ИСПРАВЛЕНИЕ: Создаем cmb, а только потом подписываемся на событие
            var cmb = CreateCombo(new[] { "Кредитная карта", "PayPal", "Наличные", "Сбербанк", "Криптовалюта" });
            cmb.SelectedIndexChanged += (s, e) => {
                _cardNumber = cmb.SelectedIndex switch
                {
                    0 => "**** **** **** 1234",
                    1 => "PAYPAL@SYSTEM",
                    2 => "CASH PAYMENT",
                    3 => "SBERBANK API",
                    _ => "BTC: 1A2b3C4d5E"
                };
                _cardColor = cmb.SelectedIndex == 4 ? Color.Orange : PRIMARY;
                cardPanel.Invalidate();
            };

            var btn = CreateBtn("💳 Оплатить 5000₽", async (s, e) => {
                var b = s as Button; if (b != null) b.Enabled = false;
                try
                {
                    switch (cmb.SelectedIndex)
                    {
                        case 0: _orderStrategy.SetPaymentStrategy(new CreditCardPayment()); break;
                        case 1: _orderStrategy.SetPaymentStrategy(new PayPalPayment()); break;
                        case 2: _orderStrategy.SetPaymentStrategy(new CashPayment()); break;
                        case 3: _orderStrategy.SetPaymentStrategy(new SberbankPayment()); break;
                        case 4: _orderStrategy.SetPaymentStrategy(new CryptoPayment()); break;
                    }
                    lblResult.Text = _orderStrategy.ProcessOrder(5000);
                    lblResult.ForeColor = SECONDARY;

                    for (int i = 0; i < 3; i++)
                    {
                        cardPanel.BackColor = SECONDARY;
                        await Task.Delay(150);
                        cardPanel.BackColor = Color.FromArgb(50, 50, 50);
                        await Task.Delay(150);
                    }
                }
                finally { if (b != null) b.Enabled = true; }
            });
            btn.Location = new Point(0, 80);

            side.Controls.AddRange(new Control[] { cmb, btn });
            visualPanel.Controls.AddRange(new Control[] { cardPanel, lblResult });
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        private void DrawCreditCard(Graphics g, Rectangle rect, string number, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new LinearGradientBrush(rect, color, Color.FromArgb(60, 60, 60), 45f))
            using (var path = GetRoundedRect(rect, 25))
                g.FillPath(brush, path);

            using (var font = new Font("Consolas", 20, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.White))
                g.DrawString(number, font, brush, 30, rect.Height / 2 - 10);
        }

        // ================= 2. OBSERVER =================
        private TabPage TabObserver()
        {
            var tab = BaseTab("2. Observer");
            var side = SidePanel();
            var visualPanel = new GraphCanvas { Dock = DockStyle.Fill };

            var obs1 = new GraphNode("👤 Клиент", 150, 100);
            var obs2 = new GraphNode("👔 Менеджер", 150, 250);
            var obs3 = new GraphNode("📊 Аналитика", 150, 400);
            var order = new GraphNode("📦 Заказ", 550, 250);

            visualPanel.Nodes.AddRange(new[] { obs1, obs2, obs3, order });
            visualPanel.Controls.AddRange(new Control[] { obs1, obs2, obs3, order });
            visualPanel.Edges.Add((order, obs1)); visualPanel.Edges.Add((order, obs2)); visualPanel.Edges.Add((order, obs3));

            _observerOrder.AddObserver(new ClientNotification("Иван"));
            _observerOrder.AddObserver(new ManagerNotification());
            _observerOrder.AddObserver(new AnalyticsSystem());

            var cmb = CreateCombo(new[] { "Оформлен", "В обработке", "Отправлен", "Доставлен" });

            var btn = CreateBtn("Сменить статус заказа", async (s, e) => {
                var b = s as Button; if (b != null) b.Enabled = false;
                try
                {
                    string status = cmb.SelectedItem.ToString();
                    _observerOrder.SetStatus(status, (msg) => { });
                    visualPanel.StartPulse(order);
                    await Task.Delay(800);
                    await Task.WhenAll(obs1.FlashAsync(), obs2.FlashAsync(), obs3.FlashAsync());
                }
                finally { if (b != null) b.Enabled = true; }
            });
            btn.Location = new Point(0, 80);

            side.Controls.AddRange(new Control[] { cmb, btn });
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        // ================= 3. COMMAND (Лифт) =================
        private TabPage TabCommand()
        {
            var tab = BaseTab("3. Command");
            var side = SidePanel();
            var visualPanel = new LiftCanvas { Dock = DockStyle.Fill };
            var stackList = new ListBox { Location = new Point(0, 330), Width = 300, Height = 350, BackColor = SURFACE, ForeColor = Color.Orange, Font = new Font("Consolas", 14), BorderStyle = BorderStyle.None, Padding = new Padding(10) };

            Action updateUI = () => {
                stackList.Items.Clear(); stackList.Items.Add("История команд:");
                foreach (var cmd in _liftControl.GetHistory()) stackList.Items.Add("⬇ " + cmd);
            };

            var btnUp = CreateBtn("⬆ Вверх", async (s, e) => { var b = s as Button; if (b != null) b.Enabled = false; try { _liftControl.ExecuteCommand(new MoveUpCommand(_liftControl.Lift)); visualPanel.AnimateLift(_liftControl.Lift.CurrentFloor, _liftControl.Lift.IsDoorOpen); updateUI(); await Task.Delay(300); } finally { if (b != null) b.Enabled = true; } });
            var btnDown = CreateBtn("⬇ Вниз", async (s, e) => { var b = s as Button; if (b != null) b.Enabled = false; try { _liftControl.ExecuteCommand(new MoveDownCommand(_liftControl.Lift)); visualPanel.AnimateLift(_liftControl.Lift.CurrentFloor, _liftControl.Lift.IsDoorOpen); updateUI(); await Task.Delay(300); } finally { if (b != null) b.Enabled = true; } });
            var btnOpen = CreateBtn("🔓 Открыть", async (s, e) => { var b = s as Button; if (b != null) b.Enabled = false; try { _liftControl.ExecuteCommand(new OpenDoorCommand(_liftControl.Lift)); visualPanel.AnimateLift(_liftControl.Lift.CurrentFloor, _liftControl.Lift.IsDoorOpen); updateUI(); await Task.Delay(300); } finally { if (b != null) b.Enabled = true; } });
            var btnClose = CreateBtn("🔒 Закрыть", async (s, e) => { var b = s as Button; if (b != null) b.Enabled = false; try { _liftControl.ExecuteCommand(new CloseDoorCommand(_liftControl.Lift)); visualPanel.AnimateLift(_liftControl.Lift.CurrentFloor, _liftControl.Lift.IsDoorOpen); updateUI(); await Task.Delay(300); } finally { if (b != null) b.Enabled = true; } });
            var btnUndo = CreateBtn("↩ Отменить", async (s, e) => { var b = s as Button; if (b != null) b.Enabled = false; try { _liftControl.UndoLastCommand(); visualPanel.AnimateLift(_liftControl.Lift.CurrentFloor, _liftControl.Lift.IsDoorOpen); updateUI(); await Task.Delay(300); } finally { if (b != null) b.Enabled = true; } }, DANGER);

            btnUp.Location = new Point(0, 20); btnDown.Location = new Point(0, 80); btnOpen.Location = new Point(0, 140); btnClose.Location = new Point(0, 200); btnUndo.Location = new Point(0, 260);

            side.Controls.AddRange(new Control[] { btnUp, btnDown, btnOpen, btnClose, btnUndo, stackList });
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        // ================= 4. TEMPLATE METHOD =================
        private TabPage TabTemplate()
        {
            var tab = BaseTab("4. Template Method");
            var side = SidePanel();
            var visualPanel = new TemplateCanvas { Dock = DockStyle.Fill };

            var btnStd = CreateBtn("📦 Стандартный заказ", async (s, e) => { var b = s as Button; if (b != null) b.Enabled = false; try { await visualPanel.AnimateProcess(false); } finally { if (b != null) b.Enabled = true; } });
            var btnExp = CreateBtn("🚁 Экспресс заказ", async (s, e) => { var b = s as Button; if (b != null) b.Enabled = false; try { await visualPanel.AnimateProcess(true); } finally { if (b != null) b.Enabled = true; } });
            btnStd.Location = new Point(0, 20); btnExp.Location = new Point(0, 80);

            side.Controls.AddRange(new Control[] { btnStd, btnExp });
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        // ================= 5. ITERATOR =================
        private TabPage TabIterator()
        {
            var tab = BaseTab("5. Iterator");
            var side = SidePanel();
            var grid = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = SURFACE, Padding = new Padding(10) };

            _catalog = new List<Product>
            {
                new Product("Ноутбук", "Электроника", 50000, 10),
                new Product("Книга C#", "Книги", 1500, 100),
                new Product("Наушники", "Электроника", 3000, 50),
                new Product("Ручка", "Канцелярия", 50, 500)
            };

            var productCards = new List<ProductCard>();
            foreach (var p in _catalog)
            {
                var card = new ProductCard(p) { Size = new Size(195, 160), Margin = new Padding(10) };
                grid.Controls.Add(card);
                productCards.Add(card);
            }

            var cmb = CreateCombo(new[] { "По категориям", "По цене", "По популярности" }, (s, e) => {
                _currentIterator = null;
                foreach (var c in productCards) c.IsActive = false;
            });

            var btn = CreateBtn("Следующий товар ➔", async (s, e) => {
                var b = s as Button; if (b != null) b.Enabled = false;
                try
                {
                    if (_currentIterator == null)
                    {
                        if (cmb.SelectedIndex == 0) _currentIterator = new CategoryIterator(_catalog);
                        else if (cmb.SelectedIndex == 1) _currentIterator = new PriceIterator(_catalog);
                        else _currentIterator = new PopularityIterator(_catalog);
                    }

                    foreach (var c in productCards) c.IsActive = false;

                    if (_currentIterator.HasNext())
                    {
                        var p = _currentIterator.Next();
                        var card = productCards.Find(c => c.ProductData.Name == p.Name);
                        if (card != null)
                        {
                            card.IsActive = true;
                            await Task.Delay(400);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Конец каталога! Смените сортировку, чтобы начать заново.", "Info");
                    }
                }
                finally { if (b != null) b.Enabled = true; }
            });
            btn.Location = new Point(0, 80);

            side.Controls.AddRange(new Control[] { cmb, btn });
            tab.Controls.Add(grid);
            tab.Controls.Add(side);
            return tab;
        }

        // ================= 6. STATE =================
        private TabPage TabState()
        {
            var tab = BaseTab("6. State");
            var side = SidePanel();
            var visualPanel = new Panel { Dock = DockStyle.Fill, BackColor = SURFACE };
            var progressPanel = new StateProgressBar { Location = new Point(50, 100), Size = new Size(850, 150) };

            var btn = CreateBtn("Следующий этап ➔", (s, e) => {
                _orderState.Process();
                progressPanel.Level = _orderState.GetCurrentLevel();
                progressPanel.Invalidate();
            });
            btn.Location = new Point(0, 20);

            side.Controls.Add(btn);
            visualPanel.Controls.Add(progressPanel);
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        // ================= 7. MEMENTO =================
        private TabPage TabMemento()
        {
            var tab = BaseTab("7. Memento");
            var side = SidePanel();
            var visualPanel = new Panel { Dock = DockStyle.Fill, BackColor = SURFACE, Padding = new Padding(30) };

            var cartList = new ListBox { Location = new Point(30, 30), Size = new Size(450, 550), BackColor = Color.FromArgb(45, 45, 45), ForeColor = TEXT_MAIN, Font = new Font("Segoe UI", 16), BorderStyle = BorderStyle.None, Padding = new Padding(15) };

            var savesPanel = new Panel { Location = new Point(520, 30), Size = new Size(300, 400), BackColor = Color.FromArgb(25, 25, 25), Padding = new Padding(15) };
            var lblSaves = new Label { Text = "Стек снимков (Memento):", ForeColor = PRIMARY, Font = new Font("Segoe UI", 14, FontStyle.Bold), Dock = DockStyle.Top, Height = 40 };
            var stackList = new ListBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(25, 25, 25), ForeColor = SECONDARY, Font = new Font("Consolas", 12), BorderStyle = BorderStyle.None };
            savesPanel.Controls.Add(stackList);
            savesPanel.Controls.Add(lblSaves);

            var txt = new TextBox { Location = new Point(0, 20), Width = 300, Text = "Новый товар", Font = new Font("Segoe UI", 14), BackColor = SURFACE, ForeColor = TEXT_MAIN, BorderStyle = BorderStyle.FixedSingle };
            var btnAdd = CreateBtn("➕ Добавить в корзину", (s, e) => { _cart.AddItem(txt.Text); RefreshCart(cartList, stackList); });
            var btnSave = CreateBtn("💾 Сохранить (Memento)", (s, e) => { _caretaker.Save(_cart); RefreshCart(cartList, stackList); });
            var btnUndo = CreateBtn("↩ Отменить (Undo)", (s, e) => { _caretaker.Undo(_cart); RefreshCart(cartList, stackList); }, DANGER);

            btnAdd.Location = new Point(0, 80); btnSave.Location = new Point(0, 140); btnUndo.Location = new Point(0, 200);

            side.Controls.AddRange(new Control[] { txt, btnAdd, btnSave, btnUndo });
            visualPanel.Controls.AddRange(new Control[] { cartList, savesPanel });
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        private void RefreshCart(ListBox cartList, ListBox stackList)
        {
            cartList.Items.Clear();
            foreach (var item in _cart.Items) cartList.Items.Add("📦 " + item);

            stackList.Items.Clear();
            int count = _caretaker.GetSavesCount();
            for (int i = 0; i < count; i++)
                stackList.Items.Add($"Снимок #{count - i}");
        }

        // ================= 8. VISITOR =================
        private TabPage TabVisitor()
        {
            var tab = BaseTab("8. Visitor");
            var side = SidePanel();
            var visualPanel = new VisitorCanvas { Dock = DockStyle.Fill };

            _rootBox.Add(new ProductElement("Телефон", 30000));
            _rootBox.Add(new ProductElement("Чехол", 1000));
            visualPanel.SetupTree(_rootBox);

            var lblResult = new Label { Text = "Выберите расчет...", ForeColor = TEXT_MUTED, Font = new Font("Segoe UI", 22, FontStyle.Bold), Location = new Point(50, 550), AutoSize = true };

            var btnDelivery = CreateBtn("🚚 Рассчитать доставку", async (s, e) => {
                var b = s as Button; if (b != null) b.Enabled = false;
                try
                {
                    var calc = new DeliveryCostCalculator();
                    await visualPanel.VisitAsync(_rootBox, calc);
                    lblResult.Text = $"Доставка: {calc.TotalCost} ₽";
                    lblResult.ForeColor = SECONDARY;
                }
                finally { if (b != null) b.Enabled = true; }
            });
            var btnTax = CreateBtn("💰 Рассчитать налоги", async (s, e) => {
                var b = s as Button; if (b != null) b.Enabled = false;
                try
                {
                    var calc = new TaxCalculator();
                    await visualPanel.VisitAsync(_rootBox, calc);
                    lblResult.Text = $"НДС (20%): {calc.TotalTax} ₽";
                    lblResult.ForeColor = PRIMARY;
                }
                finally { if (b != null) b.Enabled = true; }
            });
            btnDelivery.Location = new Point(0, 20); btnTax.Location = new Point(0, 80);

            side.Controls.AddRange(new Control[] { btnDelivery, btnTax });
            visualPanel.Controls.Add(lblResult);
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        // ================= 9. MEDIATOR =================
        private TabPage TabMediator()
        {
            var tab = BaseTab("9. Mediator");
            var side = SidePanel();
            var visualPanel = new GraphCanvas { Dock = DockStyle.Fill };

            _mediator = new OrderMediator();
            _mediator.Client = new Client(_mediator);
            _mediator.Manager = new Manager(_mediator);
            _mediator.Warehouse = new Warehouse(_mediator);

            var pnlClient = new GraphNode("👤 Клиент", 100, 250);
            var pnlMed = new GraphNode("📢 Посредник", 450, 250);
            var pnlMgr = new GraphNode("👔 Менеджер", 800, 100);
            var pnlWh = new GraphNode("🏭 Склад", 800, 400);

            visualPanel.Nodes.AddRange(new[] { pnlClient, pnlMed, pnlMgr, pnlWh });
            visualPanel.Controls.AddRange(new Control[] { pnlClient, pnlMed, pnlMgr, pnlWh });

            visualPanel.Edges.Add((pnlClient, pnlMed)); visualPanel.Edges.Add((pnlMed, pnlMgr));
            visualPanel.Edges.Add((pnlMed, pnlWh)); visualPanel.Edges.Add((pnlWh, pnlMgr));

            var btn = CreateBtn("📞 Клиент делает заказ", async (s, e) => {
                var b = s as Button; if (b != null) b.Enabled = false;
                try
                {
                    visualPanel.StartPulse(pnlClient); await Task.Delay(600);
                    visualPanel.StartPulse(pnlMed); await Task.Delay(600);
                    visualPanel.StartPulse(pnlWh); await Task.Delay(600);
                    visualPanel.StartPulse(pnlMgr); await Task.Delay(600);
                }
                finally { if (b != null) b.Enabled = true; }
            });
            btn.Location = new Point(0, 20);

            side.Controls.Add(btn);
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        // ================= 10. CHAIN =================
        private TabPage TabChain()
        {
            var tab = BaseTab("10. Chain of Responsibility");
            var side = SidePanel();
            var visualPanel = new Panel { Dock = DockStyle.Fill, BackColor = SURFACE };

            var num = new NumericUpDown { Location = new Point(0, 20), Width = 300, Maximum = 20000, Value = 500, Font = new Font("Segoe UI", 14), BackColor = SURFACE, ForeColor = TEXT_MAIN, BorderStyle = BorderStyle.FixedSingle };
            var lblResult = new Label { Text = "Ожидание запроса...", ForeColor = TEXT_MUTED, Font = new Font("Segoe UI", 20, FontStyle.Bold), Location = new Point(100, 550), AutoSize = true };

            var pnlMgr = new ChainNode("👔 Менеджер (до 1000₽)", 100, 100);
            var pnlSup = new ChainNode("👨‍💼 Руководитель (до 5000₽)", 100, 220);
            var pnlSupp = new ChainNode("🎧 Поддержка (до 10000₽)", 100, 340);

            var btn = CreateBtn("📨 Отправить запрос", async (s, e) => {
                var b = s as Button; if (b != null) b.Enabled = false;
                try
                {
                    pnlMgr.Active = false; pnlSup.Active = false; pnlSupp.Active = false;
                    pnlMgr.IsSuccess = false; pnlSup.IsSuccess = false; pnlSupp.IsSuccess = false;
                    pnlSupp.IsError = false;
                    pnlMgr.Invalidate(); pnlSup.Invalidate(); pnlSupp.Invalidate();

                    lblResult.Text = "Обработка..."; lblResult.ForeColor = TEXT_MAIN;

                    decimal amount = num.Value;

                    pnlMgr.Active = true; pnlMgr.Invalidate(); await Task.Delay(600);
                    if (amount <= 1000) { Finish(pnlMgr, "Менеджер одобрил!"); return; }
                    pnlMgr.Active = false; pnlMgr.Invalidate();

                    pnlSup.Active = true; pnlSup.Invalidate(); await Task.Delay(600);
                    if (amount <= 5000) { Finish(pnlSup, "Руководитель одобрил!"); return; }
                    pnlSup.Active = false; pnlSup.Invalidate();

                    pnlSupp.Active = true; pnlSupp.Invalidate(); await Task.Delay(600);
                    if (amount <= 10000) { Finish(pnlSupp, "Поддержка одобрила!"); return; }

                    pnlSupp.Active = false; pnlSupp.IsError = true; pnlSupp.Invalidate();
                    lblResult.Text = "❌ Сумма слишком велика. Отказ.";
                    lblResult.ForeColor = DANGER;
                }
                finally { if (b != null) b.Enabled = true; }
            });
            btn.Location = new Point(0, 80);

            void Finish(ChainNode node, string text)
            {
                node.Active = false; node.IsSuccess = true; node.Invalidate();
                lblResult.Text = "✅ " + text;
                lblResult.ForeColor = SECONDARY;
            }

            side.Controls.AddRange(new Control[] { num, btn });
            visualPanel.Controls.AddRange(new Control[] { pnlMgr, pnlSup, pnlSupp, lblResult });
            tab.Controls.Add(visualPanel);
            tab.Controls.Add(side);
            return tab;
        }

        public static GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // ==========================================
    // КАСТОМНЫЕ КОНТРОЛЫ
    // ==========================================
    public class DarkTabControl : TabControl
    {
        public DarkTabControl() { this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.FillRectangle(new SolidBrush(Color.FromArgb(18, 18, 18)), ClientRectangle);

            for (int i = 0; i < TabPages.Count; i++)
            {
                var tabRect = GetTabRect(i);
                if (SelectedIndex == i)
                {
                    using (var brush = new SolidBrush(Color.FromArgb(30, 30, 30))) g.FillRectangle(brush, tabRect);
                    using (var pen = new Pen(Color.FromArgb(187, 134, 252), 3)) g.DrawLine(pen, tabRect.Left, tabRect.Bottom - 3, tabRect.Right, tabRect.Bottom - 3);
                    TextRenderer.DrawText(g, TabPages[i].Text, Font, tabRect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                else
                {
                    TextRenderer.DrawText(g, TabPages[i].Text, Font, tabRect, Color.FromArgb(150, 150, 150), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }
    }

    public class RoundButton : Button
    {
        public RoundButton() { this.DoubleBuffered = true; this.FlatStyle = FlatStyle.Flat; this.FlatAppearance.BorderSize = 0; }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = MainForm.GetRoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 15))
            using (var brush = new LinearGradientBrush(ClientRectangle, BackColor, ControlPaint.Dark(BackColor, 0.1f), 45f))
                g.FillPath(brush, path);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        protected override void OnMouseEnter(EventArgs e) { BackColor = ControlPaint.Light(BackColor, 0.2f); Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { BackColor = ControlPaint.Dark(BackColor, 0.1f); Invalidate(); base.OnMouseLeave(e); }
    }

    public class ProductCard : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Product ProductData { get; set; }

        private bool _isActive;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsActive { get { return _isActive; } set { _isActive = value; Invalidate(); } }

        public ProductCard(Product p)
        {
            ProductData = p; DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color bg = IsActive ? Color.FromArgb(187, 134, 252) : Color.FromArgb(45, 45, 45);

            using (var path = MainForm.GetRoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 15))
            using (var brush = new SolidBrush(bg))
            {
                g.FillPath(brush, path);
                if (IsActive) g.DrawPath(new Pen(Color.White, 2), path);
            }

            g.DrawString(ProductData.Name, new Font("Segoe UI", 14, FontStyle.Bold), Brushes.White, 15, 15);
            g.DrawString($"{ProductData.Price} ₽", new Font("Segoe UI", 12), new SolidBrush(IsActive ? Color.White : Color.FromArgb(187, 134, 252)), 15, 55);
            g.DrawString($"Кат: {ProductData.Category}", new Font("Segoe UI", 10), Brushes.Gray, 15, 90);
            g.DrawString($"Поп: {ProductData.Popularity}", new Font("Segoe UI", 10), Brushes.Gray, 15, 115);
        }
    }

    public class GraphNode : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title { get; set; }

        public GraphNode(string title, int x, int y)
        {
            Title = title; Location = new Point(x, y); Size = new Size(200, 90); BackColor = Color.FromArgb(45, 45, 45); DoubleBuffered = true;
        }

        public async Task FlashAsync()
        {
            BackColor = Color.FromArgb(3, 218, 198);
            Invalidate();
            await Task.Delay(400);
            BackColor = Color.FromArgb(45, 45, 45);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = MainForm.GetRoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 20))
            using (var brush = new SolidBrush(BackColor))
            {
                g.FillPath(brush, path);
                g.DrawPath(new Pen(Color.FromArgb(80, 80, 80), 2), path);
            }
            TextRenderer.DrawText(g, Title, new Font("Segoe UI", 14, FontStyle.Bold), ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class GraphCanvas : Panel
    {
        public List<GraphNode> Nodes { get; } = new List<GraphNode>();
        public List<(GraphNode from, GraphNode to)> Edges { get; } = new List<(GraphNode, GraphNode)>();
        private System.Windows.Forms.Timer animTimer;
        private GraphNode sourceNode;
        private float pulseProgress = 0f;

        public GraphCanvas()
        {
            this.DoubleBuffered = true; this.BackColor = Color.FromArgb(30, 30, 30);
            animTimer = new System.Windows.Forms.Timer { Interval = 20 };
            animTimer.Tick += (s, e) => {
                pulseProgress += 0.05f;
                if (pulseProgress >= 1f) { animTimer.Stop(); pulseProgress = 0f; }
                Invalidate();
            };
        }

        public void StartPulse(GraphNode source) { sourceNode = source; pulseProgress = 0f; animTimer.Start(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (var edge in Edges)
            {
                var p1 = new Point(edge.from.Left + edge.from.Width / 2, edge.from.Top + edge.from.Height / 2);
                var p2 = new Point(edge.to.Left + edge.to.Width / 2, edge.to.Top + edge.to.Height / 2);

                using (var pen = new Pen(Color.FromArgb(60, 60, 60), 4)) g.DrawLine(pen, p1, p2);

                if (sourceNode != null && animTimer.Enabled && (edge.from == sourceNode || edge.to == sourceNode))
                {
                    float x = p1.X + (p2.X - p1.X) * pulseProgress;
                    float y = p1.Y + (p2.Y - p1.Y) * pulseProgress;
                    using (var brush = new SolidBrush(Color.FromArgb(187, 134, 252))) g.FillEllipse(brush, x - 10, y - 10, 20, 20);
                }
            }
        }
    }

    public class TemplateCanvas : Panel
    {
        private List<string> _steps = new List<string>();
        private int _currentStep = 0;
        public TemplateCanvas() { this.DoubleBuffered = true; this.BackColor = Color.FromArgb(30, 30, 30); }

        public async Task AnimateProcess(bool isExpress)
        {
            _steps.Clear(); _currentStep = 0; Invalidate();
            var proc = isExpress ? (OrderProcessing)new ExpressOrderProcessing() : new StandardOrderProcessing();
            proc.ProcessOrder((msg, step) => _steps.Add(msg));

            for (int i = 0; i < _steps.Count; i++)
            {
                _currentStep = i; Invalidate(); await Task.Delay(800);
            }
            _currentStep = _steps.Count; Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            int startY = 60; int lineX = 80;

            using (var pen = new Pen(Color.FromArgb(60, 60, 60), 6)) g.DrawLine(pen, lineX, startY, lineX, startY + Math.Max(0, (_steps.Count - 1) * 100));

            for (int i = 0; i < _steps.Count; i++)
            {
                int y = startY + i * 100;
                bool active = i <= _currentStep;
                Color color = active ? Color.FromArgb(3, 218, 198) : Color.FromArgb(60, 60, 60);

                using (var brush = new SolidBrush(color)) g.FillEllipse(brush, lineX - 20, y - 20, 40, 40);
                using (var font = new Font("Segoe UI", 14, active ? FontStyle.Bold : FontStyle.Regular))
                using (var brush = new SolidBrush(active ? Color.White : Color.Gray))
                    g.DrawString(_steps[i], font, brush, lineX + 40, y - 12);
            }
        }
    }

    public class VisitorCanvas : Panel
    {
        private BoxElement _root;
        private string _activeNode = "";
        public VisitorCanvas() { this.DoubleBuffered = true; this.BackColor = Color.FromArgb(30, 30, 30); }

        public void SetupTree(BoxElement root) => _root = root;

        public async Task VisitAsync(IElement element, IVisitor visitor)
        {
            element.Accept(visitor);
            if (element is BoxElement box)
            {
                _activeNode = "Коробка";
                Invalidate(); await Task.Delay(600);
                foreach (var el in box.Elements)
                {
                    if (el is ProductElement p)
                    {
                        _activeNode = p.Name;
                        Invalidate(); await Task.Delay(600);
                    }
                }
            }
            _activeNode = ""; Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_root == null) return;
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawNode(g, "📦 Коробка", 300, 50, _activeNode == "Коробка");

            var products = _root.Elements.OfType<ProductElement>().ToList();
            for (int i = 0; i < products.Count; i++)
            {
                int x = 150 + i * 300;
                using (var pen = new Pen(Color.FromArgb(80, 80, 80), 3))
                    g.DrawLine(pen, 400, 150, x + 100, 250);
                DrawNode(g, products[i].Name, x, 250, _activeNode == products[i].Name);
            }
        }

        private void DrawNode(Graphics g, string text, int x, int y, bool active)
        {
            var rect = new Rectangle(x, y, 200, 80);
            using (var path = MainForm.GetRoundedRect(rect, 15))
            using (var brush = new SolidBrush(active ? Color.FromArgb(3, 218, 198) : Color.FromArgb(45, 45, 45)))
            {
                g.FillPath(brush, path);
                if (active) g.DrawPath(new Pen(Color.White, 2), path);
            }
            TextRenderer.DrawText(g, text, new Font("Segoe UI", 12, FontStyle.Bold), rect, active ? Color.Black : Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class LiftCanvas : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentFloor { get; set; } = 1;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsDoorOpen { get; set; }

        private int cabinY = 450;
        private System.Windows.Forms.Timer animTimer;

        public LiftCanvas()
        {
            this.DoubleBuffered = true; this.BackColor = Color.FromArgb(30, 30, 30);
            animTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animTimer.Tick += (s, e) => {
                int targetY = 450 - ((CurrentFloor - 1) * 90);
                if (cabinY < targetY) cabinY = Math.Min(cabinY + 6, targetY);
                else if (cabinY > targetY) cabinY = Math.Max(cabinY - 6, targetY);
                Invalidate();
            };
        }

        public void AnimateLift(int currentFloor, bool doorOpen) { CurrentFloor = currentFloor; IsDoorOpen = doorOpen; animTimer.Start(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 1; i <= 5; i++)
            {
                int y = 450 - ((i - 1) * 90);
                g.DrawString($"{i} эт.", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Gray, 20, y + 30);
                using (var pen = new Pen(Color.FromArgb(60, 60, 60), 2)) g.DrawLine(pen, 80, y + 40, 300, y + 40);
            }

            using (var pen = new Pen(Color.FromArgb(80, 80, 80), 4)) g.DrawRectangle(pen, 90, 30, 200, 520);
            using (var pen = new Pen(Color.Gray, 2)) g.DrawLine(pen, 190, 30, 190, cabinY);

            var cabinRect = new Rectangle(100, cabinY, 180, 80);
            using (var brush = new LinearGradientBrush(cabinRect, Color.FromArgb(187, 134, 252), Color.FromArgb(3, 218, 198), 45f))
            using (var path = MainForm.GetRoundedRect(cabinRect, 10)) g.FillPath(brush, path);

            int doorWidth = IsDoorOpen ? 25 : 70;
            using (var brush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillRectangle(brush, new Rectangle(100 + (180 - doorWidth * 2) / 2, cabinY + 5, doorWidth, 70));
                g.FillRectangle(brush, new Rectangle(cabinRect.Right - (180 - doorWidth * 2) / 2 - doorWidth, cabinY + 5, doorWidth, 70));
            }
        }
    }

    public class StateProgressBar : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Level { get; set; } = 0;
        private readonly string[] Statuses = { "Новый", "В обработке", "Отправлен", "Доставлен" };

        public StateProgressBar() { this.DoubleBuffered = true; this.BackColor = Color.FromArgb(30, 30, 30); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = Height / 2; int step = (Width - 60) / (Statuses.Length - 1);

            using (var pen = new Pen(Color.FromArgb(60, 60, 60), 8)) g.DrawLine(pen, 30, y, Width - 30, y);

            if (Level > 0)
                using (var pen = new Pen(Color.FromArgb(3, 218, 198), 8)) g.DrawLine(pen, 30, y, 30 + step * Level, y);

            for (int i = 0; i < Statuses.Length; i++)
            {
                int x = 30 + step * i;
                bool active = i <= Level;
                var color = active ? Color.FromArgb(3, 218, 198) : Color.FromArgb(60, 60, 60);

                using (var brush = new SolidBrush(color)) g.FillEllipse(brush, x - 20, y - 20, 40, 40);
                g.DrawString(Statuses[i], new Font("Segoe UI", 12, FontStyle.Bold), Brushes.White, x - 40, y + 30);
            }
        }
    }

    public class ChainNode : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool Active { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool IsSuccess { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool IsError { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public string NodeText { get; set; }

        public ChainNode(string text, int x, int y)
        {
            NodeText = text; Location = new Point(x, y); Size = new Size(450, 90);
            this.DoubleBuffered = true; this.BackColor = Color.FromArgb(45, 45, 45);
            this.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                Color bg = BackColor;
                if (IsError) bg = Color.FromArgb(207, 102, 121);
                else if (IsSuccess) bg = Color.FromArgb(3, 218, 198);
                else if (Active) bg = Color.FromArgb(187, 134, 252);

                using (var path = MainForm.GetRoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 15))
                using (var brush = new SolidBrush(bg))
                {
                    g.FillPath(brush, path);
                    if (Active || IsSuccess || IsError) g.DrawPath(new Pen(Color.White, 3), path);
                }
                TextRenderer.DrawText(g, NodeText, new Font("Segoe UI", 14, FontStyle.Bold), ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }
    }
}