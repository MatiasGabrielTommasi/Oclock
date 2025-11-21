namespace Oclock
{
    public partial class frmMain : Form
    {
        private Dictionary<Label, string> countryTimeZones;
        private System.Windows.Forms.Timer timer;
        private bool dragging = false;
        private int dragOffsetX;
        public frmMain()
        {
            try
            {
                InitializeComponent();
                BindTimeZones();
                CollapseForm(false);
                AttachMouseEvents(this);
                UpdateClocks(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Constructor", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindTimeZones()
        {
            try
            {
                countryTimeZones = new Dictionary<Label, string>
                {
                    { lblBrasil, "E. South America Standard Time" },  // Brasilia
                    { lblMexico, "Central Standard Time (Mexico)" },  // México
                    { lblCostaRica, "Central America Standard Time" }, // Costa Rica
                    { lblChile, "Pacific SA Standard Time" },         // Chile
                    { lblArgentina, "Argentina Standard Time" },      // Argentina
                    { lblEstadosUnidos, "Eastern Standard Time" },    // Estados Unidos (Este)
                    { lblAustralia, "AUS Eastern Standard Time" },    // Australia (Sydney)
                    { lblCanada, "Atlantic Standard Time" },           // Canadá (Nueva Escocia)
                    { lblAlemania, "W. Europe Standard Time" },       // Alemania (Berlín)
                    { lblDominicana, "SA Western Standard Time" },     // República Dominicana
                    { lblColombia, "SA Pacific Standard Time" },      // Colombia
                    { lblNicaragua, "Central America Standard Time" } // Nicaragua
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Bind Time Zones", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AttachMouseEvents(Control control)
        {
            try
            {
                control.MouseDown += Control_MouseDown;
                control.MouseMove += Control_MouseMove;
                control.MouseUp += Control_MouseUp;

                foreach (Control child in control.Controls)
                {
                    AttachMouseEvents(child);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Attach Mouse Events", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateClocks(object? s, EventArgs e)
        {
            try
            {
                if (timer == null)
                {
                    timer = new System.Windows.Forms.Timer { Interval = 1000 };
                    timer.Tick += UpdateClocks;
                    timer.Start();
                }

                DateTime nowInDominicanRepublic = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("SA Western Standard Time"));

                foreach (var entry in countryTimeZones)
                {
                    Label label = entry.Key;
                    string timeZoneId = entry.Value;

                    try
                    {
                        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
                        DateTime localTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, timeZone);

                        // Comparar la fecha con la de República Dominicana
                        if (localTime.Date < nowInDominicanRepublic.Date)
                        {
                            label.ForeColor = Color.Red; // Es de ayer
                        }
                        else if (localTime.Date > nowInDominicanRepublic.Date)
                        {
                            label.ForeColor = Color.Green; // Es de mañana
                        }
                        else
                        {
                            label.ForeColor = Color.FromArgb(226, 226, 226); // Mismo día, color normal
                        }

                        // Mostrar la hora en formato HH:mm
                        label.Text = $"{localTime:HH:mm}";
                    }
                    catch (TimeZoneNotFoundException)
                    {
                        label.Text = "Zona no encontrada";
                        label.ForeColor = Color.Gray;
                    }
                    catch (InvalidTimeZoneException)
                    {
                        label.Text = "Zona inválida";
                        label.ForeColor = Color.Gray;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update Clocks", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            try
            {
                base.OnLoad(e);
                CenterForm();
                CenterForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "On Load", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CenterForm()
        {
            try
            {
                var screen = Screen.PrimaryScreen.WorkingArea;

                this.Location = new Point(
                    (screen.Width - this.Width) / 2,
                    screen.Height - this.Height - 10
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Center Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Control_MouseDown(object? sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left)
                {
                    dragging = true;
                    dragOffsetX = e.X;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Control Mouse Down", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Control_MouseMove(object? sender, MouseEventArgs e)
        {
            try
            {
                if (dragging)
                {
                    int newLeft = this.Left + (e.X - dragOffsetX);
                    var screen = Screen.PrimaryScreen.WorkingArea;

                    if (newLeft < screen.Left)
                    {
                        newLeft = screen.Left;
                    }
                    else if (newLeft + this.Width > screen.Right)
                    {
                        newLeft = screen.Right - this.Width;
                    }

                    this.Left = newLeft;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Control Mouse Move", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Control_MouseUp(object? sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left)
                {
                    dragging = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Control Mouse Up", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFlags_Click(object sender, EventArgs e)
        {
            try
            {
                CollapseForm(Width < 300);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Flags Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CollapseForm(bool showFlags)
        {
            try
            {
                if (tlpContainer != null)
                {
                    btnFlags.Image = showFlags ? Resource.less_countries : Resource.more_countries;
                    int totalColumns = tlpContainer.ColumnCount - 1;
                    float formWidth = 5;
                    formWidth += tlpContainer.ColumnStyles[0].Width;
                    formWidth += tlpContainer.ColumnStyles[1].Width;
                    formWidth += tlpContainer.ColumnStyles[2].Width;
                    formWidth += tlpContainer.ColumnStyles[3].Width;
                    formWidth += tlpContainer.ColumnStyles[totalColumns].Width;
                    Width = Convert.ToInt32(formWidth);
                    CenterForm();

                    for (int i = 4; i <= totalColumns; i++)
                    {
                        if (i < totalColumns)
                        {
                            if (showFlags)
                                tlpContainer.ColumnStyles[i].Width = (i % 2 == 0) ? 38 : 45;
                            else
                                tlpContainer.ColumnStyles[i].Width = 0;

                            formWidth += tlpContainer.ColumnStyles[i].Width;
                        }
                    }

                    Width = Convert.ToInt32(formWidth);
                    tlpContainer.Invalidate();
                    CenterForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Collapse Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
