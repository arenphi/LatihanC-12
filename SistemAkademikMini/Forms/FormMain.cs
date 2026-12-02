using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemAkademikMini.Utils;

namespace SistemAkademikMini.Forms
{
    public class FormMain : Form
    {
        public bool IsLogout { get; private set; } = false;

        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;

        private ToolStripMenuItem menuMaster;
        private ToolStripMenuItem menuJurusan;
        private ToolStripMenuItem menuMahasiswa;
        private ToolStripMenuItem menuMataKuliah;
        private ToolStripMenuItem menuKelolaPengguna;
        private ToolStripMenuItem menuNilai;

        // Menu Tema saling eksklusif (Latihan C Soal 2)
        private ToolStripMenuItem itemTemaTerang;
        private ToolStripMenuItem itemTemaGelap;
        private ToolStripMenuItem itemTemaBiru;

        private ToolStripButton btnToolJurusan;
        private ToolStripButton btnToolMahasiswa;
        private ToolStripButton btnToolMataKuliah;
        private ToolStripButton btnToolNilai;

        private ToolStripStatusLabel lblStatusUser;
        private ToolStripStatusLabel lblStatusDb;
        private ToolStripStatusLabel lblStatusClock;
        private System.Windows.Forms.Timer clockTimer;

        // Fitur Auto-Logout 5 menit idle (Latihan C Soal 5)
        private readonly IdleActivityFilter _idleFilter = new IdleActivityFilter();
        private System.Windows.Forms.Timer _idleCheckTimer;
        private DateTime _lastActivityTime = DateTime.Now;
        private bool _isWarningShowing = false;
        private const int IdleTimeoutSeconds = 300; // 5 menit

        public FormMain()
        {
            InitializeUI();
            ApplyRolePermissions();
            InitializeIdleMonitor();
            SetTheme("Terang");
        }

        private void InitializeUI()
        {
            this.Text = "Sistem Akademik Mini - MDI Dashboard";
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
            this.Font = new Font("Segoe UI", 9.5f);

            // 1. MenuStrip dengan Shortcut Keys
            menuStrip = new MenuStrip();

            var menuAkun = new ToolStripMenuItem("&Akun");
            var itemGantiPassword = new ToolStripMenuItem("Ganti &Password...", null, (s, e) =>
            {
                using (var dlg = new FormGantiPassword()) dlg.ShowDialog(this);
            })
            {
                ShortcutKeys = Keys.Control | Keys.P
            };
            var itemGantiUser = new ToolStripMenuItem("&Ganti Pengguna", null, (s, e) => DoLogout())
            {
                ShortcutKeys = Keys.Control | Keys.L
            };
            var itemKeluar = new ToolStripMenuItem("&Keluar", null, (s, e) => this.Close())
            {
                ShortcutKeys = Keys.Control | Keys.Q
            };
            menuAkun.DropDownItems.AddRange(new ToolStripItem[]
            {
                itemGantiPassword, itemGantiUser, new ToolStripSeparator(), itemKeluar
            });

            menuMaster = new ToolStripMenuItem("&Master Data");
            menuJurusan = new ToolStripMenuItem("Data &Jurusan", null, (s, e) => OpenJurusan())
            {
                ShortcutKeys = Keys.Control | Keys.D1
            };
            menuMahasiswa = new ToolStripMenuItem("Data &Mahasiswa", null, (s, e) => OpenMahasiswa())
            {
                ShortcutKeys = Keys.Control | Keys.D2
            };
            menuMataKuliah = new ToolStripMenuItem("Data Mata &Kuliah", null, (s, e) => OpenMataKuliah())
            {
                ShortcutKeys = Keys.Control | Keys.D3
            };
            menuKelolaPengguna = new ToolStripMenuItem("Kelola &Pengguna (Admin)", null, (s, e) => OpenKelolaPengguna())
            {
                ShortcutKeys = Keys.Control | Keys.U
            };
            menuMaster.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuJurusan, menuMahasiswa, menuMataKuliah, new ToolStripSeparator(), menuKelolaPengguna
            });

            var menuAkademik = new ToolStripMenuItem("A&kademik");
            menuNilai = new ToolStripMenuItem("Input && Kelola &Nilai", null, (s, e) => OpenNilai())
            {
                ShortcutKeys = Keys.Control | Keys.N
            };
            menuAkademik.DropDownItems.Add(menuNilai);

