using System.Dynamic;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using Newtonsoft.Json;

namespace UnitTests;

public class UnitTest1
{
    [Fact]
    public void TestExpandoMapper()
    {
        var doc = new Attachment();
        var logic = new EntityLogic(doc, null);
        var ob = new ExpandoObject() as dynamic;
        ob.Att = new { Id = "53205f6c-dada-4dd7-be36-9467fd6653f2" };
        string json = JsonConvert.SerializeObject(ob);

        ExpandoObject eo = JsonConvert.DeserializeObject<ExpandoObject>(json);
         logic.UpdateModel2(eo);
    }
}