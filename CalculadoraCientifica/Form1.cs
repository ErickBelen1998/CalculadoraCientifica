using NCalc; // Importante: para usar la librería NCalc
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraCientifica
{
    public partial class Form1 : Form
    {
        // Variable para controlar si el display debe limpiarse 
        // antes de escribir un nuevo número (ej. después de presionar '=')
        private bool limpiarDisplay = false;

        public Form1()
        {
            InitializeComponent();
        }

        // --- Evento Global para la mayoría de botones ---
        // (Números, +, -, *, /, .)
        // También maneja '(' y ')'
        private void btn_Click_Global(object sender, EventArgs e)
        {
            // Convertimos 'sender' al botón que fue presionado
            Button boton = (Button)sender;

            // Si el display solo muestra "0" o si se debe limpiar, lo reiniciamos
            if (txtDisplay.Text == "0" || limpiarDisplay)
            {
                txtDisplay.Text = "";
                limpiarDisplay = false;
            }

            // Añadimos el texto del botón presionado (ej. "7", "+", "(", ")")
            txtDisplay.Text += boton.Text;
        }

        // --- Eventos de Control ---

        private void btnC_Click(object sender, EventArgs e)
        {
            // 'C' (Clear) resetea todo a 0
            txtDisplay.Text = "0";
            limpiarDisplay = false;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            // 'CE' (Clear Entry) también resetea a 0 en esta implementación simple
            txtDisplay.Text = "0";
            limpiarDisplay = false;
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                // Borra el último caracter
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                // Si solo queda un caracter, lo resetea a "0"
                txtDisplay.Text = "0";
            }
        }

        // --- Evento Principal de Cálculo (=) ---

        private void btnIgual_Click(object sender, EventArgs e) // 'e' (EventArgs) ya existe aquí
        {
            try
            {
                string expresion = txtDisplay.Text;

                expresion = expresion.Replace("sin", "Sin")
                                     .Replace("cos", "Cos")
                                     .Replace("tan", "Tan")
                                     .Replace("log", "Log10")
                                     .Replace("ln", "Log")
                                     .Replace("sqrt", "Sqrt");

                // SOLUCIÓN A AMBOS ERRORES:
                // 1. Usamos "NCalc.Expression" para ser explícitos (resuelve ambigüedad)
                // 2. Usamos "expr" en lugar de "e" (resuelve nombre duplicado)
                NCalc.Expression expr = new NCalc.Expression(expresion);

                // Asegúrate de usar "expr" en las siguientes líneas también:
                expr.Parameters["Pi"] = Math.PI;

                var resultado = expr.Evaluate(); // Usamos "expr" aquí

                txtDisplay.Text = resultado.ToString();
                limpiarDisplay = true;
            }
            catch (Exception ex)
            {
                txtDisplay.Text = "Error Sintaxis";
                limpiarDisplay = true;
            }
        }


        // --- Eventos para Funciones Científicas ---
        // Estos botones escriben la función y un paréntesis de apertura

        private void EscribirFuncion(string funcion)
        {
            if (txtDisplay.Text == "0" || limpiarDisplay)
            {
                txtDisplay.Text = funcion + "(";
                limpiarDisplay = false;
            }
            else
            {
                txtDisplay.Text += funcion + "(";
            }
        }

        private void btnSin_Click(object sender, EventArgs e)
        {
            EscribirFuncion("sin");
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            EscribirFuncion("cos");
        }

        private void btnTan_Click(object sender, EventArgs e)
        {
            EscribirFuncion("tan");
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            EscribirFuncion("log"); // Base 10
        }

        private void btnLn_Click(object sender, EventArgs e)
        {
            EscribirFuncion("ln"); // Natural
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            EscribirFuncion("sqrt"); // Raíz cuadrada
        }

        // El botón de potencia (^) se maneja en el 'btn_Click_Global'
        // porque solo añade el caracter '^'.
        private void btnPow_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text != "0" && !limpiarDisplay)
            {
                txtDisplay.Text += "^";
            }
        }
    }
}