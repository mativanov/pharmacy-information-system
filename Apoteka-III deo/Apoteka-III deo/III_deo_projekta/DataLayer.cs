using System;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;

namespace III_deo_projekta
{
    internal class DataLayer
    {
        private static NHibernate.ISessionFactory factory = null;
        private static readonly object objLock = new object();

        public static NHibernate.ISession GetSession(string connectionString)
        {
            if (factory == null)
            {
                lock (objLock)
                {
                    if (factory == null)
                    {
                        factory = CreateSessionFactory(connectionString);
                    }
                }
            }

            return factory.OpenSession();
        }

        private static NHibernate.ISessionFactory CreateSessionFactory(string connectionString)
        {
            var cfg = OracleManagedDataClientConfiguration.Oracle10
                        .ShowSql()
                        .ConnectionString(c => c.Is(connectionString))
                        .ShowSql();

            return Fluently.Configure()
                .Database(cfg)
                .Mappings(m => m.FluentMappings.AddFromAssemblyOf<Mapiranja.DistributerMapiranje>())
                .ExposeConfiguration(cfg =>
                {
                    cfg.SetProperty("connection.autocommit", "true");
                })
                .BuildSessionFactory();
        }
    }
}
