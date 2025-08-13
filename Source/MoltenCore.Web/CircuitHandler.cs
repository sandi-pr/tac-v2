using Microsoft.AspNetCore.Components.Server.Circuits;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MoltenCore.Web
{
    public class CircuitManager : CircuitHandler
    {
        public static int CircuitsCreated = 0;
        public static int ActiveCircuits = 0;
        private static List<TimeSpan> History = new List<TimeSpan>();
        public static TimeSpan AverageCircuitLifespan { get; set; }

        public class CircuitSession
        {
            public string Id { get; set; }
            public DateTime Started { get; set; }
            public DateTime Ended { get; set; }
            public TimeSpan Duration => Ended - Started;
            public static object _lock = new object();

            public CircuitSession(string circuit)
            {
                Id = circuit;
                Started = DateTime.Now;
                lock(_lock)
                {
                    CircuitsCreated++;
                    ActiveCircuits++;
                }
            }

            public void End()
            {
                Ended = DateTime.Now;
                lock (_lock)
                {
                    ActiveCircuits--;
                    History.Add(Duration);
                    if(History.Count > 100)
                    {
                        var diff = History.Count - 100;
                        History = History.Skip(diff).ToList();
                    }
                    var total = History.Sum(s => s.TotalSeconds);
                    var count = History.Count;
                    var avg = total / count;
                    AverageCircuitLifespan = TimeSpan.FromSeconds(avg);
                }
            }
        }

        public ConcurrentDictionary<string, CircuitSession> OpenCircuits = new ConcurrentDictionary<string, CircuitSession>();

        public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            OpenCircuits.TryAdd(circuit.Id, new CircuitSession(circuit.Id));
            return Task.CompletedTask;
        }

        public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            try
            {
                CircuitSession val = null;
                OpenCircuits.TryRemove(circuit.Id, out val);
                val?.End();
            }
            catch
            {
            }
            return Task.CompletedTask;
        }

        public int ConnectedCircuits => OpenCircuits.Count;
    }
}
