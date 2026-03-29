using Microsoft.AspNetCore.Mvc;
using FinansovKalkulator.Models;
using System;

namespace FinansovKalkulator.Controllers
{
    public class LoanController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(LoanInputModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            decimal monthlyRate = model.AnnualInterestRate / 100 / 12;
            int numberOfMonths = model.Months;
            decimal principal = model.LoanAmount;

            decimal monthlyPayment;

            if (monthlyRate == 0)
            {
                monthlyPayment = principal / numberOfMonths;
            }
            else
            {
                double r = (double)monthlyRate;
                double p = (double)principal;
                double payment = p * (r * Math.Pow(1 + r, numberOfMonths)) / (Math.Pow(1 + r, numberOfMonths) - 1);
                monthlyPayment = (decimal)payment;
            }

            LoanResultModel result = new LoanResultModel
            {
                MonthlyPayment = Math.Round(monthlyPayment, 2),
                TotalPayment = Math.Round(monthlyPayment * numberOfMonths, 2),
                TotalInterest = Math.Round((monthlyPayment * numberOfMonths) - principal, 2)
            };

            ViewBag.Result = result;

            return View(model);
        }
    }
}