using System;
using System.Windows.Forms;
using WinFormsApp1.presentacion;

namespace company
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMenu()); // Formulario principal
        }
    }
}