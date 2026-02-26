using Microsoft.AspNetCore.Mvc;
using QueueingSimulator.Core.Factory;
using QueueingSimulator.Web.ViewModels;

namespace QueueingSimulator.Web.Controllers
{
    public class SingleServerController : Controller
    {
        public IActionResult Index()
        {
            return View(new QueueFormViewModel());
        }

        [HttpPost]
        public IActionResult Index(QueueFormViewModel model)
        {
            var calculator = QueueCalculatorFactory
                .GetCalculator(model.Input.ModelType);

            model.Result = calculator.Calculate(model.Input);

            return View(model);
        }
    }
}