using Microsoft.AspNetCore.Mvc;
using FinansovKalkulator.Models;
using System;

namespace FinansovKalkulator.Controllers
{
    public class LeasingController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(LeasingInputModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.DownPayment > model.AssetPrice)
            {
                ModelState.AddModelError("DownPayment", "Първоначалната вноска не може да бъде по-голяма от цената на актива.");
                return View(model);
            }

            decimal financedAmount = model.AssetPrice - model.DownPayment;
            decimal monthlyRate = model.AnnualInterestRate / 100 / 12;

            decimal monthlyPayment;

            if (monthlyRate == 0)
            {
                monthlyPayment = financedAmount / model.Months;
            }
            else
            {
                double r = (double)monthlyRate;
                double p = (double)financedAmount;
                double payment = p * (r * Math.Pow(1 + r, model.Months)) / (Math.Pow(1 + r, model.Months) - 1);
                monthlyPayment = (decimal)payment;
            }

            LeasingResultModel result = new LeasingResultModel
            {
                FinancedAmount = Math.Round(financedAmount, 2),
                MonthlyPayment = Math.Round(monthlyPayment, 2),
                TotalPayment = Math.Round(monthlyPayment * model.Months, 2)
            };

            ViewBag.Result = result;

            return View(model);
        }
    }
}