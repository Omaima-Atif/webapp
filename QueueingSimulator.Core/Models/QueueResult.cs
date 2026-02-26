namespace QueueingSimulator.Core.Models
{
    public class QueueResult
    {
        public bool IsStable { get; set; }

        public double Utilization { get; set; }
        public double L { get; set; }
        public double Lq { get; set; }
        public double W { get; set; }
        public double Wq { get; set; }

        public string FormulaUsed { get; set; }
    }
}