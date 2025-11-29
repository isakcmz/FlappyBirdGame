using System.Data.Sql;
using System.Data.SqlClient;


namespace FlappyBird
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=LAPTOP-SPG6ILB4\\SQLEXPRESS;Initial Catalog=FlappyBird;Integrated Security=True");


        int engelhizi = 5;
        int gravity = 8;
        int score;

        public void timer1_Tick(object sender, EventArgs e)
        {
            Random rastgele = new Random();
            int x, y;

            labelScore.Text = score.ToString();

            pictureBoxKus.Top += gravity;
            pictureBoxEngelAlt.Left -= engelhizi;
            pictureBoxEngelUst.Left -= engelhizi;

            if (pictureBoxEngelAlt.Left < -56)
            {
                pictureBoxEngelAlt.Left = 500;
                x = rastgele.Next(60, 280);
                y = 308 - x;
                pictureBoxEngelUst.Height = x;
                pictureBoxEngelAlt.Height = y;
                pictureBoxEngelUst.Left = 500;
                pictureBoxEngelAlt.Top = pictureBoxEngelUst.Bottom + 150;

                score++;

            }


            if (pictureBoxKus.Bounds.IntersectsWith(pictureBoxEngelAlt.Bounds) || pictureBoxKus.Bounds.IntersectsWith(pictureBoxEngelUst.Bounds) || pictureBoxKus.Bounds.IntersectsWith(pictureBoxZemin.Bounds) || pictureBoxKus.Top <= 3)
            {
                gameOver();
            }


            if (score >= 5)
            {
                engelhizi = 7;
            }

            if (score >= 10)
            {
                engelhizi = 10;
            }

            if (score >= 15)
            {
                engelhizi = 12;
            }

        }




        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 8;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -8;
            }
        }




        private void gameOver()
        {
            timer1.Stop();
            labelGameOver.Visible = true;

            pictureBoxOyna.Visible = true;
            label2.Visible = true;
            labelEniyiSkor.Visible = true;

            baglanti.Open();
            SqlCommand komut1 = new SqlCommand("INSERT INTO SkorTablosu (Skor) VALUES (@pskor)", baglanti);
            komut1.Parameters.AddWithValue("@pskor", score);
            komut1.ExecuteNonQuery();
            baglanti.Close();

            eniyiSkor();

        }

        void eniyiSkor()
        {
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("SELECT MAX(Skor) AS enYuksekSkor FROM SkorTablosu", baglanti);
            SqlDataReader oku = komut2.ExecuteReader();
            if (oku.Read())
            {
                labelEniyiSkor.Text = oku["enYuksekSkor"].ToString();
            }
            baglanti.Close();


        }


        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void pictureBoxOyna_Click(object sender, EventArgs e)
        {
            pictureBoxOyna.Visible = false;
            score = 0;
            label1.Visible = true;
            labelScore.Visible = true;
            labelGameOver.Visible = false;
            engelhizi = 5;
            label2.Visible = false;
            labelEniyiSkor.Visible = false;

            pictureBoxKus.Location = new Point(23, 78);
            pictureBoxEngelUst.Size = new Size(53, 150);
            pictureBoxEngelAlt.Size = new Size(53, 150);
            pictureBoxEngelUst.Location = new Point(348, 0);
            pictureBoxEngelAlt.Location = new Point(348, 308);

            timer1.Start();
        }

        
    }
}