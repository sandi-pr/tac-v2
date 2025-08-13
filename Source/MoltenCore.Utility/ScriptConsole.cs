using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace MoltenCore.Utility
{
    public class ScriptConsole
    {
        bool First = true;
        ScriptState<object> State { get; set; }
        public List<object> ReturnValues = new List<object>();
        public ScriptConsole()
        {

        }

        public async Task<object> EnterCommand(string code)
        {
            if(First)
            {
                First = false;
                State = await CSharpScript.RunAsync(code);
            }
            else
            {
                State = await State.ContinueWithAsync(code);
            }
            ReturnValues.Add(State.ReturnValue);
            return ReturnValues.Last();
        }
    }
}
