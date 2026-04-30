using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JogoVelha
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void jogada()
        {
            if (TXTjogada.Text == "1")
            {
                LBLdes.Text = TXTj1.Text;
                TXTjogada.Text = "2";
            }
            else
            {
                LBLdes.Text = TXTj2.Text;
                TXTjogada.Text = "1";
            }



        }

        private void BTN7_Click(object sender, EventArgs e)
        {
            jogada();
            BTN7.Text = LBLdes.Text;
            BTN7.Enabled = false;
            Verificar();
        }

        private void BTN8_Click(object sender, EventArgs e)
        {
            jogada();
            BTN8.Text = LBLdes.Text;
            BTN8.Enabled = false;
            Verificar();
        }

        private void BTN9_Click(object sender, EventArgs e)
        {
            jogada();
            BTN9.Text = LBLdes.Text;
            BTN9.Enabled = false;
            Verificar();
        }

        private void BTN4_Click(object sender, EventArgs e)
        {
            jogada();
            BTN4.Text = LBLdes.Text;
            BTN4.Enabled = false;
            Verificar();
        }

        private void BTN5_Click(object sender, EventArgs e)
        {
            jogada();
            BTN5.Text = LBLdes.Text;
            BTN5.Enabled = false;
            Verificar();
        }

        private void BTN6_Click(object sender, EventArgs e)
        {
            jogada();
            BTN6.Text = LBLdes.Text;
            BTN6.Enabled = false;
            Verificar();
        }

        private void BTN1_Click(object sender, EventArgs e)
        {
            jogada();
            BTN1.Text = LBLdes.Text;
            BTN1.Enabled = false;
            Verificar();
        }

        private void BTN2_Click(object sender, EventArgs e)
        {
            jogada();
            BTN2.Text = LBLdes.Text;
            BTN2.Enabled = false;
            Verificar();
        }

        private void BTN3_Click(object sender, EventArgs e)
        {
            jogada();
            BTN3.Text = LBLdes.Text;
            BTN3.Enabled = false;
            Verificar();
        }

        private void BTNreset_Click(object sender, EventArgs e)
        {
            Limpar();
            Libera();
            TXTjogada.Text = "1";
            TXTvelha.Text = "0";
        }

        private void Libera() 
        { 
            BTN1.Enabled = true;
            BTN2.Enabled = true;
            BTN3.Enabled = true;
            BTN4.Enabled = true;
            BTN5.Enabled = true;
            BTN6.Enabled = true;
            BTN7.Enabled = true;
            BTN8.Enabled = true;
            BTN9.Enabled = true;
        }

        private void Bloquear() 
        {
            BTN1.Enabled = false;
            BTN2.Enabled = false;
            BTN3.Enabled = false;
            BTN4.Enabled = false;
            BTN5.Enabled = false;
            BTN6.Enabled = false;
            BTN7.Enabled = false;
            BTN8.Enabled = false;
            BTN9.Enabled = false;
        }

        private void Limpar() 
        {
            BTN1.Text = "";
            BTN2.Text = "";
            BTN3.Text = "";
            BTN4.Text = "";
            BTN5.Text = "";
            BTN6.Text = "";
            BTN7.Text = "";
            BTN8.Text = "";
            BTN9.Text = "";
        }

        private void Verificar()
        {
           TXTvelha.Text = Convert.ToString(Convert.ToInt16(TXTvelha.Text ) + 1 );
            string ganhou;
            ganhou = "Não";
            if (BTN7.Text == BTN8.Text && BTN8.Text == BTN9.Text && BTN7.Text != "")
            {
                ganhou = "sim";
            }

            else if (BTN4.Text == BTN5.Text && BTN5.Text == BTN6.Text && BTN4.Text != "")
            {
                ganhou = "sim";
            }

            else if (BTN1.Text == BTN2.Text && BTN2.Text == BTN3.Text && BTN1.Text != "")
            {
                ganhou = "sim";
            }

            else if (BTN7.Text == BTN4.Text && BTN4.Text == BTN1.Text && BTN7.Text != "")
            {
                ganhou = "sim";
            }

            else if (BTN8.Text == BTN5.Text && BTN5.Text == BTN2.Text && BTN8.Text != "")
            {
                ganhou = "sim";
            }

            else if (BTN9.Text == BTN6.Text && BTN6.Text == BTN3.Text && BTN9.Text != "")
            {
                ganhou = "sim";
            }

            else if (BTN7.Text == BTN5.Text && BTN5.Text == BTN3.Text && BTN7.Text != "")
            {
                ganhou = "sim";
            }

            else if (BTN9.Text == BTN5.Text && BTN5.Text == BTN1.Text && BTN9.Text != "")
            {
                ganhou = "sim";
            }

            if (ganhou == "sim")
            {
                MessageBox.Show("Victory!");
                Bloquear();
            }

            else if (TXTvelha.Text == "9")
            {
                MessageBox.Show("Velha! Ninguém venceu!");
            }

        }

      

        private void BTN6_Click_1(object sender, EventArgs e)
        {
            jogada();
            BTN6.Text = LBLdes.Text;
            BTN6.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
