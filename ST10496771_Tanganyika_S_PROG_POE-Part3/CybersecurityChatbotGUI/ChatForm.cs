using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CybersecurityChatbotGUI
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Part 3 — Cybersecurity Awareness Chatbot (Full GUI)
    // Tasks: Task Assistant + DB, Cybersecurity Quiz, NLP Simulation, Activity Log
    // ═══════════════════════════════════════════════════════════════════════════
    public partial class ChatForm : Form
    {
        // ── Core engines ──────────────────────────────────────────────────────
        private readonly ChatbotEngine  _engine   = new();
        private readonly QuizManager    _quiz     = new();
        private readonly ActivityLog    _log      = new();
        private string                  _userName = "";

        // ── Quiz state ────────────────────────────────────────────────────────
        private bool    _quizActive       = false;
        private int     _pendingAnswerIdx = -1;   // waiting for answer button click

        // ── Controls ──────────────────────────────────────────────────────────
        private Panel            pnlHeader;
        private Label            lblTitle;
        private Label            lblSubtitle;
        private RichTextBox      rtbChat;
        private Panel            pnlInput;
        private TextBox          txtInput;
        private Button           btnSend;
        private Button           btnClear;
        private Panel            pnlSidebar;
        private Label            lblSidebarTitle;
        private FlowLayoutPanel  flpSidebarButtons;
        private StatusStrip      statusStrip;
        private ToolStripStatusLabel lblStatus;
        private Panel            pnlNameEntry;
        private Label            lblNamePrompt;
        private TextBox          txtName;
        private Button           btnStart;

        // ── Quiz answer buttons (shown during quiz) ───────────────────────────
        private Panel   pnlQuizAnswers;
        private Button  btnAns0, btnAns1, btnAns2, btnAns3;

        // ── Task Manager panel ────────────────────────────────────────────────
        private Panel      pnlTasks;
        private DataGridView dgvTasks;
        private Button     btnAddTask, btnCompleteTask, btnDeleteTask, btnRefreshTasks, btnCloseTasks;

        // ── DB status ─────────────────────────────────────────────────────────
        private bool _dbAvailable = false;

        public ChatForm()
        {
            InitializeComponent();
            TryInitDatabase();
            ShowNamePanel();
        }

        // ── Try connect to MySQL ───────────────────────────────────────────────
        private void TryInitDatabase()
        {
            try
            {
                DatabaseManager.Initialise();
                _dbAvailable = true;
            }
            catch (Exception ex)
            {
                _dbAvailable = false;
                // Non-fatal — app works without DB; warn user later
                _ = ex;
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // GUI SETUP
        // ─────────────────────────────────────────────────────────────────────
        private void InitializeComponent()
        {
            this.SuspendLayout();

            Text        = "🔐 Cybersecurity Awareness Chatbot — Part 3";
            Size        = new Size(1050, 740);
            MinimumSize = new Size(900, 650);
            BackColor   = Color.FromArgb(15, 20, 40);
            Font        = new Font("Segoe UI", 10f);
            StartPosition = FormStartPosition.CenterScreen;

            // ── Header ────────────────────────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 85,
                BackColor = Color.FromArgb(20, 30, 60),
                Padding   = new Padding(15, 8, 15, 8)
            };
            lblTitle = new Label
            {
                Text      = "🔐  CYBERSECURITY AWARENESS BOT  |  Part 3",
                ForeColor = Color.FromArgb(0, 200, 255),
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize  = true,
                Location  = new Point(15, 10)
            };
            lblSubtitle = new Label
            {
                Text      = "Task Assistant • Quiz Game • NLP Simulation • Activity Log",
                ForeColor = Color.FromArgb(150, 180, 220),
                Font      = new Font("Segoe UI", 9f, FontStyle.Italic),
                AutoSize  = true,
                Location  = new Point(18, 48)
            };
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });

            // ── Status bar ────────────────────────────────────────────────────
            statusStrip = new StatusStrip { BackColor = Color.FromArgb(20, 30, 60) };
            lblStatus = new ToolStripStatusLabel
            {
                Text      = "Welcome! Enter your name to begin.",
                ForeColor = Color.FromArgb(0, 200, 255)
            };
            statusStrip.Items.Add(lblStatus);

            // ── Sidebar ───────────────────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock      = DockStyle.Right,
                Width     = 200,
                BackColor = Color.FromArgb(18, 26, 52),
                Padding   = new Padding(8)
            };
            lblSidebarTitle = new Label
            {
                Text      = "⚙️ Features & Topics",
                ForeColor = Color.FromArgb(0, 200, 255),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Dock      = DockStyle.Top,
                Height    = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(4, 0, 0, 0)
            };
            flpSidebarButtons = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents  = false,
                AutoScroll    = true,
                Padding       = new Padding(0, 4, 0, 0)
            };

            // Feature buttons
            AddSidebarButton("📋 Task Manager",      () => OpenTaskPanel());
            AddSidebarButton("🎮 Start Quiz",         () => StartQuiz());
            AddSidebarButton("📋 Activity Log",       () => ShowActivityLog());
            AddSidebarSeparator();
            // Topic shortcuts
            AddSidebarButton("🎣 Phishing",           () => SendTopic("phishing"));
            AddSidebarButton("🔑 Passwords",          () => SendTopic("passwords"));
            AddSidebarButton("🦠 Malware",            () => SendTopic("malware"));
            AddSidebarButton("💰 Ransomware",         () => SendTopic("ransomware"));
            AddSidebarButton("🔐 2FA",                () => SendTopic("two-factor authentication"));
            AddSidebarButton("🌐 VPN",                () => SendTopic("vpn"));
            AddSidebarButton("🔒 Encryption",        () => SendTopic("encryption"));
            AddSidebarButton("📱 Mobile Security",    () => SendTopic("mobile security"));
            AddSidebarButton("👁️ Privacy",           () => SendTopic("privacy"));
            AddSidebarButton("🚨 Online Scams",       () => SendTopic("scam"));
            AddSidebarButton("💬 Social Engineering", () => SendTopic("social engineering"));

            pnlSidebar.Controls.Add(flpSidebarButtons);
            pnlSidebar.Controls.Add(lblSidebarTitle);

            // ── Chat display ──────────────────────────────────────────────────
            rtbChat = new RichTextBox
            {
                Dock        = DockStyle.Fill,
                ReadOnly    = true,
                BackColor   = Color.FromArgb(15, 20, 40),
                ForeColor   = Color.White,
                Font        = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.None,
                ScrollBars  = RichTextBoxScrollBars.Vertical,
                Padding     = new Padding(10)
            };

            // ── Quiz answer buttons panel ─────────────────────────────────────
            pnlQuizAnswers = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 0,            // Hidden initially
                BackColor = Color.FromArgb(20, 30, 60),
                Padding   = new Padding(8)
            };
            btnAns0 = MakeAnswerButton("A"); btnAns0.Click += (s,e) => SubmitQuizAnswer(0);
            btnAns1 = MakeAnswerButton("B"); btnAns1.Click += (s,e) => SubmitQuizAnswer(1);
            btnAns2 = MakeAnswerButton("C"); btnAns2.Click += (s,e) => SubmitQuizAnswer(2);
            btnAns3 = MakeAnswerButton("D"); btnAns3.Click += (s,e) => SubmitQuizAnswer(3);
            pnlQuizAnswers.Controls.AddRange(new Control[] { btnAns3, btnAns2, btnAns1, btnAns0 });

            // ── Input panel ───────────────────────────────────────────────────
            pnlInput = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 58,
                BackColor = Color.FromArgb(20, 30, 60),
                Padding   = new Padding(10, 8, 10, 8)
            };
            txtInput = new TextBox
            {
                Dock            = DockStyle.Fill,
                BackColor       = Color.FromArgb(30, 45, 80),
                ForeColor       = Color.White,
                BorderStyle     = BorderStyle.FixedSingle,
                Font            = new Font("Segoe UI", 10.5f),
                PlaceholderText = "Type your message here..."
            };
            txtInput.KeyDown += TxtInput_KeyDown;

            btnSend = new Button
            {
                Text      = "Send ➤",
                Dock      = DockStyle.Right,
                Width     = 90,
                BackColor = Color.FromArgb(0, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += BtnSend_Click;

            btnClear = new Button
            {
                Text      = "Clear",
                Dock      = DockStyle.Right,
                Width     = 65,
                BackColor = Color.FromArgb(60, 30, 30),
                ForeColor = Color.FromArgb(255, 120, 120),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f),
                Cursor    = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => { rtbChat.Clear(); AppendBotMessage("Chat cleared. How can I help you?"); };
            pnlInput.Controls.Add(txtInput);
            pnlInput.Controls.Add(btnClear);
            pnlInput.Controls.Add(btnSend);

            // ── Task Manager Panel (hidden initially) ─────────────────────────
            BuildTaskPanel();

            // ── Name Entry Overlay ────────────────────────────────────────────
            pnlNameEntry = new Panel
            {
                Size        = new Size(440, 210),
                BackColor   = Color.FromArgb(20, 30, 60),
                BorderStyle = BorderStyle.FixedSingle
            };
            lblNamePrompt = new Label
            {
                Text      = "🔐  Welcome to the Cybersecurity Awareness Bot!\n\nPlease enter your name to begin:",
                ForeColor = Color.FromArgb(180, 220, 255),
                Font      = new Font("Segoe UI", 10f),
                Location  = new Point(20, 20),
                Size      = new Size(400, 75),
                TextAlign = ContentAlignment.TopCenter
            };
            txtName = new TextBox
            {
                Location        = new Point(50, 115),
                Size            = new Size(225, 30),
                BackColor       = Color.FromArgb(30, 45, 80),
                ForeColor       = Color.White,
                BorderStyle     = BorderStyle.FixedSingle,
                Font            = new Font("Segoe UI", 11f),
                PlaceholderText = "Your name..."
            };
            txtName.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnStart_Click(s, e); };
            btnStart = new Button
            {
                Text      = "Start Chat ➤",
                Location  = new Point(285, 113),
                Size      = new Size(110, 32),
                BackColor = Color.FromArgb(0, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += BtnStart_Click;
            pnlNameEntry.Controls.AddRange(new Control[] { lblNamePrompt, txtName, btnStart });

            // ── Assemble ──────────────────────────────────────────────────────
            Controls.Add(rtbChat);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlQuizAnswers);
            Controls.Add(pnlInput);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);
            Controls.Add(pnlTasks);
            Controls.Add(pnlNameEntry);

            this.Load   += (s, e) => CenterNamePanel();
            this.Resize += (s, e) => CenterNamePanel();
            this.ResumeLayout(false);
        }

        // ── Build the Task Manager panel ──────────────────────────────────────
        private void BuildTaskPanel()
        {
            pnlTasks = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 0,   // Hidden initially
                BackColor = Color.FromArgb(18, 26, 52),
                Padding   = new Padding(8)
            };

            var lblTaskTitle = new Label
            {
                Text      = "📋 Task Manager (MySQL)",
                ForeColor = Color.FromArgb(0, 200, 255),
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Dock      = DockStyle.Top,
                Height    = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgvTasks = new DataGridView
            {
                Dock              = DockStyle.Fill,
                ReadOnly          = true,
                AllowUserToAddRows = false,
                BackgroundColor   = Color.FromArgb(22, 32, 62),
                ForeColor         = Color.White,
                GridColor         = Color.FromArgb(40, 60, 100),
                BorderStyle       = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(30, 45, 80),
                    ForeColor = Color.FromArgb(0, 200, 255),
                    Font      = new Font("Segoe UI", 9f, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(22, 32, 62),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(0, 80, 160),
                    SelectionForeColor = Color.White
                },
                SelectionMode     = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            var pnlTaskButtons = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 38,
                BackColor = Color.FromArgb(18, 26, 52)
            };
            btnAddTask      = MakeTaskBtn("➕ Add Task",      Color.FromArgb(0, 120, 50));
            btnCompleteTask = MakeTaskBtn("✅ Complete",       Color.FromArgb(0, 80, 140));
            btnDeleteTask   = MakeTaskBtn("🗑 Delete",          Color.FromArgb(120, 30, 30));
            btnRefreshTasks = MakeTaskBtn("🔄 Refresh",        Color.FromArgb(60, 50, 10));
            btnCloseTasks   = MakeTaskBtn("✖ Close",           Color.FromArgb(50, 20, 60));

            btnAddTask.Click      += BtnAddTask_Click;
            btnCompleteTask.Click += BtnCompleteTask_Click;
            btnDeleteTask.Click   += BtnDeleteTask_Click;
            btnRefreshTasks.Click += (s, e) => RefreshTaskGrid();
            btnCloseTasks.Click   += (s, e) => HideTaskPanel();

            int bx = 4;
            foreach (var b in new[] { btnAddTask, btnCompleteTask, btnDeleteTask, btnRefreshTasks, btnCloseTasks })
            {
                b.Location = new Point(bx, 4);
                bx += b.Width + 4;
                pnlTaskButtons.Controls.Add(b);
            }

            pnlTasks.Controls.Add(dgvTasks);
            pnlTasks.Controls.Add(pnlTaskButtons);
            pnlTasks.Controls.Add(lblTaskTitle);
        }

        // ── Sidebar helper ─────────────────────────────────────────────────────
        private void AddSidebarButton(string text, Action onClick)
        {
            var btn = new Button
            {
                Text      = text,
                Width     = 178,
                Height    = 28,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 45, 80),
                ForeColor = Color.FromArgb(180, 210, 255),
                Font      = new Font("Segoe UI", 8.5f),
                Margin    = new Padding(0, 1, 0, 1),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(6, 0, 0, 0),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(50, 80, 130);
            btn.Click += (s, e) => { if (!pnlNameEntry.Visible) onClick(); };
            flpSidebarButtons.Controls.Add(btn);
        }

        private void AddSidebarSeparator()
        {
            var sep = new Label
            {
                Text      = "─────────────",
                ForeColor = Color.FromArgb(50, 80, 130),
                Width     = 178,
                Height    = 14,
                Font      = new Font("Segoe UI", 7f),
                Margin    = new Padding(0, 2, 0, 2),
                TextAlign = ContentAlignment.MiddleCenter
            };
            flpSidebarButtons.Controls.Add(sep);
        }

        private Button MakeAnswerButton(string prefix)
        {
            var b = new Button
            {
                Text      = prefix,
                Dock      = DockStyle.Left,
                Width     = 240,
                Height    = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 50, 100),
                ForeColor = Color.FromArgb(180, 220, 255),
                Font      = new Font("Segoe UI", 9.5f),
                Margin    = new Padding(4, 4, 4, 4),
                Cursor    = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(60, 100, 180);
            return b;
        }

        private Button MakeTaskBtn(string text, Color bg)
        {
            var b = new Button
            {
                Text      = text,
                Size      = new Size(110, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 8.5f),
                Cursor    = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        // ─────────────────────────────────────────────────────────────────────
        // NAME PANEL
        // ─────────────────────────────────────────────────────────────────────
        private void ShowNamePanel()
        {
            pnlNameEntry.Visible = true;
            CenterNamePanel();
            txtName.Focus();
        }

        private void CenterNamePanel()
        {
            pnlNameEntry.Location = new Point(
                (ClientSize.Width  - pnlNameEntry.Width)  / 2,
                (ClientSize.Height - pnlNameEntry.Height) / 2);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name to continue.", "Name Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }
            _userName = name;
            _engine.SetUserName(name);
            pnlNameEntry.Visible = false;
            string dbNote = _dbAvailable ? "  |  🗄 DB: Connected" : "  |  ⚠ DB: Offline (MySQL not found)";
            lblStatus.Text = $"Chatting as: {_userName}{dbNote}";
            PrintWelcome();
            _log.Log($"Session started — user: {_userName}");
            txtInput.Focus();
        }

        // ─────────────────────────────────────────────────────────────────────
        // CHAT MESSAGING
        // ─────────────────────────────────────────────────────────────────────
        private void PrintWelcome()
        {
            rtbChat.SelectionColor = Color.FromArgb(0, 180, 220);
            rtbChat.SelectionFont  = new Font("Courier New", 7.5f);
            rtbChat.AppendText(
                "  ██████╗██╗   ██╗██████╗ ███████╗██████╗ \n" +
                " ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗\n" +
                " ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝\n" +
                " ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗\n" +
                " ╚██████╗   ██║   ██████╔╝███████╗██║  ██║\n" +
                "  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝\n\n");
            rtbChat.SelectionFont = new Font("Segoe UI", 10f);

            AppendBotMessage(
                $"Hello {_userName}! 👋 Welcome to Part 3 of the Cybersecurity Awareness Bot.\n\n" +
                "What's new in Part 3:\n" +
                "  📋 Task Manager — add cybersecurity tasks stored in MySQL\n" +
                "  🎮 Quiz — test your cybersecurity knowledge\n" +
                "  🧠 NLP — I understand your questions in many different ways\n" +
                "  📋 Activity Log — type 'show activity log' or 'what have you done for me?'\n\n" +
                "Type anything or use the buttons on the right to get started!");
        }

        private void AppendUserMessage(string msg)
        {
            rtbChat.SelectionColor = Color.FromArgb(100, 200, 255);
            rtbChat.SelectionFont  = new Font("Segoe UI", 10f, FontStyle.Bold);
            rtbChat.AppendText($"\n  👤 {_userName}: ");
            rtbChat.SelectionColor = Color.FromArgb(200, 220, 255);
            rtbChat.SelectionFont  = new Font("Segoe UI", 10f);
            rtbChat.AppendText(msg + "\n");
            rtbChat.ScrollToCaret();
        }

        private void AppendBotMessage(string msg)
        {
            rtbChat.SelectionColor = Color.FromArgb(0, 220, 180);
            rtbChat.SelectionFont  = new Font("Segoe UI", 10f, FontStyle.Bold);
            rtbChat.AppendText("\n  🤖 Bot: ");
            rtbChat.SelectionColor = Color.FromArgb(220, 240, 255);
            rtbChat.SelectionFont  = new Font("Segoe UI", 10f);
            rtbChat.AppendText(msg + "\n");
            rtbChat.ScrollToCaret();
        }

        private void AppendSentimentNote(string note)
        {
            rtbChat.SelectionColor = Color.FromArgb(255, 180, 80);
            rtbChat.SelectionFont  = new Font("Segoe UI", 9f, FontStyle.Italic);
            rtbChat.AppendText($"  [{note}]\n");
        }

        private void AppendQuizHeader(string msg)
        {
            rtbChat.SelectionColor = Color.FromArgb(255, 210, 80);
            rtbChat.SelectionFont  = new Font("Segoe UI", 10f, FontStyle.Bold);
            rtbChat.AppendText($"\n  🎮 QUIZ: ");
            rtbChat.SelectionColor = Color.FromArgb(255, 240, 180);
            rtbChat.SelectionFont  = new Font("Segoe UI", 10f);
            rtbChat.AppendText(msg + "\n");
            rtbChat.ScrollToCaret();
        }

        // ─────────────────────────────────────────────────────────────────────
        // SEND / NLP DISPATCH — Task 3: NLP Simulation
        // ─────────────────────────────────────────────────────────────────────
        private void SendMessage()
        {
            string raw = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(raw)) return;
            txtInput.Clear();

            AppendUserMessage(raw);

            // ── Sentiment detection (Part 2 carry-over) ───────────────────────
            string sentiment = _engine.DetectSentiment(raw);
            if (!string.IsNullOrEmpty(sentiment))
                AppendSentimentNote($"Sentiment detected: {sentiment}");

            string input = raw.ToLower();

            // ── Exit ──────────────────────────────────────────────────────────
            if (input is "exit" or "quit" or "bye" or "goodbye")
            {
                AppendBotMessage($"Goodbye, {_userName}! Stay safe online. 👋");
                _log.Log("Session ended by user");
                btnSend.Enabled  = false;
                txtInput.Enabled = false;
                return;
            }

            // ── NLP: Activity Log triggers (Task 4) ────────────────────────────
            // Recognises many phrasings via keyword detection
            if (NlpMatch(input,
                "show activity log", "what have you done for me", "activity log",
                "show log", "view log", "recent actions", "show history",
                "what did you do", "what have you done", "show me the log"))
            {
                string logText = _log.GetSummary();
                AppendBotMessage(logText);
                _log.Log("User viewed activity log");
                lblStatus.Text = $"Chatting as: {_userName}  |  Log: {_log.Count} entries";
                return;
            }

            if (NlpMatch(input, "show full history", "full log", "all actions", "complete log"))
            {
                AppendBotMessage(_log.GetFullHistory());
                _log.Log("User viewed full activity log");
                return;
            }

            // ── NLP: Task Manager triggers (Task 1) ───────────────────────────
            if (NlpMatch(input,
                "add task", "create task", "new task", "add a task",
                "remind me", "set a reminder", "set reminder",
                "can you remind me", "could you remind me", "please remind me"))
            {
                OpenTaskPanel();
                AppendBotMessage(
                    _dbAvailable
                        ? "Opening Task Manager. Click '➕ Add Task' to add a new cybersecurity task with an optional reminder!"
                        : "⚠ The database is not connected. Please ensure MySQL is running and update the password in DatabaseManager.cs.");
                _log.Log("User triggered Task Manager via NLP");
                lblStatus.Text = $"Chatting as: {_userName}  |  Topic: Task Manager";
                return;
            }

            if (NlpMatch(input, "show tasks", "view tasks", "my tasks", "list tasks", "show my tasks", "what tasks"))
            {
                OpenTaskPanel();
                RefreshTaskGrid();
                AppendBotMessage("Here are your current tasks:");
                _log.Log("User viewed tasks");
                return;
            }

            // ── NLP: Quiz triggers (Task 2) ────────────────────────────────────
            if (NlpMatch(input,
                "start quiz", "take quiz", "begin quiz", "quiz", "play quiz",
                "test my knowledge", "cybersecurity quiz", "let's play", "let me try the quiz"))
            {
                StartQuiz();
                return;
            }

            if (_quizActive && NlpMatch(input, "stop quiz", "end quiz", "quit quiz", "exit quiz", "cancel quiz"))
            {
                _quizActive = false;
                HideQuizAnswers();
                AppendBotMessage($"Quiz ended early. You scored {_quiz.Score}/{_quiz.TotalAnswered} so far.");
                _log.Log($"Quiz abandoned — score {_quiz.Score}/{_quiz.TotalAnswered}");
                return;
            }

            // ── NLP: What have you done (broader) ────────────────────────────
            if (NlpMatch(input, "summary", "what have you done", "what did you add", "summarise"))
            {
                AppendBotMessage(_log.GetSummary());
                return;
            }

            // ── Fall through to ChatbotEngine (Part 1+2 responses) ────────────
            string response = _engine.GetResponse(raw);
            AppendBotMessage(response);
            _log.Log($"NLP interaction: topic '{_engine.LastTopic}'");
            lblStatus.Text = $"Chatting as: {_userName}  |  Topic: {_engine.LastTopic}";
        }

        // ── NLP helper: returns true if input contains ANY of the given phrases
        private static bool NlpMatch(string input, params string[] phrases)
        {
            foreach (string p in phrases)
                if (input.Contains(p))
                    return true;
            return false;
        }

        // ─────────────────────────────────────────────────────────────────────
        // QUIZ — Task 2: Cybersecurity Mini-Game
        // ─────────────────────────────────────────────────────────────────────
        private void StartQuiz()
        {
            if (_quizActive)
            {
                AppendBotMessage("A quiz is already in progress! Answer the current question first, or type 'stop quiz' to cancel.");
                return;
            }
            _quiz.Start(10);
            _quizActive = true;
            _log.Log("Quiz started");
            AppendBotMessage(
                "🎮 Cybersecurity Quiz Started!\n\n" +
                "You'll be asked 10 questions. For multiple-choice, click the answer button. " +
                "For True/False, click the correct option.\n\n" +
                "Type 'stop quiz' at any time to quit. Good luck! 🍀");
            ShowNextQuizQuestion();
        }

        private void ShowNextQuizQuestion()
        {
            if (!_quizActive || !_quiz.IsActive)
            {
                EndQuiz();
                return;
            }

            var q = _quiz.CurrentQuestion()!;
            int qNum = _quiz.TotalAnswered + 1;

            AppendQuizHeader(
                $"Question {qNum}/{_quiz.TotalQuestions}\n\n{q.QuestionText}");

            // Set answer button labels and visibility
            bool isTF = q.IsTrueFalse;
            btnAns0.Text    = q.Options[0];
            btnAns1.Text    = q.Options.Length > 1 ? q.Options[1] : "";
            btnAns2.Text    = q.Options.Length > 2 ? q.Options[2] : "";
            btnAns3.Text    = q.Options.Length > 3 ? q.Options[3] : "";
            btnAns2.Visible = !isTF && q.Options.Length > 2;
            btnAns3.Visible = !isTF && q.Options.Length > 3;
            btnAns0.Width   = isTF ? 180 : 240;
            btnAns1.Width   = isTF ? 180 : 240;

            ShowQuizAnswers(isTF);
            lblStatus.Text = $"Chatting as: {_userName}  |  Quiz Q{qNum}/{_quiz.TotalQuestions}  |  Score: {_quiz.Score}";
        }

        private void SubmitQuizAnswer(int idx)
        {
            if (!_quizActive) return;

            var q = _quiz.CurrentQuestion();
            if (q == null) return;

            // For True/False only 2 options
            if (q.IsTrueFalse && idx > 1) return;

            var (correct, explanation) = _quiz.SubmitAnswer(idx);
            string chosen = q.Options[idx];

            string resultMsg = correct
                ? $"✅ Correct! You chose: {chosen}\n\n{explanation}"
                : $"❌ Incorrect. You chose: {chosen}\nCorrect answer: {q.Options[q.CorrectIndex]}\n\n{explanation}";

            AppendQuizHeader(resultMsg);
            _log.Log($"Quiz Q{_quiz.TotalAnswered}: {(correct ? "Correct" : "Incorrect")} — {chosen}");

            if (!_quiz.IsActive)
                EndQuiz();
            else
                ShowNextQuizQuestion();
        }

        private void EndQuiz()
        {
            _quizActive = false;
            HideQuizAnswers();
            string feedback = _quiz.GetFinalFeedback();
            AppendBotMessage($"🏁 Quiz Complete!\n\n{feedback}");
            _log.Log($"Quiz completed — final score {_quiz.Score}/{_quiz.TotalQuestions}");
            lblStatus.Text = $"Chatting as: {_userName}  |  Quiz done: {_quiz.Score}/{_quiz.TotalQuestions}";
        }

        private void ShowQuizAnswers(bool twoOnly)
        {
            pnlQuizAnswers.Height = twoOnly ? 50 : 96;
            pnlQuizAnswers.Visible = true;
        }

        private void HideQuizAnswers()
        {
            pnlQuizAnswers.Height  = 0;
            pnlQuizAnswers.Visible = false;
        }

        // ─────────────────────────────────────────────────────────────────────
        // TASK MANAGER — Task 1: Task Assistant with MySQL
        // ─────────────────────────────────────────────────────────────────────
        private void OpenTaskPanel()
        {
            pnlTasks.Height  = 250;
            pnlTasks.Visible = true;
            RefreshTaskGrid();
        }

        private void HideTaskPanel()
        {
            pnlTasks.Height  = 0;
            pnlTasks.Visible = false;
        }

        private void RefreshTaskGrid()
        {
            if (!_dbAvailable)
            {
                AppendBotMessage("⚠ Database not available. Please start MySQL and update the connection string in DatabaseManager.cs.");
                return;
            }
            try
            {
                var tasks = DatabaseManager.GetAllTasks();
                dgvTasks.DataSource = tasks;
                lblStatus.Text = $"Chatting as: {_userName}  |  Tasks loaded: {tasks.Count}";
            }
            catch (Exception ex)
            {
                AppendBotMessage($"⚠ Could not load tasks: {ex.Message}");
            }
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            if (!_dbAvailable)
            {
                MessageBox.Show("Database is not connected. Please start MySQL Server and update the password in DatabaseManager.cs.",
                    "DB Offline", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var dlg = new AddTaskDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int id = DatabaseManager.AddTask(dlg.TaskTitle, dlg.TaskDescription, dlg.TaskReminder);
                    _log.Log($"Task added: '{dlg.TaskTitle}' (Reminder: {(string.IsNullOrEmpty(dlg.TaskReminder) ? "none" : dlg.TaskReminder)})");
                    AppendBotMessage(
                        $"Task added! '{dlg.TaskTitle}' — {dlg.TaskDescription}.\n" +
                        (string.IsNullOrEmpty(dlg.TaskReminder)
                            ? "No reminder set."
                            : $"🔔 Reminder set for: {dlg.TaskReminder}.") +
                        " Would you like to add another task?");
                    RefreshTaskGrid();
                    lblStatus.Text = $"Chatting as: {_userName}  |  Task #{id} added";
                }
                catch (Exception ex)
                {
                    AppendBotMessage($"⚠ Could not save task: {ex.Message}");
                }
            }
        }

        private void BtnCompleteTask_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to mark as complete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var task = (CyberTask)dgvTasks.SelectedRows[0].DataBoundItem;
            try
            {
                DatabaseManager.CompleteTask(task.Id);
                _log.Log($"Task completed: '{task.Title}'");
                AppendBotMessage($"✅ Task '{task.Title}' marked as completed!");
                RefreshTaskGrid();
            }
            catch (Exception ex) { AppendBotMessage($"⚠ Error: {ex.Message}"); }
        }

        private void BtnDeleteTask_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var task = (CyberTask)dgvTasks.SelectedRows[0].DataBoundItem;
            var confirm = MessageBox.Show($"Delete task '{task.Title}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    DatabaseManager.DeleteTask(task.Id);
                    _log.Log($"Task deleted: '{task.Title}'");
                    AppendBotMessage($"🗑 Task '{task.Title}' deleted.");
                    RefreshTaskGrid();
                }
                catch (Exception ex) { AppendBotMessage($"⚠ Error: {ex.Message}"); }
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // ACTIVITY LOG — Task 4
        // ─────────────────────────────────────────────────────────────────────
        private void ShowActivityLog()
        {
            AppendBotMessage(_log.GetSummary());
            _log.Log("User viewed activity log via sidebar");
        }

        // ─────────────────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────────────────
        private void SendTopic(string topic)
        {
            txtInput.Text = topic;
            SendMessage();
        }

        private void BtnSend_Click(object sender, EventArgs e) => SendMessage();

        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        }
    }
}
