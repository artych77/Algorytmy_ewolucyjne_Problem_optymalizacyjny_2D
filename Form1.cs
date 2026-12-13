using System;
using System.Drawing;
using System.Windows.Forms;

namespace Algorytmy_ewolucyjne_Problem_optymalizacyjny_2D
{
    public partial class Form1 : Form
    {
        private readonly Random los = new Random();

        private const int N = 4;
        private const int limitIteracji = 30;

        private const double inercja = 0.2;
        private const double globalne = 0.3;
        private const double lokalne = 0.3;

        private readonly double[,] pozycje = new double[N, 2];
        private readonly double[,] predkosci = new double[N, 2];
        private readonly double[,] najlepszeLokalne = new double[N, 2];
        private readonly double[] najlepszyGlobalny = new double[2];

        private int iteracja;
        private bool rozpoczeto;

        public Form1()
        {
            InitializeComponent();

            button1.Text = "Losuj";
            button2.Text = "Nastêpna";
            button2.Enabled = false;

            pictureBox1.BackColor = Color.White;
            pictureBox1.Paint += RysujWykres;
            pictureBox1.Resize += (s, e) => pictureBox1.Invalidate();

            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "Iteracja";
            dataGridView1.Columns[1].Name = "Cz¹stka";
            dataGridView1.Columns[2].Name = "x1";
            dataGridView1.Columns[3].Name = "x2";
            dataGridView1.Columns[4].Name = "F";

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.DefaultCellStyle.Format = "F4";

            dataGridView1.Columns[0].DefaultCellStyle.Format = "0";
            dataGridView1.Columns[1].DefaultCellStyle.Format = "0";

            foreach (DataGridViewColumn kolumna in dataGridView1.Columns)
                kolumna.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private double Funkcja(double x1, double x2)
        {
            return Math.Sin(x1 * 0.05)
                + Math.Sin(x2 * 0.05)
                + 0.4 * Math.Sin(x1 * 0.15) * Math.Sin(x2 * 0.15);
        }

        // Losowanie pocz¹tkowego po³o¿enia cz¹stek.
        private void button1_Click(object sender, EventArgs e)
        {
            iteracja = 0;

            for (int j = 0; j < N; j++)
            {
                for (int i = 0; i < 2; i++)
                {
                    pozycje[j, i] = los.NextDouble() * 100;
                    predkosci[j, i] = 0;
                    najlepszeLokalne[j, i] = pozycje[j, i];
                }
            }

            najlepszyGlobalny[0] = pozycje[0, 0];
            najlepszyGlobalny[1] = pozycje[0, 1];

            AktualizujNajlepsze();

            rozpoczeto = true;
            button2.Enabled = true;
            dataGridView1.Rows.Clear();

            ZapiszWynik();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (!rozpoczeto || iteracja >= limitIteracji) return;

            for (int j = 0; j < N; j++)
            {
                double rndGlobalne = los.NextDouble();
                double rndLokalne = los.NextDouble();

                for (int i = 0; i < 2; i++)
                {
                    predkosci[j, i] =
                        inercja * predkosci[j, i]
                        + globalne * rndGlobalne
                            * (najlepszyGlobalny[i] - pozycje[j, i])
                        + lokalne * rndLokalne
                            * (najlepszeLokalne[j, i] - pozycje[j, i]);

                    pozycje[j, i] += predkosci[j, i];

                    if (pozycje[j, i] < 0 || pozycje[j, i] > 100)
                    {
                        pozycje[j, i] = Math.Max(
                            0, Math.Min(100, pozycje[j, i]));

                        predkosci[j, i] = 0;
                    }
                }
            }

            AktualizujNajlepsze();

            iteracja++;
            button2.Enabled = iteracja < limitIteracji;

            ZapiszWynik();
        }

        private void AktualizujNajlepsze()
        {
            for (int j = 0; j < N; j++)
            {
                double ocena = Funkcja(
                    pozycje[j, 0], pozycje[j, 1]);

                double ocenaLokalna = Funkcja(
                    najlepszeLokalne[j, 0], najlepszeLokalne[j, 1]);

                if (ocena > ocenaLokalna)
                {
                    najlepszeLokalne[j, 0] = pozycje[j, 0];
                    najlepszeLokalne[j, 1] = pozycje[j, 1];
                }

                double ocenaGlobalna = Funkcja(
                    najlepszyGlobalny[0], najlepszyGlobalny[1]);

                if (ocena > ocenaGlobalna)
                {
                    najlepszyGlobalny[0] = pozycje[j, 0];
                    najlepszyGlobalny[1] = pozycje[j, 1];
                }
            }
        }

        private void ZapiszWynik()
        {
            for (int j = 0; j < N; j++)
            {
                dataGridView1.Rows.Add(
                    iteracja,
                    j + 1,
                    pozycje[j, 0],
                    pozycje[j, 1],
                    Funkcja(pozycje[j, 0], pozycje[j, 1]));
            }

            dataGridView1.FirstDisplayedScrollingRowIndex =
                dataGridView1.Rows.Count - N;

            double najlepszaWartosc = Funkcja(
                najlepszyGlobalny[0], najlepszyGlobalny[1]);

            Text = $"PSO — iteracja {iteracja}, najlepsze F = {najlepszaWartosc:F4}";

            pictureBox1.Invalidate();
        }

        private void RysujWykres(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            float bok = Math.Min(
                pictureBox1.ClientSize.Width - 80,
                pictureBox1.ClientSize.Height - 70);

            if (bok <= 0) return;

            Func<double, float> ekranX =
                x => 45 + (float)(x / 100.0) * bok;

            Func<double, float> ekranY =
                y => 20 + (float)((100 - y) / 100.0) * bok;

            for (int x1 = 0; x1 < 100; x1++)
            {
                for (int x2 = 0; x2 < 100; x2++)
                {
                    double wartosc = Funkcja(x1 + 0.5, x2 + 0.5);
                    double t = (wartosc + 2.4) / 4.8;

                    Color kolor = Color.FromArgb(
                        (int)(255 * t),
                        (int)(255 * t),
                        (int)(255 * (1 - t)));

                    using (var pedzel = new SolidBrush(kolor))
                    {
                        g.FillRectangle(
                            pedzel,
                            ekranX(x1),
                            ekranY(x2 + 1),
                            bok / 100f + 0.5f,
                            bok / 100f + 0.5f);
                    }
                }
            }

            g.DrawRectangle(Pens.Black, 45, 20, bok, bok);

            for (int i = 0; i <= 100; i += 20)
            {
                g.DrawString(i.ToString(), Font, Brushes.Black,
                    ekranX(i) - 10, 25 + bok);

                g.DrawString(i.ToString(), Font, Brushes.Black,
                    12, ekranY(i) - 8);
            }

            g.DrawString("x1", Font, Brushes.Black,
                50 + bok, 20 + bok);

            g.DrawString("x2", Font, Brushes.Black, 25, 2);

            if (!rozpoczeto) return;

            for (int j = 0; j < N; j++)
            {
                float x = ekranX(pozycje[j, 0]);
                float y = ekranY(pozycje[j, 1]);

                g.FillEllipse(Brushes.White, x - 5, y - 5, 10, 10);
                g.DrawEllipse(Pens.Black, x - 5, y - 5, 10, 10);

                g.DrawString((j + 1).ToString(),
                    Font, Brushes.Black, x + 6, y - 8);
            }

            float gx = ekranX(najlepszyGlobalny[0]);
            float gy = ekranY(najlepszyGlobalny[1]);

            using (var pioro = new Pen(Color.Red, 2))
            {
                g.DrawLine(pioro, gx - 7, gy - 7, gx + 7, gy + 7);
                g.DrawLine(pioro, gx - 7, gy + 7, gx + 7, gy - 7);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}