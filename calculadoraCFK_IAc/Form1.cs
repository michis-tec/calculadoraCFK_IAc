using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadoraCFK_IAc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lbCelsius_Click(object sender, EventArgs e)
        {

        }

        private void tbCelsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbFahrenheit_Click(object sender, EventArgs e)
        {

        }

        private void tbFahrenheit_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbKelvin_Click(object sender, EventArgs e)
        {

        }

        private void tbKelvin_TextChanged(object sender, EventArgs e)
        {

        }

        private void bnCalcular_Click(object sender, EventArgs e)
        {
            // Validar que solo haya un campo con valor
            int camposConValor = 0;
            if (!string.IsNullOrEmpty(tbCelsius.Text)) camposConValor++;
            if (!string.IsNullOrEmpty(tbFahrenheit.Text)) camposConValor++;
            if (!string.IsNullOrEmpty(tbKelvin.Text)) camposConValor++;

            if (camposConValor != 1)
            {
                MessageBox.Show("Por favor ingrese valor en solo un campo", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Conversión desde Celsius
                if (!string.IsNullOrEmpty(tbCelsius.Text))
                {
                    float celsius = float.Parse(tbCelsius.Text);
                    float fahrenheit = (celsius * 9f / 5f) + 32;
                    float kelvin = celsius + 273.15f;

                    tbFahrenheit.Text = fahrenheit.ToString("0.##");
                    tbKelvin.Text = kelvin.ToString("0.##");
                }
                // Conversión desde Fahrenheit
                else if (!string.IsNullOrEmpty(tbFahrenheit.Text))
                {
                    float fahrenheit = float.Parse(tbFahrenheit.Text);
                    float celsius = (fahrenheit - 32) * 5f / 9f;
                    float kelvin = celsius + 273.15f;

                    tbCelsius.Text = celsius.ToString("0.##");
                    tbKelvin.Text = kelvin.ToString("0.##");
                }
                // Conversión desde Kelvin
                else if (!string.IsNullOrEmpty(tbKelvin.Text))
                {
                    float kelvin = float.Parse(tbKelvin.Text);
                    float celsius = kelvin - 273.15f;
                    float fahrenheit = (celsius * 9f / 5f) + 32;

                    tbCelsius.Text = celsius.ToString("0.##");
                    tbFahrenheit.Text = fahrenheit.ToString("0.##");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor ingrese valores numéricos válidos", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar todos los campos
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
