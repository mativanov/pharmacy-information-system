using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NHibernate;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using II_deo_projekta_baze.Mapiranja;
using System.Windows.Forms;
using System.Configuration;

namespace II_deo_projekta_baze
{
    class DataLayer
    {
        private static ISessionFactory _sessionFactory;
        private static object objLock = new object();

        public static ISession GetSession()
        {
            if (_sessionFactory == null)
            {
                lock (objLock)
                {
                    if (_sessionFactory == null)
                        _sessionFactory = CreateSessionFactory();
                }
            }
            return _sessionFactory.OpenSession();
        }

        private static ISessionFactory CreateSessionFactory()
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["OracleConnectionString"]?.ConnectionString
                    ?? "Data Source=gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;User Id=S19425;Password=sifraProjekatDBApoteka$;";
                var cfg = OracleManagedDataClientConfiguration.Oracle10.ConnectionString(c => c.Is(connectionString));

                return Fluently.Configure().Database(cfg).ExposeConfiguration(config => {config.SetProperty(NHibernate.Cfg.Environment.ShowSql, "true");

                        config.SetProperty(NHibernate.Cfg.Environment.FormatSql, "true");
                    })
                    .Mappings(m => {
                        m.FluentMappings.AddFromAssemblyOf<ZaposleniMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<FarmaceutMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<MagacionerMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<TehnicarMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<MenadzerMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<ProdajnaJedinicaMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<ProizvodjacMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<LekMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<ZalihaMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<ReceptMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<RadnoVremeMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<RasporedRadaMapiranje>();
                        m.FluentMappings.AddFromAssemblyOf<ApotekarskaUstanovaMapiranje>();
                    })
                        .BuildSessionFactory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                throw;
            }
        }
    }
}
