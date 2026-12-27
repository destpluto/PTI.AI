using NHibernate;
using System.Collections.Generic;
using PTD.ORM; // Ensure you reference the entity class

namespace PTD.BusinessObjects
{
    public static class BOUsers
    {
        public static List<User> GetByLastName(string lastName)
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.QueryOver<User>()
                              .Where(u => u.LastName == lastName)
                              .List() as List<User>;
            }
        }
    }
}