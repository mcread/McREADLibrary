using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Semaphore
    {

        public static bool IsAvailable(int semaphoreID, out string message, Session session = null)
        {
            bool retValue = false;
            message = string.Empty;

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            Semaphore semaphore = (Semaphore)session.GetObjectByKey(typeof(Semaphore), Convert.ToInt32(semaphoreID));
            if (semaphore != null)
                retValue = semaphore.IsFree;
            else
            {
                message = $"The resource is currently in use by pc with IP_Address {semaphore.IP_Address}";

            }
            return retValue;
        }

        public static string AcquireSemaphore(int semaphoreID, string username, string description, string ip_address, string mac_address, Session session = null)
        {
            string message = string.Empty;

            if (session != null)
            {
                //{ if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                Semaphore semaphore = (Semaphore)session.GetObjectByKey(typeof(Semaphore), Convert.ToInt32(semaphoreID));
                if (semaphore == null)
                { 
                semaphore = new Semaphore(session);
                    semaphore.IsFree = true;
                }
                if ( semaphore!=null)
                {
                    if (semaphore.IsFree)
                    {
                        semaphore.Username = username;
                        semaphore.Description = description;
                        semaphore.IP_Address = ip_address;
                        semaphore.MAC_Address = mac_address;
                        semaphore.TimeStarted = DateTime.Now;
                        semaphore.IsFree = false;
                        semaphore.Save();
                        semaphore.Reload();
                    }
                    else
                    {
                        message = $"The resource is currently in use by {semaphore.Username} in {semaphore.Description}";
                    }


                }
            }
            return message;

        }

        public static void ReleaseSemaphore(int semaphoreID, Session session = null)
        {
            if (session == null)
            {
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }            
            }
            Semaphore semaphore = (Semaphore)session.GetObjectByKey(typeof(Semaphore), Convert.ToInt32(semaphoreID));
            if (semaphore != null)
            {
                if (!semaphore.IsFree)
                {
                    semaphore.TimeFinished = DateTime.Now;
                    semaphore.IsFree = true;
                    semaphore.Save();
                    semaphore.Reload();
                }
            }
        }



    }

}
