using Neo4j.Driver;

namespace Neo4J.Client;

internal class Program
{

    public static void Main()
    {
        using (var client = new Connector("bolt://localhost:7687", "neo4j", "test"))
        {
            //client.AddEvent("Innovation Day November 2022");
            client.AddSurveyToEvent("Innovation Day November 2022", 6);
        }
    }

}