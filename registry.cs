using Microsoft.Win32;
using System;

namespace WindowsUpdateControl
{
    public static class RegistryManager
    {
        // Ruta de la clave de politica oficial de Windows Update.
        private const string UpdateKeyPath =
            @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";git
        // 1 = los reinicios automaticos con sesion abierta estan pospuestos
        // 0 = el reinicio automatico esta permitido
        private const string ValueName = "NoAutoRebootWithLoggedOnUsers";

        // ACCION 1 — LEER: devuelve true si el posponimiento esta activado.
        // Esta lectura funciona tambien sin permiso de administrador.
        public static bool GetNoAutoRebootWithLoggedOnUsers()
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(UpdateKeyPath, false))
                {
                    if (key == null) return false;

                    var value = key.GetValue(ValueName);
                    return value != null && (int)value == 1;
                }
            }
            catch
            {
                // Si la clave no existe o no se puede leer, se interpreta
                // como "no pospuesto"; nunca se rompe la app por esto.
                return false;
            }
        }

        // ACCION 2 — ESCRIBIR: activa (true) o desactiva (false) el posponimiento.
        // Modificar HKLM requiere permiso de Administrador.
        public static void SetNoAutoRebootWithLoggedOnUsers(bool enabled)
        {
            try
            {
                using (var key = Registry.LocalMachine.CreateSubKey(UpdateKeyPath))
                {
                    if (key == null)
                        throw new Exception("No se pudo acceder a la clave del Registro.");

                    key.SetValue(
                        ValueName,
                        enabled ? 1 : 0,
                        RegistryValueKind.DWord);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Este es el "mensaje claro cuando faltan permisos", que pide
                // el Paso 2. La app lo muestra y NO se cierra.
                throw new Exception(
                    "Se requieren permisos de Administrador para cambiar el ajuste.\n" +
                    "Clic derecho en el .exe y elegi 'Ejecutar como administrador'.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar el Registro: " + ex.Message);
            }
        }
    }
}
