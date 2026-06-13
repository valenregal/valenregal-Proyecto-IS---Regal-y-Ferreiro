using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BE;

namespace Servicios
{
    public class SessionManager
    {
        private SessionManager() { }
        private static SessionManager _session;

        public static SessionManager GetInstance ()
        {

            if (_session == null)
            {
                _session = new SessionManager();

                return _session;
            }
            else
            {
                return null;
            }
        }


        public static void LogOut()
        {

            if (_session != null)
            {
                _session = null;
            }
            else
            {
                throw new Exception("Sesión no iniciada");
            }
      
        }

    }
}