            // Menu Tampilan -> Tema (Terang / Gelap / Biru) saling eksklusif
            var menuTampilan = new ToolStripMenuItem("&Tampilan");
            var menuTema = new ToolStripMenuItem("&Tema");
            itemTemaTerang = new ToolStripMenuItem("Terang", null, (s, e) => SetTheme("Terang")) { Checked = true };
            itemTemaGelap = new ToolStripMenuItem("Gelap", null, (s, e) => SetTheme("Gelap"));
            itemTemaBiru = new ToolStripMenuItem("Biru", null, (s, e) => SetTheme("Biru"));
            menuTema.DropDownItems.AddRange(new ToolStripItem[] { itemTemaTerang, itemTemaGelap, itemTemaBiru });
            menuTampilan.DropDownItems.Add(menuTema);

            var menuJendela = new ToolStripMenuItem("&Jendela");
            var itemCascade = new ToolStripMenuItem("&Cascade", null, (s, e) => this.LayoutMdi(MdiLayout.Cascade))
            {
                ShortcutKeys = Keys.F5
            };
            var itemTileH = new ToolStripMenuItem("Tile &Horizontal", null, (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal))
            {
                ShortcutKeys = Keys.F6
            };
            var itemTileV = new ToolStripMenuItem("Tile &Vertical", null, (s, e) => this.LayoutMdi(MdiLayout.TileVertical))
            {
                ShortcutKeys = Keys.F7
            };
            var itemCloseAll = new ToolStripMenuItem("&Tutup Semua", null, (s, e) =>
            {
                foreach (Form child in this.MdiChildren) child.Close();
            })
            {
                ShortcutKeys = Keys.Control | Keys.W
            };
            menuJendela.DropDownItems.AddRange(new ToolStripItem[]
            {
                itemCascade, itemTileH, itemTileV, new ToolStripSeparator(), itemCloseAll
            });

