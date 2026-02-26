using QueueingSimulator.Core.Enums;

namespace QueueingSimulator.Core.Models
{
    public class QueueInput
    {
        public QueueModelType ModelType { get; set; }

        public double ArrivalRate { get; set; }   // λ
        public double ServiceRate { get; set; }   // μ

        // Needed for MG1 and GG1
        public double? ServiceVariance { get; set; }
        public double? ArrivalVariance { get; set; }
    }
}