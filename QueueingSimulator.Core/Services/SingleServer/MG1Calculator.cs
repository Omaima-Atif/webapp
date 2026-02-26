using QueueingSimulator.Core.Interfaces;
using QueueingSimulator.Core.Models;

namespace QueueingSimulator.Core.Services.SingleServer
{
    public class MG1Calculator : IQueueCalculator
    {
        public QueueResult Calculate(QueueInput input)
        {
            var result = new QueueResult();

            double λ = input.ArrivalRate;
            double μ = input.ServiceRate;

            double variance = input.ServiceVariance ?? 0;

            if (λ >= μ)
            {
                result.IsStable = false;
                return result;
            }

            result.IsStable = true;

            double ρ = λ / μ;

            result.Utilization = ρ;

            double Wq = (λ * variance + ρ * ρ) / (2 * (1 - ρ) * λ);

            result.Wq = Wq;
            result.W = Wq + (1 / μ);

            result.Lq = λ * Wq;
            result.L = λ * result.W;

            result.FormulaUsed = "Pollaczek–Khinchine Formula (M/G/1)";

            return result;
        }
    }
}