using QueueingSimulator.Core.Interfaces;
using QueueingSimulator.Core.Models;

namespace QueueingSimulator.Core.Services.SingleServer
{
    public class MM1Calculator : IQueueCalculator
    {
        public QueueResult Calculate(QueueInput input)
        {
            var result = new QueueResult();

            double λ = input.ArrivalRate;
            double μ = input.ServiceRate;

            if (λ >= μ)
            {
                result.IsStable = false;
                return result;
            }

            result.IsStable = true;

            double ρ = λ / μ;

            result.Utilization = ρ;
            result.L = λ / (μ - λ);
            result.Lq = (λ * λ) / (μ * (μ - λ));
            result.W = 1 / (μ - λ);
            result.Wq = λ / (μ * (μ - λ));

            result.FormulaUsed = "M/M/1 Standard Formulas";

            return result;
        }
    }
}