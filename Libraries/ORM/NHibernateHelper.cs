using NHibernate;
using NHibernate.Cfg;
using NHibernate.Mapping.ByCode;
using System;
using PTD;

public static class NHibernateHelper
{
    private static ISessionFactory _sessionFactory;

    private static ISessionFactory BuildSessionFactory()
    {
        try
        {
            var configuration = new Configuration();
            configuration.Configure("PTD.hbm.xml"); // Load NHibernate config from XML
            configuration.SetProperty(NHibernate.Cfg.Environment.ConnectionString, Variables.ConnectionString); // Use your global connection string

            var mapper = new ModelMapper();
            mapper.AddMappings(typeof(NHibernateHelper).Assembly.GetTypes()); // Auto-map entity classes

            var mapping = mapper.CompileMappingForAllExplicitlyAddedEntities();
            configuration.AddMapping(mapping);

            return configuration.BuildSessionFactory();
        }
        catch (Exception ex)
        {
            throw new Exception("NHibernate session factory initialization failed", ex);
        }
    }

    public static ISession OpenSession()
    {
        if (_sessionFactory == null)
        {
            _sessionFactory = BuildSessionFactory();
        }
        return _sessionFactory.OpenSession();
    }
}