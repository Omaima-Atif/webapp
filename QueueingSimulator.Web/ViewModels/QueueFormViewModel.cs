using QueueingSimulator.Core.Enums;
using QueueingSimulator.Core.Models;

namespace QueueingSimulator.Web.ViewModels
{
    public class QueueFormViewModel
    {
        public QueueInput Input { get; set; } = new QueueInput();
        public QueueResult? Result { get; set; }
    }
}