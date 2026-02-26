using QueueingSimulator.Core.Interfaces;
using QueueingSimulator.Core.Models;

namespace QueueingSimulator.Core.Services.SingleServer
{
    public class GG1Calculator : IQueueCalculator
    {
        public QueueResult Calculate(QueueInput input)
        {
            var result = new QueueResult();

            double λ = input.ArrivalRate;
            double μ = input.ServiceRate;

            double varArrival = input.ArrivalVariance ?? 0;
            double varService = input.ServiceVariance ?? 0;

            if (λ >= μ)
            {
                result.IsStable = false;
                return result;
            }

            result.IsStable = true;

            double ρ = λ / μ;

            result.Utilization = ρ;

            double Ca2 = varArrival * λ * λ;
            double Cs2 = varService * μ * μ;

            double Wq = (ρ / (1 - ρ)) * (Ca2 + Cs2) / 2 * (1 / μ);

            result.Wq = Wq;
            result.W = Wq + (1 / μ);
            result.Lq = λ * Wq;
            result.L = λ * result.W;

            result.FormulaUsed = "Kingman Approximation (G/G/1)";

            return result;
        }
    }
}