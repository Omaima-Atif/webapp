using QueueingSimulator.Core.Enums;
using QueueingSimulator.Core.Interfaces;
using QueueingSimulator.Core.Services.SingleServer;

namespace QueueingSimulator.Core.Factory
{
    public static class QueueCalculatorFactory
    {
        public static IQueueCalculator GetCalculator(QueueModelType type)
        {
            return type switch
            {
                QueueModelType.MM1 => new MM1Calculator(),
                QueueModelType.MG1 => new MG1Calculator(),
                QueueModelType.GG1 => new GG1Calculator(),
                _ => throw new System.ArgumentException("Invalid Model Type")
            };
        }
    }
}