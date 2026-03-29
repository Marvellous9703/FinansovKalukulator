using Microsoft.AspNetCore.Mvc;
using FinansovKalkulator.Models;
using System;

namespace FinansovKalkulator.Controllers
{
    public class RefinanceController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(RefinanceInputModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            decimal oldMonthlyRate = model.OldInterestRate / 100 / 12;
            decimal newMonthlyRate = model.NewInterestRate / 100 / 12;

            decimal oldMonthlyPayment;
            decimal newMonthlyPayment;

            if (oldMonthlyRate == 0)
            {
                oldMonthlyPayment = model.RemainingAmount / model.RemainingMonths;
            }
            else
            {
                double r = (double)oldMonthlyRate;
                double p = (double)model.RemainingAmount;
                double payment = p * (r * Math.Pow(1 + r, model.RemainingMonths)) / (Math.Pow(1 + r, model.RemainingMonths) - 1);
                oldMonthlyPayment = (decimal)payment;
            }

            if (newMonthlyRate == 0)
            {
                newMonthlyPayment = model.RemainingAmount / model.NewMonths;
            }
            else
            {
                double r = (double)newMonthlyRate;
                double p = (double)model.RemainingAmount;
                double payment = p * (r * Math.Pow(1 + r, model.NewMonths)) / (Math.Pow(1 + r, model.NewMonths) - 1);
                newMonthlyPayment = (decimal)payment;
            }

            decimal oldTotalPayment = oldMonthlyPayment * model.RemainingMonths;
            decimal newTotalPayment = (newMonthlyPayment * model.NewMonths) + model.Fees;
            decimal savings = oldTotalPayment - newTotalPayment;

            RefinanceResultModel result = new RefinanceResultModel
            {
                OldMonthlyPayment = Math.Round(oldMonthlyPayment, 2),
                NewMonthlyPayment = Math.Round(newMonthlyPayment, 2),
                OldTotalPayment = Math.Round(oldTotalPayment, 2),
                NewTotalPayment = Math.Round(newTotalPayment, 2),
                Savings = Math.Round(savings, 2)
            };

            ViewBag.Result = result;

            return View(model);
        }
    }
}