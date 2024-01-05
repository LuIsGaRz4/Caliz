using System.Runtime.CompilerServices;

namespace Sistema.Inventarios.Utilities
{
    public static class Extensions
    {
        /// <summary>
        /// Extensión de método que verifica si el contenido de un TextBox está vacío o consiste solo en espacios en blanco.
        /// </summary>
        /// <param name="textBox">Instancia de TextBox a ser evaluada.</param>
        /// <returns>
        ///   <c>true</c> si el TextBox está vacío o contiene solo espacios en blanco; de lo contrario, <c>false</c>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TxtIsempty(this TextBox textBox)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Focus();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Verifica si el ComboBox está seleccionado en la posición 0 (el primer elemento).
        /// </summary>
        /// <param name="comboBox">Instancia del ComboBox que se evaluará.</param>
        /// <returns>
        ///   <c>true</c> si el ComboBox está seleccionado en la posición 0; de lo contrario, <c>false</c>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsSelectedAtPositionZero(this ComboBox comboBox)
        {
            return comboBox.SelectedIndex == 0;
        }

        /// <summary>
        /// Verifica si una cadena de texto es nula o está vacía.
        /// </summary>
        /// <param name="value">La cadena de texto a verificar.</param>
        /// <returns>true si la cadena es nula o está vacía, false en caso contrario.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Habilita o deshabilita una lista de botones.
        /// </summary>
        /// <param name="buttons">Lista de botones a habilitar o deshabilitar.</param>
        /// <param name="enable">True para habilitar los botones, False para deshabilitarlos.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EnableDisableButtons(this List<Button> buttons, bool enable)
        {
            foreach (var button in buttons)
            {
                button.Enabled = enable;
            }
        }

        /// <summary>
        /// Habilita o deshabilita una lista de textbox.
        /// </summary>
        /// <param name="buttons">Lista de textbox a habilitar o deshabilitar.</param>
        /// <param name="enable">True para habilitar los textbox, False para deshabilitarlos.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EnableDisableTextBox(this List<TextBox> textBoxes, bool enable)
        {
            foreach (var textBox in textBoxes)
            {
                textBox.Enabled = enable;
            }
        }

        /// <summary>
        /// Habilita o deshabilita una lista de combobox.
        /// </summary>
        /// <param name="buttons">Lista de combobox a habilitar o deshabilitar.</param>
        /// <param name="enable">True para habilitar los combobox, False para deshabilitarlos.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EnableDisableComboBox(this List<ComboBox> comboBoxes, bool enable)
        {
            foreach (var comboBox in comboBoxes)
            {
                comboBox.Enabled = enable;
            }
        }

        /// <summary>
        /// Habilita todos los controles deshabilitados dentro de un contenedor y sus subcontenedores.
        /// </summary>
        /// <param name="container">Contenedor que contiene los controles a habilitar.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EnableAllControls(this Control container)
        {
            foreach (Control control in container.Controls)
            {
                control.Enabled = true;

                if (control.HasChildren)
                {
                    // Si el control es un contenedor y tiene hijos, realiza una búsqueda recursiva
                    EnableAllControls(control);
                }
            }
        }

        /// <summary>
        /// Limpia el texto de todos los TextBox dentro del contenedor proporcionado y sus controles secundarios de forma recursiva.
        /// </summary>
        /// <param name="container">Contenedor que contiene los TextBox a limpiar.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ClearTextBoxes(this Control container)
        {
            foreach (Control control in container.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control.HasChildren)
                {
                    // Si el control es un contenedor y tiene hijos, realiza una búsqueda recursiva
                    ClearTextBoxes(control);
                }
            }
        }
    }
}