            var menuBantuan = new ToolStripMenuItem("&Bantuan");
            var itemTentang = new ToolStripMenuItem("&Tentang Aplikasi", null, (s, e) =>
            {
                using (var dlg = new FormTentang()) dlg.ShowDialog(this);
            })
            {
                ShortcutKeys = Keys.F1
            };
            menuBantuan.DropDownItems.Add(itemTentang);

            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                menuAkun, menuMaster, menuAkademik, menuTampilan, menuJendela, menuBantuan
            });
            this.MainMenuStrip = menuStrip;

            // 2. ToolStrip Akses Cepat
            toolStrip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(5, 3, 5, 3) };
            btnToolJurusan = new ToolStripButton("Jurusan", null, (s, e) => OpenJurusan());
            btnToolMahasiswa = new ToolStripButton("Mahasiswa", null, (s, e) => OpenMahasiswa());
            btnToolMataKuliah = new ToolStripButton("Mata Kuliah", null, (s, e) => OpenMataKuliah());
            btnToolNilai = new ToolStripButton("Input Nilai", null, (s, e) => OpenNilai());
            var btnToolLogout = new ToolStripButton("Ganti Pengguna", null, (s, e) => DoLogout());

            toolStrip.Items.AddRange(new ToolStripItem[]
            {
                btnToolJurusan, btnToolMahasiswa, btnToolMataKuliah,
                new ToolStripSeparator(),
                btnToolNilai,
                new ToolStripSeparator(),
                btnToolLogout
            });

            // 3. StatusStrip (Pengguna aktif & Jam)
            statusStrip = new StatusStrip();
            string userText = SessionManager.IsLoggedIn
                ? $"Pengguna Aktif: {SessionManager.CurrentUser.NamaLengkap} ({SessionManager.CurrentUser.Username}) | Peran: {SessionManager.CurrentUser.Role}"
                : "Pengguna: -";

            lblStatusUser = new ToolStripStatusLabel(userText) { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            lblStatusDb = new ToolStripStatusLabel("DB: MySQL XAMPP") { BorderSides = ToolStripStatusLabelBorderSides.Left };
            lblStatusClock = new ToolStripStatusLabel(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"))
            {
                BorderSides = ToolStripStatusLabelBorderSides.Left
            };

            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusUser, lblStatusDb, lblStatusClock });

            this.Controls.Add(toolStrip);
            this.Controls.Add(menuStrip);
            this.Controls.Add(statusStrip);

            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) => lblStatusClock.Text = DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
            clockTimer.Start();

            this.FormClosing += FormMain_FormClosing;
            this.FormClosed += (s, e) =>
            {
                Application.RemoveMessageFilter(_idleFilter);
                _idleCheckTimer?.Stop();
            };
        }

        private void SetTheme(string tema)
        {
            itemTemaTerang.Checked = tema == "Terang";
            itemTemaGelap.Checked = tema == "Gelap";
            itemTemaBiru.Checked = tema == "Biru";

            Color mdiColor;
            Color statusBack;
            Color statusFore;

            switch (tema)
            {
                case "Gelap":
                    mdiColor = Color.FromArgb(40, 44, 52);
                    statusBack = Color.FromArgb(28, 31, 38);
                    statusFore = Color.WhiteSmoke;
                    break;
                case "Biru":
                    mdiColor = Color.FromArgb(214, 230, 248);
                    statusBack = Color.FromArgb(24, 42, 68);
                    statusFore = Color.White;
                    break;
                default: // Terang
                    mdiColor = SystemColors.AppWorkspace;
                    statusBack = SystemColors.Control;
                    statusFore = SystemColors.ControlText;
                    break;
            }

            var mdiClient = this.Controls.OfType<MdiClient>().FirstOrDefault();
            if (mdiClient != null)
            {
                mdiClient.BackColor = mdiColor;
            }

            statusStrip.BackColor = statusBack;
            statusStrip.ForeColor = statusFore;
            foreach (ToolStripItem item in statusStrip.Items)
            {
                item.ForeColor = statusFore;
            }
        }

        private void InitializeIdleMonitor()
        {
            _lastActivityTime = DateTime.Now;
            _idleFilter.UserActivityDetected += (s, e) =>
            {
                if (!_isWarningShowing)
                {
                    _lastActivityTime = DateTime.Now;
                }
            };
            Application.AddMessageFilter(_idleFilter);

            _idleCheckTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _idleCheckTimer.Tick += (s, e) =>
            {
                if (_isWarningShowing || IsLogout) return;

                double idleSeconds = (DateTime.Now - _lastActivityTime).TotalSeconds;
                if (idleSeconds >= IdleTimeoutSeconds)
                {
                    _isWarningShowing = true;
                    using (var warningDlg = new FormIdleWarning())
                    {
                        var result = warningDlg.ShowDialog(this);
                        if (result == DialogResult.OK)
                        {
                            IsLogout = true;
                            this.Close();
                            return;
                        }
                        else
                        {
                            _lastActivityTime = DateTime.Now;
                        }
                    }
                    _isWarningShowing = false;
                }
            };
            _idleCheckTimer.Start();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = SessionManager.IsAdmin;
            menuMaster.Visible = isAdmin;
            btnToolJurusan.Visible = isAdmin;
            btnToolMahasiswa.Visible = isAdmin;
            btnToolMataKuliah.Visible = isAdmin;
        }

        private void OpenSingleInstance<T>() where T : Form, new()
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            T newForm = new T { MdiParent = this };
            newForm.Show();
        }

        private void OpenJurusan()
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Akses ditolak. Menu ini khusus peran Admin.", "Hak Akses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenSingleInstance<FormJurusan>();
        }

        private void OpenMahasiswa()
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Akses ditolak. Menu ini khusus peran Admin.", "Hak Akses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenSingleInstance<FormMahasiswa>();
        }

        private void OpenMataKuliah()
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Akses ditolak. Menu ini khusus peran Admin.", "Hak Akses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenSingleInstance<FormMataKuliah>();
        }

        private void OpenKelolaPengguna()
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Akses ditolak. Menu ini khusus peran Admin.", "Hak Akses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenSingleInstance<FormKelolaPengguna>();
        }

        private void OpenNilai()
        {
            OpenSingleInstance<FormNilai>();
        }

        private void DoLogout()
        {
            var confirm = MessageBox.Show(
                "Ganti pengguna sekarang? Semua jendela aktif akan ditutup.",
                "Konfirmasi Ganti Pengguna",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                IsLogout = true;
                this.Close();
            }
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!IsLogout && e.CloseReason == CloseReason.UserClosing)
            {
                var confirm = MessageBox.Show(
                    "Apakah Anda yakin ingin keluar dari aplikasi?",
                    "Konfirmasi Keluar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
