using DAL;
using System;

namespace BLL
{
    public class Backup_BLL
    {
        private Backup_Mapper Backup_Mapper = new Backup_Mapper();

        public void GenerarBackup(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                throw new Exception("La ruta del archivo no puede estar vacía.");

            Backup_Mapper.RealizarBackup(ruta);
        }

        public void RealizarRestore(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                throw new Exception("La ruta del archivo no puede estar vacía.");

            Backup_Mapper.RealizarRestore(ruta);
        }
    }
}
