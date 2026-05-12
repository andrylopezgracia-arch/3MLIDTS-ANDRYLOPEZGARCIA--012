using System;
using System.Collections.Generic;
using System;
using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace _3MLIDTS_ANDRYLOPEZGARCIA__012
{
    public partial class Form1 : Form
    {
        public SerialPort ArduinoPort { get; }

        public Form1()
        {
            InitializeComponent();
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM13";
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;

            this.btnConectar.Click += btnConectar_Click;
            this.btnDesconectar.Click += btnDesconectar_Click;
            this.btnLedOn.Click += btnLedOn_Click;
            this.btnLedOff.Click += btnLedOff_Click;
            this.btnServoOn.Click += btnServoOn_Click;
            this.btnServoOff.Click += btnServoOff_Click;
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = false;
            try
            {
                if (!ArduinoPort.IsOpen)
                    ArduinoPort.Open();

                lbConexion.Text = "CONECTADO";
                lbConexion.ForeColor = System.Drawing.Color.Lime;
                btnDesconectar.Enabled = true;
                btnLedOn.Enabled = true;
                btnLedOff.Enabled = true;
                btnServoOn.Enabled = true;
                btnServoOff.Enabled = true;

                MessageBox.Show("Conexión exitosa con Arduino", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Configure el puerto de comunicación correcto\nVerifique que el Arduino esté conectado",
                    "Error de COM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConectar.Enabled = true;
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;
            btnLedOn.Enabled = false;
            btnLedOff.Enabled = false;
            btnServoOn.Enabled = false;
            btnServoOff.Enabled = false;

            if (ArduinoPort.IsOpen)
                ArduinoPort.Close();

            lbConexion.Text = "DESCONECTADO";
            lbConexion.ForeColor = System.Drawing.Color.Red;
            lbEstado.Text = "Sin conexión";
        }

        private void btnLedOn_Click(object sender, EventArgs e)
        {
            if (!ArduinoPort.IsOpen)
            {
                MessageBox.Show("Primero debe conectarse al Arduino", "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ArduinoPort.Write("b");
                lbEstado.Text = "Último comando: LED ENCENDIDO";
                lbEstado.ForeColor = System.Drawing.Color.Lime;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar comando: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLedOff_Click(object sender, EventArgs e)
        {
            if (!ArduinoPort.IsOpen)
            {
                MessageBox.Show("Primero debe conectarse al Arduino", "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ArduinoPort.Write("a");
                lbEstado.Text = "Último comando: LED APAGADO";
                lbEstado.ForeColor = System.Drawing.Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar comando: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnServoOn_Click(object sender, EventArgs e)
        {
            if (!ArduinoPort.IsOpen)
            {
                MessageBox.Show("Primero debe conectarse al Arduino", "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ArduinoPort.Write("d");
                lbEstado.Text = "Último comando: SERVO MOVIÉNDOSE";
                lbEstado.ForeColor = System.Drawing.Color.Cyan;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar comando: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnServoOff_Click(object sender, EventArgs e)
        {
            if (!ArduinoPort.IsOpen)
            {
                MessageBox.Show("Primero debe conectarse al Arduino", "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ArduinoPort.Write("c");
                lbEstado.Text = "Último comando: SERVO DETENIDO";
                lbEstado.ForeColor = System.Drawing.Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar comando: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
