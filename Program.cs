using System;
using System.Windows.Forms;

namespace WindowsUpdateControl
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            try
            {
                // 1) Leer el estado actual (esta accion no necesita administrador).
                bool actual = RegistryManager.GetNoAutoRebootWithLoggedOnUsers();

                MessageBox.Show(
                    "Estado actual del ajuste en el Registro:\n\n" +
                    (actual
                        ? "POSPUESTO : el reinicio automatico queda pospuesto mientras hay sesion abierta."
                        : "NO POSPUESTO : Windows puede reiniciar solo tras una actualizacion.") +
                    "\n\nEn la siguiente ventana elegis que hacer:\n" +
                    "Sí = activar el posponimiento (escribe 1)\n" +
                    "No  = desactivar el posponimiento (escribe 0)\n" +
                    "Cancelar = no cambiar nada y salir.",
                    "Paso 2 - Prueba del Registro",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information);

                // 4) Volver a leer para confirmar que el Registro guardo el cambio.
                bool nuevo = RegistryManager.GetNoAutoRebootWithLoggedOnUsers();

                MessageBox.Show(
                    "Cambio aplicado.\n\nEstado que se vuelve a leer desde el Registro:\n\n" +
                    (nuevo
                        ? "POSPUESTO (valor 1): reinicio automatico pospuesto."
                        : "NO POSPUESTO (valor 0): reinicio automatico permitido.") +
                    "\n\nPara ver el valor crudo en Windows, abri CMD y ejecuta el reg query del LEEME.",
                    "Paso 2 - Resultado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Sin permiso de administrador (u otro error): mensaje claro
                MessageBox.Show(
                    "No se pudo escribir el ajuste.\n\n" + ex.Message +
                    "\n\nLa app sigue abierta: este es el mensaje claro que hay que lograr.",
                    "Paso 2 - Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
