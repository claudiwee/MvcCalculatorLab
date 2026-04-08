using System;
using System.Web;
using System.Web.Mvc;
using MvcCalculatorLab.Models;

namespace MvcCalculatorLab.Controllers
{
    public class CalculatorController : Controller
    {
        public ActionResult Index()
        {
            return View(new CalculatorModel());
        }

        [HttpPost]
        public ActionResult Index(CalculatorModel model, string actionType)
        {
            if (!string.IsNullOrEmpty(actionType) && actionType == "Очистить")
            {
                ModelState.Clear();
                return View(new CalculatorModel());
            }

            ViewBag.CompareValue = 10.5;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            sbyte op1 = model.Operand1.Value;
            double op2 = model.Operand2.Value;

            switch (model.Operation)
            {
                case "+":
                    model.Result = op1 + op2;
                    break;
                case "-":
                    model.Result = op1 - op2;
                    break;
                case "*":
                    model.Result = op1 * op2;
                    break;
                case "/":
                    if (op2 != 0)
                    {
                        model.Result = op1 / op2;
                    }
                    else
                    {
                        ModelState.AddModelError("Operand2", "Деление на ноль невозможно");
                        return View(model);
                    }
                    break;
                default:
                    ModelState.AddModelError("Operation", "Выберите операцию");
                    return View(model);
            }

            string expression = $"{op1} {model.Operation} {op2} = {model.Result}";
            HttpCookie cookie = new HttpCookie("LastCalculation");
            cookie["Expression"] = expression;
            cookie.Expires = DateTime.Now.AddMinutes(30);
            Response.Cookies.Add(cookie);

            return View(model);
        }

        public ActionResult ShowResult()
        {
            string rawExpression = "Нет данных о последней операции";
            string processedExpression = "";

            HttpCookie cookie = Request.Cookies["LastCalculation"];
            if (cookie != null && cookie["Expression"] != null)
            {
                rawExpression = cookie["Expression"];

                if (rawExpression.Contains(" + "))
                {
                    processedExpression = rawExpression.Replace(" + ", " плюс ");
                }
                else if (rawExpression.Contains(" - "))
                {
                    processedExpression = rawExpression.Replace(" - ", " минус ");
                }
                else if (rawExpression.Contains(" * "))
                {
                    processedExpression = rawExpression.Replace(" * ", " умножить на ");
                }
                else if (rawExpression.Contains(" / "))
                {
                    processedExpression = rawExpression.Replace(" / ", " разделить на ");
                }
                else
                {
                    processedExpression = rawExpression;
                }
            }

            ViewBag.RawExpression = rawExpression;
            ViewBag.ProcessedExpression = processedExpression;
            return View();
        }
    }
}