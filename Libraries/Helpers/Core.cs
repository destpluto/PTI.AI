using System;
using System.Collections.Generic;

namespace PTD.Helpers
{
    public class Core
    {
        public static String GetTownshipFile()
        {

            return "";
        }
        public static bool Login(string email, string password)
        {
            bool isFound = false;
            /*
            bool isFound = false;
            List<PTI.ORM.BusinessObjects.BOUser> userCheck = new List<PTI.ORM.BusinessObjects.BOUser>();            
            if (userCheck.Count == 0)
                return false;
            else
                foreach (PTI.ORM.BusinessObjects.BOUser user in userCheck)
                {
                    if (user.Password == MD5Util.Md5HashString(password))
                    {
                        // set login key

                        // set cookievalue
                        isFound = true;
                    }
                }
            */
            return isFound;
        }

        /*
        public static PTI.ORM.BusinessObjects.BOUser CheckUser(string guid)
        {
            return new PTI.ORM.BusinessObjects.BOUser();
        }
        */
        ///Check if Database is locked with another load
    }
}
