using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ProyectoPrograII
{
    public static class ValidationHelpers
    {
        public class Fail
        {
            public Control Control { get; set; }
            public string Message { get; set; }
        }

        public static List<Fail> Fails = new List<Fail>();

        public static void Reset() => Fails.Clear();

        private static string GetText(Control ctl) => ctl?.Text?.Trim() ?? string.Empty;

        public static void Require(Control ctl, string label)
        {
            if (string.IsNullOrWhiteSpace(GetText(ctl)))
                Fails.Add(new Fail { Control = ctl, Message = $"{label} es obligatorio." });
        }

        public static void MaxLen(Control ctl, int max, string label)
        {
            if (GetText(ctl).Length > max)
                Fails.Add(new Fail { Control = ctl, Message = $"{label} no debe exceder {max} caracteres." });
        }

        public static void RequireInt(Control ctl, string label, bool allowZero = false, int min = int.MinValue)
        {
            var t = GetText(ctl);
            if (!int.TryParse(t, out var n))
            {
                Fails.Add(new Fail { Control = ctl, Message = $"{label} debe ser un número entero válido." });
                return;
            }

             if (min != int.MinValue)
            {
                if (n < min)
                    Fails.Add(new Fail { Control = ctl, Message = $"{label} debe ser ≥ {min}." });
            }
            else if (!allowZero && n <= 0)
            {
                Fails.Add(new Fail { Control = ctl, Message = $"{label} debe ser > 0." });
            }
        }

        public static void RequireDecimal(Control ctl, string label, decimal min = 0m)
        {
            var t = GetText(ctl);
            if (!decimal.TryParse(t, out var d) || d < min)
                Fails.Add(new Fail { Control = ctl, Message = $"{label} debe ser numérico y >= {min}." });
        }

        public static void Email(Control ctl, string label)
        {
            var t = GetText(ctl);
            if (t.Length == 0) return;
            var ok = Regex.IsMatch(t, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!ok) Fails.Add(new Fail { Control = ctl, Message = $"{label} no tiene formato válido." });
        }

        public static void RequireCombo(object combo, string label)
        {
            if (combo is ComboBox cbo)
            {
                if (cbo.SelectedItem == null || cbo.SelectedIndex < 0)
                    Fails.Add(new Fail { Control = cbo, Message = $"Selecciona un valor para {label}." });
            }
            else if (combo is Krypton.Toolkit.KryptonComboBox kcbo)
            {
                if (kcbo.SelectedItem == null || kcbo.SelectedIndex < 0)
                    Fails.Add(new Fail { Control = kcbo, Message = $"Selecciona un valor para {label}." });
            }
        }

        public static bool Show(ErrorProvider ep, Control owner)
        {
            ep.Clear();
            if (Fails.Count == 0) return true;

            foreach (var f in Fails)
                ep.SetError(f.Control, f.Message);

            Fails[0].Control.Focus();
            return false;
        }

        public static void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        public static void DecimalOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            var ch = e.KeyChar;
            if (!char.IsDigit(ch) && ch != '.' && ch != ',')
            {
                e.Handled = true;
                return;
            }

            if ((ch == '.' || ch == ',') && sender is TextBoxBase tb)
            {
                if (tb.Text.Contains('.') || tb.Text.Contains(','))
                    e.Handled = true;
            }
        }
    }
}
