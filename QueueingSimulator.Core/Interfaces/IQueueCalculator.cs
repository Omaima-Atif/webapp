using QueueingSimulator.Core.Models;

namespace QueueingSimulator.Core.Interfaces
{
    public interface IQueueCalculator
    {
        QueueResult Calculate(QueueInput input);
    }
}