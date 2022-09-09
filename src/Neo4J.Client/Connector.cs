using Neo4j.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4J.Client;

internal class Connector : IDisposable
{

    private bool _disposed = false;
    private readonly IDriver _driver;

    ~Connector() => Dispose(false);

    public Connector(string uri, string user, string password)
    {
        _driver = GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));
    }

    public void AddEvent(string eventName)
    {
        using (var session = _driver.Session())
        {
            var @event = session.WriteTransaction(tx =>
            {
                var result = tx.Run("CREATE (a:Event) " +
                                    "SET a.title = $eventName " +
                                    "RETURN a.title + ', from node ' + id(a)",
                    new { eventName });

                return result.Single()[0].As<string>();
            });

            Console.WriteLine(@event);
        }
    }

    public void AddSurveyToEvent(string eventTitle, int versionId)
    {
        using (var session = _driver.Session())
        {
            var linkEventToSurvey = session.WriteTransaction(tx =>
            {
                var result = tx.Run("MATCH (a:Event), (b:Version) " +
                                    "WHERE a.title = $eventTitle AND id(b) = $versionId " +
                                    "CREATE(b)-[:CONSUMED_BY]->(a) " +
                                    "RETURN a,b",
                    new { eventTitle, versionId });

                return result.Single()[0].As<string>();
            });

            Console.WriteLine(linkEventToSurvey);
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            _driver?.Dispose();
        }

        _disposed = true;
    }

}
